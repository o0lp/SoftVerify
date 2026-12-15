namespace Softly.AssertionsHelpers.Interfaces;

/// <summary>Defines soft assertions over a dictionary (a sequence of key/value pairs).</summary>
/// <typeparam name="TKey">The key type.</typeparam>
/// <typeparam name="TValue">The value type.</typeparam>
public interface IAssertionsDictionaries<TKey, TValue>
{
    /// <summary>Asserts that the dictionary is null.</summary>
    void IsNull(string? message = null);

    /// <summary>Asserts that the dictionary is not null.</summary>
    void IsNotNull(string? message = null);

    /// <summary>Asserts that the dictionary has no entries.</summary>
    void IsEmpty(string? message = null);

    /// <summary>Asserts that the dictionary has at least one entry.</summary>
    void IsNotEmpty(string? message = null);

    /// <summary>Asserts that the dictionary has the specified number of entries.</summary>
    void HasCount(int expectedCount, string? message = null);

    /// <summary>Asserts that the dictionary contains the specified key.</summary>
    void ContainsKey(TKey key, string? message = null);

    /// <summary>Asserts that the dictionary does not contain the specified key.</summary>
    void DoesNotContainKey(TKey key, string? message = null);

    /// <summary>Asserts that the dictionary contains the specified value under any key.</summary>
    void ContainsValue(TValue value, string? message = null, IEqualityComparer<TValue>? comparer = null);

    /// <summary>Asserts that the specified key exists and maps to the expected value.</summary>
    void HasValue(TKey key, TValue expected, string? message = null, IEqualityComparer<TValue>? comparer = null);

    /// <summary>Asserts that every expected key/value pair is present in the dictionary.</summary>
    void ContainsAll(IEnumerable<KeyValuePair<TKey, TValue>> expected, string? message = null, IEqualityComparer<TValue>? comparer = null);
}
