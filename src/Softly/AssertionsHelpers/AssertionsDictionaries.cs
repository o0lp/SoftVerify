namespace Softly.AssertionsHelpers;

/// <summary>Implements soft assertions over dictionaries and other key/value sequences.</summary>
/// <typeparam name="TKey">The key type.</typeparam>
/// <typeparam name="TValue">The value type.</typeparam>
public sealed class AssertionsDictionaries<TKey, TValue>(IEnumerable<KeyValuePair<TKey, TValue>>? actual, BaseLog logging, bool failHard = false, AssertionOptions? assertionOptions = null)
    : IAssertionsDictionaries<TKey, TValue>
{
    private readonly KeyValuePair<TKey, TValue>[]? _actual = actual?.ToArray();

    /// <summary>Gets the log used to record assertion results.</summary>
    public BaseLog Logging { get; } = logging;

    /// <inheritdoc/>
    public void IsNull(string? message = null) => Record(_actual is null, message, "Dictionary was expected to be null.", "IsNull", "<null>");

    /// <inheritdoc/>
    public void IsNotNull(string? message = null) => Record(_actual is not null, message, "Dictionary was expected not to be null.", "IsNotNull", "not null");

    /// <inheritdoc/>
    public void IsEmpty(string? message = null) => Record(_actual is { Length: 0 }, message, "Dictionary was expected to be empty.", "IsEmpty", "no entries");

    /// <inheritdoc/>
    public void IsNotEmpty(string? message = null) => Record(_actual is { Length: > 0 }, message, "Dictionary was expected to have at least one entry.", "IsNotEmpty", "at least one entry");

    /// <inheritdoc/>
    public void HasCount(int expectedCount, string? message = null)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(expectedCount);
        Record(_actual?.Length == expectedCount, message, $"Expected {expectedCount} entries, but was {_actual?.Length.ToString(CultureInfo.InvariantCulture) ?? "null"}.",
            "HasCount", expectedCount.ToString(CultureInfo.InvariantCulture));
    }

    /// <inheritdoc/>
    public void ContainsKey(TKey key, string? message = null) => Record(IndexOfKey(key) >= 0, message,
        $"Dictionary was expected to contain key {AssertionRecorder.Format(key)}.", "ContainsKey", $"contains key {AssertionRecorder.Format(key)}");

    /// <inheritdoc/>
    public void DoesNotContainKey(TKey key, string? message = null) => Record(_actual is not null && IndexOfKey(key) < 0, message,
        $"Dictionary was not expected to contain key {AssertionRecorder.Format(key)}.", "DoesNotContainKey", $"does not contain key {AssertionRecorder.Format(key)}");

    /// <inheritdoc/>
    public void ContainsValue(TValue value, string? message = null, IEqualityComparer<TValue>? comparer = null)
    {
        var valueComparer = comparer ?? EqualityComparer<TValue>.Default;
        Record(_actual is not null && _actual.Any(pair => valueComparer.Equals(pair.Value, value)), message,
            $"Dictionary was expected to contain value {AssertionRecorder.Format(value)}.", "ContainsValue", $"contains value {AssertionRecorder.Format(value)}");
    }

    /// <inheritdoc/>
    public void HasValue(TKey key, TValue expected, string? message = null, IEqualityComparer<TValue>? comparer = null)
    {
        var index = IndexOfKey(key);
        var valueComparer = comparer ?? EqualityComparer<TValue>.Default;
        var passed = index >= 0 && valueComparer.Equals(_actual![index].Value, expected);
        var actualText = index >= 0 ? AssertionRecorder.Format(_actual![index].Value) : "<key not found>";
        Record(passed, message, $"Expected key {AssertionRecorder.Format(key)} to map to {AssertionRecorder.Format(expected)}, but was {actualText}.",
            "HasValue", $"{AssertionRecorder.Format(key)} = {AssertionRecorder.Format(expected)}", actualText);
    }

    /// <inheritdoc/>
    public void ContainsAll(IEnumerable<KeyValuePair<TKey, TValue>> expected, string? message = null, IEqualityComparer<TValue>? comparer = null)
    {
        ArgumentNullException.ThrowIfNull(expected);
        var valueComparer = comparer ?? EqualityComparer<TValue>.Default;
        var missing = expected
            .Where(pair =>
            {
                var index = IndexOfKey(pair.Key);
                return index < 0 || !valueComparer.Equals(_actual![index].Value, pair.Value);
            })
            .Select(pair => $"{AssertionRecorder.Format(pair.Key)} = {AssertionRecorder.Format(pair.Value)}")
            .ToArray();
        Record(_actual is not null && missing.Length == 0, message, $"Dictionary was missing or differed on: {string.Join(", ", missing)}.",
            "ContainsAll", "contains every expected entry", missing.Length == 0 ? "all entries present" : $"missing {string.Join(", ", missing)}");
    }

    private int IndexOfKey(TKey key)
    {
        if (_actual is null)
        {
            return -1;
        }

        var comparer = EqualityComparer<TKey>.Default;
        return Array.FindIndex(_actual, pair => comparer.Equals(pair.Key, key));
    }

    private void Record(bool passed, string? message, string failureReason, string assertion, string expected) =>
        AssertionRecorder.Record(Logging, failHard, assertionOptions, passed, message, failureReason, assertion, expected, Describe());

    private void Record(bool passed, string? message, string failureReason, string assertion, string expected, string actualText) =>
        AssertionRecorder.Record(Logging, failHard, assertionOptions, passed, message, failureReason, assertion, expected, actualText);

    private string Describe() => _actual is null ? "<null>" : $"{_actual.Length} entries: {string.Join(", ", _actual.Select(pair => $"{AssertionRecorder.Format(pair.Key)} = {AssertionRecorder.Format(pair.Value)}"))}";
}
