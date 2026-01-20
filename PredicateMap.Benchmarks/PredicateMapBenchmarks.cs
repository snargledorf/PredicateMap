using BenchmarkDotNet.Attributes;

namespace PredicateMap.Benchmarks;

[MemoryDiagnoser]
public class PredicateMapBenchmarks
{
    [Params(10, 100, 1000)]
    public int Size { get; set; }

    private IPredicateMap<int, string> _predicateMap = null!;
    private IPredicateMap<int, string> _priorityPredicateMap = null!;
    
    private int[] _keysToLookup = null!;

    [GlobalSetup]
    public void Setup()
    {
        var builder = new PredicateMapBuilder<int, string>();
        var priorityBuilder = new PriorityPredicateMapBuilder<int, string>();

        // Add 50% exact matches
        for (int i = 0; i < Size / 2; i++)
        {
            builder.Add(i, $"Exact{i}");
            priorityBuilder.Add(i, $"Exact{i}");
        }
        
        // Add 50% predicates
        for (int i = Size / 2; i < Size; i++)
        {
            int val = i;
            builder.Add(x => x == val, $"Predicate{i}");
            priorityBuilder.Add(x => x == val, $"Predicate{i}");
        }

        _predicateMap = builder.ToPredicateMap();
        _priorityPredicateMap = priorityBuilder.ToPredicateMap();
        
        _keysToLookup = Enumerable.Range(0, Size).ToArray();
    }

    [Benchmark]
    public void PredicateMap_Mixed_Lookup()
    {
        foreach (int key in _keysToLookup)
            _ = _predicateMap.TryGet(key, out _);
    }

    [Benchmark]
    public void PriorityPredicateMap_Mixed_Lookup()
    {
        foreach (int key in _keysToLookup)
            _ = _priorityPredicateMap.TryGet(key, out _);
    }
}