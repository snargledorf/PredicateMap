using BenchmarkDotNet.Attributes;
using System.Collections.Generic;
using System.Collections.Frozen;
using System.Linq;

namespace PredicateMap.Benchmarks;

[MemoryDiagnoser]
public class ExactMatchBenchmarks
{
    [Params(5, 10, 100, 1000)]
    public int Size { get; set; }

    private IPredicateMap<int, string> _predicateMap = null!;
    private IPredicateMap<int, string> _priorityPredicateMap = null!;
    private Dictionary<int, string> _dictionary = null!;
    private FrozenDictionary<int, string> _frozenDictionary = null!;
    
    private int[] _keysToLookup = null!;

    [GlobalSetup]
    public void Setup()
    {
        var builder = new PredicateMapBuilder<int, string>();
        var priorityBuilder = new PriorityPredicateMapBuilder<int, string>();
        var dict = new Dictionary<int, string>();

        for (int i = 0; i < Size; i++)
        {
            builder.Add(i, $"Value{i}");
            priorityBuilder.Add(i, $"Value{i}");
            dict.Add(i, $"Value{i}");
        }

        _predicateMap = builder.ToPredicateMap();
        _priorityPredicateMap = priorityBuilder.ToPredicateMap();
        _dictionary = dict;
        _frozenDictionary = dict.ToFrozenDictionary();
        
        _keysToLookup = Enumerable.Range(0, Size).ToArray();
    }

    [Benchmark]
    public void PredicateMap_Exact_Lookup()
    {
        foreach (int key in _keysToLookup)
            _ = _predicateMap.TryGet(key, out _);
    }

    [Benchmark]
    public void PriorityPredicateMap_Exact_Lookup()
    {
        foreach (int key in _keysToLookup)
            _ = _priorityPredicateMap.TryGet(key, out _);
    }

    [Benchmark]
    public void Dictionary_Lookup()
    {
        foreach (int key in _keysToLookup)
            _ = _dictionary.TryGetValue(key, out _);
    }

    [Benchmark]
    public void FrozenDictionary_Lookup()
    {
        foreach (int key in _keysToLookup)
            _ = _frozenDictionary.TryGetValue(key, out _);
    }
}