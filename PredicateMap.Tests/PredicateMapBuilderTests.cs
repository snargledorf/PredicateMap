namespace PredicateMap.Tests;

public class PredicateMapBuilderTests
{
    [Test]
    public async Task Builder_ExactMatch_ShouldTakePrecedenceOverPredicate()
    {
        IPredicateMapBuilder<string, string> builder = new PredicateMapBuilder<string, string>()
            // Predicate that matches "test"
            .Add(s => s == "test", "PredicateValue")
            // Exact match for "test"
            .Add("test", "ExactValue");

        IPredicateMap<string, string> map = builder.ToPredicateMap();

        // Should return ExactValue because exact matches are checked first in PredicateMap
        await Assert.That(map.TryGet("test", out string? value)).IsTrue();
        await Assert.That(value).IsEqualTo("ExactValue");
    }

    [Test]
    public async Task Builder_Predicates_ShouldRespectAdditionOrder()
    {
        IPredicateMapBuilder<int, string> builder = new PredicateMapBuilder<int, string>()
            // Both match 10
            .Add(i => i > 5, "First")
            .Add(i => i > 8, "Second");

        IPredicateMap<int, string> map = builder.ToPredicateMap();

        await Assert.That(map.TryGet(10, out string? value)).IsTrue();
        await Assert.That(value).IsEqualTo("First");
    }
    
    [Test]
    public async Task Builder_Mixed_ExactMatchWinsEvenIfAddedLast()
    {
        IPredicateMapBuilder<int, string> builder = new PredicateMapBuilder<int, string>()
            .Add(i => i == 10, "Predicate")
            .Add(10, "Exact");

        IPredicateMap<int, string> map = builder.ToPredicateMap();

        await Assert.That(map.TryGet(10, out string? value)).IsTrue();
        await Assert.That(value).IsEqualTo("Exact");
    }

    [Test]
    public async Task Builder_ComplexMix_ShouldPrioritizeExactMatches()
    {
        IPredicateMapBuilder<int, string> builder = new PredicateMapBuilder<int, string>()
            // Predicate added first
            .Add(i => i % 2 == 0, "Even")
            // Exact match added second
            .Add(2, "Two")
            // Another predicate
            .Add(i => i < 5, "Small")
            // Another exact match
            .Add(4, "Four");

        IPredicateMap<int, string> map = builder.ToPredicateMap();

        // 2 is Even and Small and Two. Exact match "Two" should win.
        await Assert.That(map.TryGet(2, out string? val2)).IsTrue();
        await Assert.That(val2).IsEqualTo("Two");

        // 4 is Even and Small and Four. Exact match "Four" should win.
        await Assert.That(map.TryGet(4, out string? val4)).IsTrue();
        await Assert.That(val4).IsEqualTo("Four");
        
        // 6 is Even. No exact match. Should match "Even" (first predicate).
        await Assert.That(map.TryGet(6, out string? val6)).IsTrue();
        await Assert.That(val6).IsEqualTo("Even");
        
        // 3 is Small. No exact match. Should match "Small".
        await Assert.That(map.TryGet(3, out string? val3)).IsTrue();
        await Assert.That(val3).IsEqualTo("Small");
    }

    [Test]
    public async Task Builder_MultipleExactKeys_SameValue_ShouldBeValid()
    {
        IPredicateMapBuilder<string, string> builder = new PredicateMapBuilder<string, string>()
            .Add("key1", "SameValue")
            .Add("key2", "SameValue");

        IPredicateMap<string, string> map = builder.ToPredicateMap();

        await Assert.That(map.TryGet("key1", out string? val1)).IsTrue();
        await Assert.That(val1).IsEqualTo("SameValue");

        await Assert.That(map.TryGet("key2", out string? val2)).IsTrue();
        await Assert.That(val2).IsEqualTo("SameValue");
    }

    [Test]
    public async Task Builder_MultipleExactIntKeys_SameValue_ShouldBeValid()
    {
        IPredicateMapBuilder<int, string> builder = new PredicateMapBuilder<int, string>()
            .Add(1, "SameValue")
            .Add(2, "SameValue");

        IPredicateMap<int, string> map = builder.ToPredicateMap();

        await Assert.That(map.TryGet(1, out string? val1)).IsTrue();
        await Assert.That(val1).IsEqualTo("SameValue");

        await Assert.That(map.TryGet(2, out string? val2)).IsTrue();
        await Assert.That(val2).IsEqualTo("SameValue");
    }

    [Test]
    public async Task Builder_MultipleExactKeys_SameValue_AndPredicates_ShouldWork()
    {
        IPredicateMapBuilder<string, string> builder = new PredicateMapBuilder<string, string>()
            .Add("key1", "SameValue")
            .Add("key2", "SameValue")
            .Add(s => s.StartsWith("key"), "PredicateValue");

        IPredicateMap<string, string> map = builder.ToPredicateMap();

        // Exact matches should win
        await Assert.That(map.TryGet("key1", out string? val1)).IsTrue();
        await Assert.That(val1).IsEqualTo("SameValue");

        await Assert.That(map.TryGet("key2", out string? val2)).IsTrue();
        await Assert.That(val2).IsEqualTo("SameValue");
        
        // Predicate should work for others
        await Assert.That(map.TryGet("key3", out string? val3)).IsTrue();
        await Assert.That(val3).IsEqualTo("PredicateValue");
    }
}