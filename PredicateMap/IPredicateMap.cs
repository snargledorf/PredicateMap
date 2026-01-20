using System.Diagnostics.CodeAnalysis;

namespace PredicateMap;

public interface IPredicateMap<in TKey, TValue>
{
    bool TryGet(TKey key, [NotNullWhen(true)] out TValue? value);
}