namespace SoftVerify.AssertionsHelpers.Interfaces;

/// <summary>
/// Defines soft assertions over a sequence of values.
/// </summary>
/// <typeparam name="T">The element type.</typeparam>
public interface IAssertionsEnumerable<T>
{
    /// <summary>Asserts that the sequence is null.</summary>
    void IsNull(string message);

    /// <summary>Asserts that the sequence contains no elements.</summary>
    void IsEmpty(string message);

    /// <summary>Asserts that the sequence contains at least one element.</summary>
    void IsNotEmpty(string message);

    /// <summary>Asserts that the sequence has the specified number of elements.</summary>
    void HasCount(int expectedCount, string message);

    /// <summary>Asserts that the sequence contains the specified value.</summary>
    void Contains(T expected, string message, IEqualityComparer<T>? comparer = null);

    /// <summary>Asserts that the sequence does not contain the specified value.</summary>
    void DoesNotContain(T expected, string message, IEqualityComparer<T>? comparer = null);

    /// <summary>Asserts that two sequences contain equal values in the same order, or as equal multisets when ignoreOrder is true.</summary>
    void Equals(IEnumerable<T> expected, string message, bool ignoreOrder = false, IEqualityComparer<T>? comparer = null);

    /// <summary>Asserts that every element satisfies the predicate.</summary>
    void AllSatisfy(Func<T, bool> predicate, string message);

    /// <summary>Asserts that at least one element satisfies the predicate.</summary>
    void AnySatisfy(Func<T, bool> predicate, string message);
}
