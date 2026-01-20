using System.Linq.Expressions;

namespace PredicateMap;

public interface IPredicateMapBuilder<TKey, TValue>
{
    int Count { get; }
    IPredicateMapBuilder<TKey, TValue> Add(TKey key, TValue value);
    IPredicateMapBuilder<TKey, TValue> Add(Expression<Predicate<TKey>> predicateExpression, TValue value);
    IPredicateMapBuilder<TKey, TValue> Add(PredicateExpressionToValue<TKey, TValue> predicateExpressionToValue);
    IPredicateMap<TKey, TValue> ToPredicateMap();
}