using System.Linq.Expressions;

namespace PredicateMap;

public readonly struct PredicateExpressionToValue<TKey, TValue>(
    Expression<Predicate<TKey>> predicateExpression,
    TValue value)
{
    public Expression<Predicate<TKey>> PredicateExpression { get; } = predicateExpression;
    public TValue Value { get; } = value;
}