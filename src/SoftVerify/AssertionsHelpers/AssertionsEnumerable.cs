namespace SoftVerify.AssertionsHelpers;

/// <summary>
/// Implements soft assertions over any enumerable sequence.
/// </summary>
/// <typeparam name="T">The element type.</typeparam>
public sealed class AssertionsEnumerable<T>(IEnumerable<T>? actual, BaseLog logging, bool failHard = false) : IAssertionsEnumerable<T>
{
    private readonly IEnumerable<T>? _actual = actual;

    /// <summary>Gets the log used to record assertion results.</summary>
    public BaseLog Logging { get; } = logging;

    /// <inheritdoc/>
    public void IsNull(string message) => Record(_actual is null, message, "Sequence was expected to be null.");

    /// <inheritdoc/>
    public void IsEmpty(string message) => Record(_actual is not null && !_actual.Any(), message, "Sequence was expected to be empty.");

    /// <inheritdoc/>
    public void IsNotEmpty(string message) => Record(_actual is not null && _actual.Any(), message, "Sequence was expected to contain at least one element.");

    /// <inheritdoc/>
    public void HasCount(int expectedCount, string message)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(expectedCount);
        var actualItems = _actual?.ToArray();
        Record(actualItems is not null && actualItems.Length == expectedCount, message,
            $"Expected sequence count {expectedCount}, but was {(actualItems is null ? "null" : actualItems.Length)}.");
    }

    /// <inheritdoc/>
    public void Contains(T expected, string message, IEqualityComparer<T>? comparer = null)
    {
        var matches = _actual is not null && _actual.Contains(expected, comparer ?? EqualityComparer<T>.Default);
        Record(matches, message, $"Sequence was expected to contain '{expected}'.");
    }

    /// <inheritdoc/>
    public void DoesNotContain(T expected, string message, IEqualityComparer<T>? comparer = null)
    {
        var matches = _actual is not null && !_actual.Contains(expected, comparer ?? EqualityComparer<T>.Default);
        Record(matches, message, $"Sequence was not expected to contain '{expected}'.");
    }

    /// <inheritdoc/>
    public void Equals(IEnumerable<T> expected, string message, bool ignoreOrder = false, IEqualityComparer<T>? comparer = null)
    {
        ArgumentNullException.ThrowIfNull(expected);
        var actualItems = _actual?.ToArray();
        var expectedItems = expected.ToArray();
        var equalityComparer = comparer ?? EqualityComparer<T>.Default;
        var matches = actualItems is not null && (ignoreOrder
            ? HaveSameElements(actualItems, expectedItems, equalityComparer)
            : actualItems.SequenceEqual(expectedItems, equalityComparer));
        Record(matches, message, "Sequences were not equal.");
    }

    /// <inheritdoc/>
    public void AllSatisfy(Func<T, bool> predicate, string message)
    {
        ArgumentNullException.ThrowIfNull(predicate);
        var items = _actual?.ToArray();
        Record(items is not null && items.All(predicate), message, "Not every sequence element satisfied the predicate.");
    }

    /// <inheritdoc/>
    public void AnySatisfy(Func<T, bool> predicate, string message)
    {
        ArgumentNullException.ThrowIfNull(predicate);
        Record(_actual is not null && _actual.Any(predicate), message, "No sequence element satisfied the predicate.");
    }

    private static bool HaveSameElements(T[] actual, T[] expected, IEqualityComparer<T> comparer)
    {
        if (actual.Length != expected.Length)
        {
            return false;
        }

        var unmatched = new List<T>(expected);
        foreach (var item in actual)
        {
            var matchIndex = unmatched.FindIndex(candidate => comparer.Equals(item, candidate));
            if (matchIndex < 0)
            {
                return false;
            }

            unmatched.RemoveAt(matchIndex);
        }

        return unmatched.Count == 0;
    }

    private void Record(bool passed, string message, string failureReason)
    {
        if (passed)
        {
            Logging.Pass(message, $"Assertion passed for '{message}'.", true);
        } else
        {
            Logging.Fail(message, new ErrorMessage(failureReason), true, failHard);
        }
    }
}
