namespace Softly.AssertionsHelpers;

/// <summary>
/// Provides assertion methods for comparing collections of string lists and logs assertion results.
/// </summary>
public class AssertionsCollections(List<List<string>> actual, BaseLog logging, bool failHard = false, AssertionOptions? assertionOptions = null) : IAssertionsCollections
{
    private readonly AssertionOptions? _assertionOptions = assertionOptions;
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
    public void Equals(List<List<string>> expected, string? message = null)
    {
        Expected = expected;
        AreEqual(message);
    }

    /// <summary>
    /// Checks the nested string values and dimensions for exact equality.
    /// </summary>
    /// <param name="message">A descriptive message for the assertion.</param>
    private void AreEqual(string? message)
    {
        var description = new StringBuilder()
            .AppendLine("Assertion: Nested collection equality")
            .AppendLine(CultureInfo.InvariantCulture, $"Expected: {Expected.GetJsonFromObject(formatting: Formatting.None)}")
            .AppendLine(CultureInfo.InvariantCulture, $"Actual: {Actual.GetJsonFromObject(formatting: Formatting.None)}");

        var matches = Actual.Count == Expected.Count &&
                      Actual.Zip(Expected, (actual, expected) => actual.SequenceEqual(expected, StringComparer.Ordinal)).All(equal => equal);

        if (matches)
        {
            Logging.Pass(message, $"Collections are equal for '{message}'", true, description.ToString(), _assertionOptions);
        } else
        {
            description.AppendLine("Differences:");
            for (var row = 0; row < Math.Max(Actual.Count, Expected.Count); row++)
            {
                if (row >= Actual.Count)
                {
                    description.AppendLine(CultureInfo.InvariantCulture, $"[{row}]: expected {Expected[row].GetJsonFromObject(formatting: Formatting.None)}, actual <missing>");
                    continue;
                }

                if (row >= Expected.Count)
                {
                    description.AppendLine(CultureInfo.InvariantCulture, $"[{row}]: expected <missing>, actual {Actual[row].GetJsonFromObject(formatting: Formatting.None)}");
                    continue;
                }

                var actualRow = Actual[row];
                var expectedRow = Expected[row];
                for (var column = 0; column < Math.Max(actualRow.Count, expectedRow.Count); column++)
                {
                    var actualValue = column < actualRow.Count ? $"'{actualRow[column]}'" : "<missing>";
                    var expectedValue = column < expectedRow.Count ? $"'{expectedRow[column]}'" : "<missing>";
                    if (!string.Equals(actualValue, expectedValue, StringComparison.Ordinal))
                    {
                        description.AppendLine(CultureInfo.InvariantCulture, $"[{row}][{column}]: expected {expectedValue}, actual {actualValue}");
                    }
                }
            }

            Logging.Fail(message, new ErrorMessage("String collections differ in dimensions or values."), true, failHard, description.ToString(), _assertionOptions);
        }
    }
}
