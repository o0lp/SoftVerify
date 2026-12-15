namespace Softly.AssertionsHelpers;

/// <summary>
/// Class for handling assertion logic between two lists of strings.
/// </summary>
public class AssertionsLists(List<string> actual, BaseLog logging, bool failHard = false, AssertionOptions? assertionOptions = null) : IAssertionsLists
{
    private readonly AssertionsEnumerable<string> _items = new(actual, logging, failHard, assertionOptions);

    private readonly AssertionOptions? _assertionOptions = assertionOptions;
    /// <summary>
    /// Gets the logging mechanism used to record assertion results and errors.
    /// </summary>
    public BaseLog Logging { get; } = logging;

    /// <summary>
    /// Gets the actual list of strings for assertion comparison.
    /// </summary>
    public List<string> Actual { get; } = actual;

    /// <summary>
    /// Gets or sets the expected list of strings for assertion comparison.
    /// </summary>
    public List<string> Expected { get; set; } = [];

    /// <summary>
    /// Verifies that the actual value matches one of the expected values in the provided list.
    /// </summary>
    /// <param name="expected">A list of expected values to compare against.</param>
    /// <param name="message">A message describing the assertion failure, if any.</param>
    /// <param name="sortLists">Flag to determine whether to sort the lists before comparison.</param>
    public void Equals(List<string> expected, string? message = null, bool sortLists = false)
    {
        Expected = expected;
        AreEqual(message, sortLists);
    }

    /// <inheritdoc/>
    public void IsNull(string? message = null) => _items.IsNull(message);

    /// <inheritdoc/>
    public void IsNotNull(string? message = null) => _items.IsNotNull(message);

    /// <inheritdoc/>
    public void IsEmpty(string? message = null) => _items.IsEmpty(message);

    /// <inheritdoc/>
    public void IsNotEmpty(string? message = null) => _items.IsNotEmpty(message);

    /// <inheritdoc/>
    public void HasCount(int expectedCount, string? message = null) => _items.HasCount(expectedCount, message);

    /// <inheritdoc/>
    public void Contains(string expected, string? message = null, IEqualityComparer<string>? comparer = null) => _items.Contains(expected, message, comparer);

    /// <inheritdoc/>
    public void DoesNotContain(string expected, string? message = null, IEqualityComparer<string>? comparer = null) => _items.DoesNotContain(expected, message, comparer);

    /// <inheritdoc/>
    public void Equals(IEnumerable<string> expected, string? message = null, bool ignoreOrder = false, IEqualityComparer<string>? comparer = null) => _items.Equals(expected, message, ignoreOrder, comparer);

    /// <inheritdoc/>
    public void AllSatisfy(Func<string, bool> predicate, string? message = null) => _items.AllSatisfy(predicate, message);

    /// <inheritdoc/>
    public void AnySatisfy(Func<string, bool> predicate, string? message = null) => _items.AnySatisfy(predicate, message);

    /// <inheritdoc/>
    public void NoneSatisfy(Func<string, bool> predicate, string? message = null) => _items.NoneSatisfy(predicate, message);

    /// <inheritdoc/>
    public void ContainsAll(IEnumerable<string> expected, string? message = null, IEqualityComparer<string>? comparer = null) => _items.ContainsAll(expected, message, comparer);

    /// <inheritdoc/>
    public void HasNoDuplicates(string? message = null, IEqualityComparer<string>? comparer = null) => _items.HasNoDuplicates(message, comparer);

    /// <inheritdoc/>
    public void IsInOrder(string? message = null, IComparer<string>? comparer = null) => _items.IsInOrder(message, comparer);

    /// <inheritdoc/>
    public void IsInDescendingOrder(string? message = null, IComparer<string>? comparer = null) => _items.IsInDescendingOrder(message, comparer);

    /// <summary>
    /// Compares two lists to verify they are equal, optionally sorting them first.
    /// </summary>
    /// <param name="message">Message to describe the assertion.</param>
    /// <param name="sortLists">Flag to determine whether to sort the lists before comparison.</param>
    private void AreEqual(string? message, bool sortLists = false)
    {
        var actual = Actual;
        var expected = Expected;

        // Sort the lists if the flag is set.
        if (sortLists)
        {
            actual = [.. actual.OrderBy(item => item, StringComparer.Ordinal)];
            expected = [.. expected.OrderBy(item => item, StringComparer.Ordinal)];
        }

        var matches = actual.SequenceEqual(expected, StringComparer.Ordinal);
        var description = new StringBuilder()
            .AppendLine("Assertion: List equality")
            .AppendLine(CultureInfo.InvariantCulture, $"Expected: {expected.GetJsonFromObject(formatting: Formatting.None)}")
            .AppendLine(CultureInfo.InvariantCulture, $"Actual: {actual.GetJsonFromObject(formatting: Formatting.None)}");

        if (matches)
        {
            Logging.Pass(message, $"Lists are equal for '{message}'", true, description.ToString(), _assertionOptions);
        } else
        {
            description.AppendLine("Differences:");
            for (var index = 0; index < Math.Max(actual.Count, expected.Count); index++)
            {
                var actualValue = index < actual.Count ? $"'{actual[index]}'" : "<missing>";
                var expectedValue = index < expected.Count ? $"'{expected[index]}'" : "<missing>";
                if (!string.Equals(actualValue, expectedValue, StringComparison.Ordinal))
                {
                    description.AppendLine(CultureInfo.InvariantCulture, $"[{index}]: expected {expectedValue}, actual {actualValue}");
                }
            }

            Logging.Fail(message, new ErrorMessage("String lists are not equal."), true, failHard, description.ToString(), _assertionOptions);
        }
    }
}
