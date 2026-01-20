using System.Collections;
using System.Linq.Expressions;

namespace PredicateMap;

public class PriorityPredicateMapBuilder<TKey, TValue> : IEnumerable<PredicateExpressionToValue<TKey, TValue>>
{
    private readonly List<PredicateExpressionToValue<TKey, TValue>> _predicateExpressionsToValues = [];
    
    public void Add(TKey key, TValue value) => Add(key, value, EqualityComparer<TKey>.Default);

    private void Add(TKey key, TValue value, EqualityComparer<TKey> equalityComparer) =>
        Add(pkey => equalityComparer.Equals(pkey, key), value);

    public void Add(Expression<Predicate<TKey>> predicateExpression, TValue value) =>
        Add(new PredicateExpressionToValue<TKey, TValue>(predicateExpression, value));

    public void Add(PredicateExpressionToValue<TKey, TValue> predicateExpressionToValue) =>
        _predicateExpressionsToValues.Add(predicateExpressionToValue);

    public IEnumerator<PredicateExpressionToValue<TKey, TValue>> GetEnumerator()
    {
        return _predicateExpressionsToValues.GetEnumerator();
    }

    IEnumerator IEnumerable.GetEnumerator()
    {
        return ((IEnumerable)_predicateExpressionsToValues).GetEnumerator();
    }
}