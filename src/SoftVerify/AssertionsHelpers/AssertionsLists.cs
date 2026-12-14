namespace SoftVerify.AssertionsHelpers;

/// <summary>
/// Class for handling assertion logic between two lists of strings.
/// </summary>
public class AssertionsLists(List<string> actual, BaseLog logging, bool failHard = false) : IAssertionsLists
{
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
    public void Equals(List<string> expected, string message, bool sortLists = false)
    {
        Expected = expected;
        AreEqual(message, sortLists);
    }

    /// <summary>
    /// Compares two lists to verify they are equal, optionally sorting them first.
    /// </summary>
    /// <param name="message">Message to describe the assertion.</param>
    /// <param name="sortLists">Flag to determine whether to sort the lists before comparison.</param>
    private void AreEqual(string message, bool sortLists = false)
    {
        var actual = Actual;
        var count = Logging.LogEntries.Count(entry => entry.IsAssertion) + 1;
        var expected = Expected;

        // Sort the lists if the flag is set.
        if (sortLists)
        {
            actual = [.. actual.OrderBy(item => item, StringComparer.Ordinal)];
            expected = [.. expected.OrderBy(item => item, StringComparer.Ordinal)];
        }

        var matches = actual.SequenceEqual(expected, StringComparer.Ordinal);
        var description = new StringBuilder()
            .AppendLine()
            .AppendLine($"{count}. ASSERTION: Checking lists are equal for '{message}'")
            .AppendLine($"Expected: {expected.GetJsonFromObject(formatting: Formatting.None)}")
            .AppendLine($"Actual: {actual.GetJsonFromObject(formatting: Formatting.None)}");
        Logging.Write(description.ToString(), false);

        if (matches)
        {
            Logging.Pass(message, $"Lists are equal for '{message}'", true);
        } else
        {
            Logging.Fail(message, new ErrorMessage("String lists are not equal."), true, failHard);
        }
    }
}