using System.Linq.Expressions;

namespace PredicateMap;

public class PredicateMapBuilder<TKey, TValue> : IPredicateMapBuilder<TKey, TValue>
{
    private readonly List<PredicateExpressionToValue<TKey, TValue>> _predicateExpressionsToValues = [];
    private readonly Dictionary<TKey, TValue> _keyValueMap = new();

    public int Count => _keyValueMap.Count + _predicateExpressionsToValues.Count;
    
    public IPredicateMapBuilder<TKey, TValue> Add(TKey key, TValue value)
    {
        _keyValueMap.Add(key, value);
        return this;
    }

    public IPredicateMapBuilder<TKey, TValue> Add(Expression<Predicate<TKey>> predicateExpression, TValue value) =>
        Add(new PredicateExpressionToValue<TKey, TValue>(predicateExpression, value));

    public IPredicateMapBuilder<TKey, TValue> Add(PredicateExpressionToValue<TKey, TValue> predicateExpressionToValue)
    {
        _predicateExpressionsToValues.Add(predicateExpressionToValue);
        return this;
    }

    public IPredicateMap<TKey, TValue> ToPredicateMap() =>
        PredicateMap.CreatePredicateMap(_keyValueMap, _predicateExpressionsToValues);
}