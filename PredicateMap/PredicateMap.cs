using System.Diagnostics.CodeAnalysis;
using System.Linq.Expressions;

namespace PredicateMap;

public static class PredicateMap
{
    extension<T>(IEnumerable<T> enumerable)
    {
        public IPredicateMap<TKey, TValue> ToPredicateMap<TKey, TValue>(Func<T, TKey> keySelector,
            Func<T, TValue> valueSelector) where TKey : notnull =>
            enumerable.ToPredicateMap(keySelector, valueSelector, EqualityComparer<TKey>.Default);

        public IPredicateMap<TKey, TValue> ToPredicateMap<TKey, TValue>(Func<T, TKey> keySelector,
            Func<T, TValue> valueSelector, EqualityComparer<TKey> keyComparer) where TKey : notnull
        {
            IEnumerable<PredicateExpressionToValue<TKey, TValue>> predicateExpressionsToValues = enumerable.Select(t =>
            {
                TKey key = keySelector(t);
                TValue value = valueSelector(t);
                return new PredicateExpressionToValue<TKey, TValue>(pKey => keyComparer.Equals(pKey, key), value);
            });
            
            return CreatePriorityPredicateMap(predicateExpressionsToValues);
        }

        public IPredicateMap<TKey, TValue> ToPredicateMap<TKey, TValue>(
            Func<T, Expression<Predicate<TKey>>> predicateExpressionSelector,
            Func<T, TValue> valueSelector) where TKey : notnull
        {
            IEnumerable<PredicateExpressionToValue<TKey, TValue>> predicateExpressionsToValues = enumerable.Select(t =>
            {
                Expression<Predicate<TKey>> predicateExpression = predicateExpressionSelector(t);
                TValue value = valueSelector(t);
                return new PredicateExpressionToValue<TKey, TValue>(predicateExpression, value);
            });
            
            return CreatePriorityPredicateMap(predicateExpressionsToValues);
        }
    }

    internal static IPredicateMap<TKey, TValue> CreatePredicateMap<TKey, TValue>(
        IReadOnlyDictionary<TKey, TValue> keyValueMap,
        IEnumerable<PredicateExpressionToValue<TKey, TValue>> predicateExpressionsToValues)
    {
        Expression<TryGetDelegate<TKey, TValue>> tryGetExpressionTree = BuildTryGetExpressionTree(keyValueMap, predicateExpressionsToValues);
        return new PredicateMapImpl<TKey, TValue>(tryGetExpressionTree.Compile());
    }

    internal static IPredicateMap<TKey, TValue> CreatePriorityPredicateMap<TKey, TValue>(
        IEnumerable<PredicateExpressionToValue<TKey, TValue>> predicateExpressionsToValues)
    {
        Expression<TryGetDelegate<TKey, TValue>> tryGetExpressionTree =
            BuildPriorityTryGetExpressionTree(predicateExpressionsToValues);
        
        return new PredicateMapImpl<TKey, TValue>(tryGetExpressionTree.Compile());
    }

    private static Expression<TryGetDelegate<TKey, TValue>> BuildPriorityTryGetExpressionTree<TKey, TValue>(
        IEnumerable<PredicateExpressionToValue<TKey, TValue>> predicateExpressionsToValues)
    {
        ParameterExpression inputParameterExpression = Expression.Parameter(typeof(TKey), "key");
        ParameterExpression outParameterExpression = Expression.Parameter(typeof(TValue).MakeByRefType(), "value");
        LabelTarget returnTarget = Expression.Label(typeof(bool));

        IEnumerable<Expression> conditionIfStatements =
            BuildIfStatements(predicateExpressionsToValues, inputParameterExpression, outParameterExpression, returnTarget);

        IEnumerable<Expression> bodyStatements = conditionIfStatements
            .Append(Expression.Assign(outParameterExpression, Expression.Constant(default(TValue), typeof(TValue))))
            .Append(Expression.Label(returnTarget, Expression.Constant(false)));
        
        BlockExpression body = Expression.Block(typeof(bool), bodyStatements);

        return Expression.Lambda<TryGetDelegate<TKey, TValue>>(body, inputParameterExpression,
            outParameterExpression);
    }

    private static Expression<TryGetDelegate<TKey, TValue>> BuildTryGetExpressionTree<TKey, TValue>(
        IReadOnlyDictionary<TKey, TValue> keyValueMap,
        IEnumerable<PredicateExpressionToValue<TKey, TValue>> predicateExpressionsToValues)
    {
        ParameterExpression inputParameterExpression = Expression.Parameter(typeof(TKey), "key");
        ParameterExpression outParameterExpression = Expression.Parameter(typeof(TValue).MakeByRefType(), "value");
        LabelTarget returnTarget = Expression.Label(typeof(bool));

        SwitchExpression switchStatement =
            BuildSwitchStatement(keyValueMap, inputParameterExpression, outParameterExpression, returnTarget);

        var bodyStatements = new List<Expression>()
        {
            switchStatement
        };
        
        IEnumerable<Expression> conditionIfStatements =
            BuildIfStatements(predicateExpressionsToValues, inputParameterExpression, outParameterExpression,
                returnTarget);
        
        bodyStatements.AddRange(conditionIfStatements);

        bodyStatements.Add(Expression.Assign(outParameterExpression, Expression.Constant(default(TValue), typeof(TValue))));
        bodyStatements.Add(Expression.Label(returnTarget, Expression.Constant(false)));
        
        BlockExpression body = Expression.Block(typeof(bool), bodyStatements);

        return Expression.Lambda<TryGetDelegate<TKey, TValue>>(body, inputParameterExpression,
            outParameterExpression);
    }

    private static IEnumerable<ConditionalExpression> BuildIfStatements<TKey, TValue>(
        IEnumerable<PredicateExpressionToValue<TKey, TValue>> predicateExpressionsToValues,
        ParameterExpression inputParameterExpression,
        ParameterExpression outParameterExpression,
        LabelTarget returnTarget)
    {
        return predicateExpressionsToValues.GroupBy(predicateExpressionToValue => predicateExpressionToValue.Value,
                predicateExpressionToValue => predicateExpressionToValue.PredicateExpression)
            .Select(conditionsGroupedByState => BuildIfStatement(conditionsGroupedByState.Key,
                conditionsGroupedByState, inputParameterExpression, outParameterExpression, returnTarget));
    }

    private static ConditionalExpression BuildIfStatement<TKey, TValue>(TValue value,
        IEnumerable<Expression<Predicate<TKey>>> predicateExpressions,
        ParameterExpression keyParameter,
        ParameterExpression outParameter, 
        LabelTarget returnTarget)
    {
        Expression<Predicate<TKey>>[] expressions = predicateExpressions as Expression<Predicate<TKey>>[] ?? predicateExpressions.ToArray();
        Expression checkConditionInvocationExpression = Expression.Invoke(expressions.First(), keyParameter);
        foreach (Expression<Predicate<TKey>> checkCondition in expressions.Skip(1))
        {
            InvocationExpression invokeExpression = Expression.Invoke(checkCondition, keyParameter);
            checkConditionInvocationExpression = Expression.Or(checkConditionInvocationExpression, invokeExpression);
        }
        
        Expression[] thenBodyStatements =
        [
            Expression.Assign(outParameter, Expression.Constant(value, typeof(TValue))),
            Expression.Return(returnTarget, Expression.Constant(true))
        ];
        
        BlockExpression thenBody = Expression.Block(thenBodyStatements);
        
        return Expression.IfThen(checkConditionInvocationExpression, thenBody);
    }

    private static SwitchExpression BuildSwitchStatement<TKey, TValue>(
        IReadOnlyDictionary<TKey, TValue> keyValueMap,
        ParameterExpression keyParameter,
        ParameterExpression outParameter,
        LabelTarget returnTarget)
    {
        IEnumerable<SwitchCase> cases = keyValueMap.GroupBy(keyValue => keyValue.Value, keyValue => keyValue.Key)
            .Select(keysGroupedByValue => BuildSwitchCase(keysGroupedByValue.Key,
                keysGroupedByValue, outParameter, returnTarget));

        return Expression.Switch(keyParameter, null, null, cases);
    }

    private static SwitchCase BuildSwitchCase<TKey, TValue>(
        TValue value, 
        IEnumerable<TKey> keys,
        ParameterExpression outParameter,
        LabelTarget returnTarget)
    {
        return Expression.SwitchCase(
            Expression.Block(
                Expression.Assign(outParameter, Expression.Constant(value, typeof(TValue))),
                Expression.Return(returnTarget, Expression.Constant(true))
            ),
            keys.Select(key => Expression.Constant(key, typeof(TKey)))
        );
    }

    private class PredicateMapImpl<TKey, TValue>(TryGetDelegate<TKey, TValue> tryGet) : IPredicateMap<TKey, TValue>
    {
        public bool TryGet(TKey key, [NotNullWhen(true)] out TValue? value)
        {
            return tryGet(key, out value);
        }
    }
}