using System.Diagnostics.CodeAnalysis;

namespace PredicateMap;

public delegate bool TryGetDelegate<in TKey, TValue>(TKey key, [NotNullWhen(true)] out TValue? value);