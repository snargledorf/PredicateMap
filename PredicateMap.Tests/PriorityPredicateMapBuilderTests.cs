namespace PredicateMap.Tests;

public class PriorityPredicateMapBuilderTests
{
    [Test]
    public async Task Builder_ShouldSupportAddingKeysAndValues()
    {
        var builder = new PriorityPredicateMapBuilder<string, int>
        {
            { "one", 1 },
            { "two", 2 }
        };

        IPredicateMap<string, int> map = builder.ToPredicateMap();

        await Assert.That(map.TryGet("one", out int oneValue)).IsTrue();
        await Assert.That(oneValue).IsEqualTo(1);

        await Assert.That(map.TryGet("two", out int twoValue)).IsTrue();
        await Assert.That(twoValue).IsEqualTo(2);

        await Assert.That(map.TryGet("three", out _)).IsFalse();
    }

    [Test]
    public async Task Builder_ShouldSupportAddingPredicateExpressions()
    {
        var builder = new PriorityPredicateMapBuilder<string, int>();
        
        // Add predicate for strings starting with 'A'
        builder.Add(s => s.StartsWith('A'), 100);
        
        // Add predicate for strings ending with 'Z'
        builder.Add(s => s.EndsWith('z'), 200);

        IPredicateMap<string, int> map = builder.ToPredicateMap();

        await Assert.That(map.TryGet("Apple", out int aValue)).IsTrue();
        await Assert.That(aValue).IsEqualTo(100);

        await Assert.That(map.TryGet("Buzz", out int zValue)).IsTrue();
        await Assert.That(zValue).IsEqualTo(200);

        await Assert.That(map.TryGet("Banana", out _)).IsFalse();
    }

    [Test]
    public async Task Builder_ShouldSupportMixedKeyAndPredicateAdditions()
    {
        var builder = new PriorityPredicateMapBuilder<int, string>
        {
            { 1, "One" }
        };
        
        builder.Add(i => i > 10, "GreaterThanTen");

        IPredicateMap<int, string> map = builder.ToPredicateMap();

        await Assert.That(map.TryGet(1, out string? oneValue)).IsTrue();
        await Assert.That(oneValue).IsEqualTo("One");

        await Assert.That(map.TryGet(11, out string? gtValue)).IsTrue();
        await Assert.That(gtValue).IsEqualTo("GreaterThanTen");

        await Assert.That(map.TryGet(5, out _)).IsFalse();
    }

    [Test]
    public async Task Builder_ShouldHandleMultiplePredicatesMappingToSameValue()
    {
        var builder = new PriorityPredicateMapBuilder<int, string>();
        
        // Multiple conditions mapping to "Even"
        builder.Add(i => i == 2, "Even");
        builder.Add(i => i == 4, "Even");
        
        // Condition mapping to "Odd"
        builder.Add(i => i == 3, "Odd");

        IPredicateMap<int, string> map = builder.ToPredicateMap();

        await Assert.That(map.TryGet(2, out string? val2)).IsTrue();
        await Assert.That(val2).IsEqualTo("Even");

        await Assert.That(map.TryGet(4, out string? val4)).IsTrue();
        await Assert.That(val4).IsEqualTo("Even");

        await Assert.That(map.TryGet(3, out string? val3)).IsTrue();
        await Assert.That(val3).IsEqualTo("Odd");
    }

    [Test]
    public async Task Builder_Priority_ShouldRespectAdditionOrder_ExactFirst()
    {
        var builder = new PriorityPredicateMapBuilder<string, string>();
        
        // Add exact match first
        builder.Add("test", "First");
        
        // Add predicate that also matches "test"
        builder.Add(s => s == "test", "Second");

        IPredicateMap<string, string> map = builder.ToPredicateMap();

        // Should return "First" because it was added first
        await Assert.That(map.TryGet("test", out string? value)).IsTrue();
        await Assert.That(value).IsEqualTo("First");
    }

    [Test]
    public async Task Builder_Priority_ShouldRespectAdditionOrder_PredicateFirst()
    {
        var builder = new PriorityPredicateMapBuilder<string, string>();
        
        // Add predicate first
        builder.Add(s => s == "test", "First");
        
        // Add exact match second
        builder.Add("test", "Second");

        IPredicateMap<string, string> map = builder.ToPredicateMap();

        // Should return "First" because it was added first
        await Assert.That(map.TryGet("test", out string? value)).IsTrue();
        await Assert.That(value).IsEqualTo("First");
    }

    [Test]
    public async Task Builder_Priority_MultiplePredicates_FirstMatchWins()
    {
        var builder = new PriorityPredicateMapBuilder<int, string>();
        
        // Both match 10
        builder.Add(i => i > 5, "First");
        builder.Add(i => i > 8, "Second");

        IPredicateMap<int, string> map = builder.ToPredicateMap();

        await Assert.That(map.TryGet(10, out string? value)).IsTrue();
        await Assert.That(value).IsEqualTo("First");
    }

    [Test]
    public async Task Builder_Priority_DuplicateKeys_FirstWins()
    {
        var builder = new PriorityPredicateMapBuilder<string, int>();
        builder.Add("key", 1);
        builder.Add("key", 2);
        
        IPredicateMap<string, int> map = builder.ToPredicateMap();
        
        await Assert.That(map.TryGet("key", out int val)).IsTrue();
        await Assert.That(val).IsEqualTo(1);
    }
}