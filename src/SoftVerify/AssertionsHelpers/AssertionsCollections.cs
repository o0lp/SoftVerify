namespace SoftVerify.AssertionsHelpers;

/// <summary>
/// Provides assertion methods for comparing collections of string lists and logs assertion results.
/// </summary>
public class AssertionsCollections(List<List<string>> actual, BaseLog logging, bool failHard = false) : IAssertionsCollections
{
    /// <summary>
    /// Gets the logging mechanism used to record assertion results and errors.
    /// </summary>
    public BaseLog Logging { get; } = logging;

    /// <summary>
    /// Gets or sets the expected collection of string lists for assertion comparison.
    /// </summary>
    public List<List<string>> Expected { get; set; } = [];

    /// <summary>
    /// Gets the actual collection of string lists for assertion comparison.
    /// </summary>
    public List<List<string>> Actual { get; } = actual;

    /// <summary>
    /// Verifies if the actual value matches the expected two-dimensional list and provides a message if they do not.
    /// </summary>
    /// <param name="expected">The expected 2D list of strings to compare against.</param>
    /// <param name="message">The message to display if the values do not match.</param>
    public void Equals(List<List<string>> expected, string message)
    {
        Expected = expected;
        AreEqual(message);
    }

    /// <summary>
    /// Checks the nested string values and dimensions for exact equality.
    /// </summary>
    /// <param name="message">A descriptive message for the assertion.</param>
    private void AreEqual(string message)
    {
        var count = Logging.LogEntries.Count(entry => entry.IsAssertion) + 1;
        var description = new StringBuilder()
            .AppendLine()
            .AppendLine($"{count}. ASSERTION: Checking collections are equal for '{message}'")
            .AppendLine($"Expected: {Expected.GetJsonFromObject(formatting: Formatting.None)}")
            .AppendLine($"Actual: {Actual.GetJsonFromObject(formatting: Formatting.None)}")
            .ToString();
        Logging.Write(description, false);

        var matches = Actual.Count == Expected.Count &&
                      Actual.Zip(Expected).All(pair => pair.First.SequenceEqual(pair.Second, StringComparer.Ordinal));

        if (matches)
        {
            Logging.Pass(message, $"Collections are equal for '{message}'", true);
        } else
        {
            Logging.Fail(message, new ErrorMessage("String collections differ in dimensions or values."), true, failHard);
        }
    }
}