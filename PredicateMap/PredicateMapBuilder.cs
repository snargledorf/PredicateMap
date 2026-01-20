using System.Linq.Expressions;

namespace PredicateMap;

public class PredicateMapBuilder<TKey, TValue>
{
    private readonly List<PredicateExpressionToValue<TKey, TValue>> _predicateExpressionsToValues = [];
    private readonly Dictionary<TKey, TValue> _keyValueMap = new();
    
    internal IReadOnlyDictionary<TKey, TValue> KeyValueMap => _keyValueMap;

    internal IEnumerable<PredicateExpressionToValue<TKey, TValue>> PredicateExpressionsToValues => _predicateExpressionsToValues;

    public void Add(TKey key, TValue value) => _keyValueMap.Add(key, value);

    public void Add(Expression<Predicate<TKey>> predicateExpression, TValue value) =>
        Add(new PredicateExpressionToValue<TKey, TValue>(predicateExpression, value));

    public void Add(PredicateExpressionToValue<TKey, TValue> predicateExpressionToValue) =>
        _predicateExpressionsToValues.Add(predicateExpressionToValue);
}