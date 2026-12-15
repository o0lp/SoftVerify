namespace Softly.AssertionsHelpers.Interfaces;

/// <summary>
/// Defines soft assertions over a sequence of values.
/// </summary>
/// <typeparam name="T">The element type.</typeparam>
public interface IAssertionsEnumerable<T>
{
    /// <summary>Asserts that the sequence is not null.</summary>
    void IsNotNull(string? message = null);

    /// <summary>Asserts that the sequence contains every one of the specified values.</summary>
    void ContainsAll(IEnumerable<T> expected, string? message = null, IEqualityComparer<T>? comparer = null);

    /// <summary>Asserts that the sequence contains no duplicate values.</summary>
    void HasNoDuplicates(string? message = null, IEqualityComparer<T>? comparer = null);

    /// <summary>Asserts that the sequence is sorted in ascending order.</summary>
    void IsInOrder(string? message = null, IComparer<T>? comparer = null);

    /// <summary>Asserts that the sequence is sorted in descending order.</summary>
    void IsInDescendingOrder(string? message = null, IComparer<T>? comparer = null);

    /// <summary>Asserts that no element satisfies the predicate.</summary>
    void NoneSatisfy(Func<T, bool> predicate, string? message = null);

    /// <summary>Asserts that the sequence is null.</summary>
    void IsNull(string? message = null);

    /// <summary>Asserts that the sequence contains no elements.</summary>
    void IsEmpty(string? message = null);

    /// <summary>Asserts that the sequence contains at least one element.</summary>
    void IsNotEmpty(string? message = null);

    /// <summary>Asserts that the sequence has the specified number of elements.</summary>
    void HasCount(int expectedCount, string? message = null);

    /// <summary>Asserts that the sequence contains the specified value.</summary>
    void Contains(T expected, string? message = null, IEqualityComparer<T>? comparer = null);

    /// <summary>Asserts that the sequence does not contain the specified value.</summary>
    void DoesNotContain(T expected, string? message = null, IEqualityComparer<T>? comparer = null);

    /// <summary>Asserts that two sequences contain equal values in the same order, or as equal multisets when ignoreOrder is true.</summary>
    void Equals(IEnumerable<T> expected, string? message = null, bool ignoreOrder = false, IEqualityComparer<T>? comparer = null);

    /// <summary>Asserts that every element satisfies the predicate.</summary>
    void AllSatisfy(Func<T, bool> predicate, string? message = null);

    /// <summary>Asserts that at least one element satisfies the predicate.</summary>
    void AnySatisfy(Func<T, bool> predicate, string? message = null);
}
