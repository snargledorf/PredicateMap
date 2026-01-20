using System.Linq.Expressions;

namespace PredicateMap.Tests;

public class PredicateMapTests
{
    [Test]
    public async Task ToPredicateMap_Enumerable_ShouldMapCorrectly()
    {
        var data = new[] { "apple", "banana", "cherry" };
        IPredicateMap<string, int> map = data.ToPredicateMap(
            keySelector: s => s,
            valueSelector: s => s.Length
        );

        await Assert.That(map.TryGet("apple", out int appleLength)).IsTrue();
        await Assert.That(appleLength).IsEqualTo(5);

        await Assert.That(map.TryGet("banana", out int bananaLength)).IsTrue();
        await Assert.That(bananaLength).IsEqualTo(6);

        await Assert.That(map.TryGet("cherry", out int cherryLength)).IsTrue();
        await Assert.That(cherryLength).IsEqualTo(6);

        await Assert.That(map.TryGet("date", out _)).IsFalse();
    }
    
    [Test]
    public async Task ToPredicateMap_EnumerableWithComparer_ShouldMapCorrectly()
    {
        var data = new[] { "apple", "banana" };
        IPredicateMap<string, int> map = data.ToPredicateMap(
            keySelector: s => s,
            valueSelector: s => s.Length,
            keyComparer: EqualityComparer<string>.Default
        );

        await Assert.That(map.TryGet("apple", out int appleLength)).IsTrue();
        await Assert.That(appleLength).IsEqualTo(5);
        
        await Assert.That(map.TryGet("APPLE", out _)).IsFalse();
    }

    [Test]
    public async Task PredicateMap_ShouldHandleMultipleKeysMappingToSameValue()
    {
        // Both "banana" and "cherry" have length 6.
        var data = new[] { "apple", "banana", "cherry" };
        IPredicateMap<string, int> map = data.ToPredicateMap(
            keySelector: s => s,
            valueSelector: s => s.Length
        );

        await Assert.That(map.TryGet("banana", out int bananaLength)).IsTrue();
        await Assert.That(bananaLength).IsEqualTo(6);

        await Assert.That(map.TryGet("cherry", out int cherryLength)).IsTrue();
        await Assert.That(cherryLength).IsEqualTo(6);
    }

    [Test]
    public async Task ToPredicateMap_EmptySource_ShouldReturnEmptyMap()
    {
        string[] data = Array.Empty<string>();
        IPredicateMap<string, int> map = data.ToPredicateMap(s => s, s => s.Length);
        
        await Assert.That(map.TryGet("anything", out _)).IsFalse();
    }

    [Test]
    public async Task ToPredicateMap_ComplexObjects_ShouldMapCorrectly()
    {
        var data = new[] 
        { 
            new { Id = 1, Name = "A" }, 
            new { Id = 2, Name = "B" } 
        };
        
        IPredicateMap<int, string> map = data.ToPredicateMap(
            keySelector: x => x.Id,
            valueSelector: x => x.Name
        );

        await Assert.That(map.TryGet(1, out string? name1)).IsTrue();
        await Assert.That(name1).IsEqualTo("A");
        
        await Assert.That(map.TryGet(2, out string? name2)).IsTrue();
        await Assert.That(name2).IsEqualTo("B");
        
        await Assert.That(map.TryGet(3, out _)).IsFalse();
    }

    [Test]
    public async Task ToPredicateMap_EnumerableWithDuplicateKeys_ShouldRespectOrder()
    {
        var data = new[] 
        { 
            new { Key = "key", Value = "First" }, 
            new { Key = "key", Value = "Second" } 
        };
        
        IPredicateMap<string, string> map = data.ToPredicateMap(x => x.Key, x => x.Value);

        // "First" comes first in the enumerable, so it should be returned because ToPredicateMap creates a priority map.
        await Assert.That(map.TryGet("key", out string? value)).IsTrue();
        await Assert.That(value).IsEqualTo("First");
    }

    [Test]
    public async Task ToPredicateMap_WithPredicateExpression_ShouldMapCorrectly()
    {
        var data = new[]
        {
            new { Predicate = (Expression<Predicate<int>>)(i => i > 10), Value = "Greater" },
            new { Predicate = (Expression<Predicate<int>>)(i => i < 0), Value = "Less" }
        };

        IPredicateMap<int, string> map = data.ToPredicateMap(
            predicateExpressionSelector: x => x.Predicate,
            valueSelector: x => x.Value
        );

        await Assert.That(map.TryGet(11, out string? greater)).IsTrue();
        await Assert.That(greater).IsEqualTo("Greater");

        await Assert.That(map.TryGet(-1, out string? less)).IsTrue();
        await Assert.That(less).IsEqualTo("Less");

        await Assert.That(map.TryGet(5, out _)).IsFalse();
    }
}