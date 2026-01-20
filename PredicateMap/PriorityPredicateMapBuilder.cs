using System.Collections;
using System.Linq.Expressions;

namespace PredicateMap;

public class PriorityPredicateMapBuilder<TKey, TValue> : IPredicateMapBuilder<TKey, TValue>, IEnumerable<PredicateExpressionToValue<TKey, TValue>>
{
    private readonly List<PredicateExpressionToValue<TKey, TValue>> _predicateExpressionsToValues = [];

    public int Count => _predicateExpressionsToValues.Count;
    
    public IPredicateMapBuilder<TKey, TValue> Add(TKey key, TValue value) => Add(key, value, EqualityComparer<TKey>.Default);

    private IPredicateMapBuilder<TKey, TValue> Add(TKey key, TValue value, EqualityComparer<TKey> equalityComparer) =>
        Add(pkey => equalityComparer.Equals(pkey, key), value);

    public IPredicateMapBuilder<TKey, TValue> Add(Expression<Predicate<TKey>> predicateExpression, TValue value) =>
        Add(new PredicateExpressionToValue<TKey, TValue>(predicateExpression, value));

    public IPredicateMapBuilder<TKey, TValue> Add(PredicateExpressionToValue<TKey, TValue> predicateExpressionToValue)
    {
        _predicateExpressionsToValues.Add(predicateExpressionToValue);
        return this;
    }

    public IPredicateMap<TKey, TValue> ToPredicateMap() =>
        PredicateMap.CreatePriorityPredicateMap(_predicateExpressionsToValues);

    public IEnumerator<PredicateExpressionToValue<TKey, TValue>> GetEnumerator()
    {
        return _predicateExpressionsToValues.GetEnumerator();
    }

    IEnumerator IEnumerable.GetEnumerator()
    {
        return ((IEnumerable)_predicateExpressionsToValues).GetEnumerator();
    }
}