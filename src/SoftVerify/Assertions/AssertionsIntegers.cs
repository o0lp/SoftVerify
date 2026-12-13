namespace SoftVerify.Assertions;

/// <summary>
/// Provides assertion methods for integer values and logs assertion results.
/// </summary>
public class AssertionsIntegers(int actual, BaseLog logging, bool failHard = false) : IAssertionsIntegers
{
    /// <summary>
    /// Gets the logging mechanism used to record assertion results and errors.
    /// </summary>
    public BaseLog Logging { get; } = logging;

    /// <summary>
    /// Gets or sets the expected integer value for assertion comparison.
    /// </summary>
    public int Expected { get; set; }

    /// <summary>
    /// Gets the actual integer value for assertion comparison.
    /// </summary>
    public int Actual { get; } = actual;

    /// <summary>
    /// Checks if the actual value matches the expected value and provides a message if it does not.
    /// </summary>
    /// <param name="expected">The expected value to compare against.</param>
    /// <param name="message">The message to display if the values do not match.</param>
    public void Equals(int expected, string message) => RecordResult(expected, message, shouldEqual: true);

    /// <summary>
    /// Checks if the actual value does not match the expected value and provides a message if it does.
    /// </summary>
    /// <param name="expected">The expected value to compare against.</param>
    /// <param name="message">The message to display if the values do not match.</param>
    public void DoesNotEqual(int expected, string message) => RecordResult(expected, message, shouldEqual: false);

    /// <summary>
    /// Records whether the actual and expected values satisfy the selected comparison.
    /// </summary>
    /// <param name="expected">The expected value to compare against.</param>
    /// <param name="message">A descriptive message for the assertion.</param>
    /// <param name="shouldEqual">Whether the values are expected to be equal.</param>
    private void RecordResult(int expected, string message, bool shouldEqual)
    {
        Expected = expected;
        var matches = shouldEqual ? Actual == Expected : Actual != Expected;
        var count = Logging.LogEntries.Count(entry => entry.IsAssertion) + 1;
        Logging.Write($"{Environment.NewLine}{count}. ASSERTION: Expected {(shouldEqual ? "equality" : "inequality")} for '{message}'{Environment.NewLine}Expected: {Expected}{Environment.NewLine}Actual: {Actual}{Environment.NewLine}");

        if (matches)
        {
            Logging.Pass(message, $"Actual and expected values satisfy the assertion for '{message}'", true);
        } else
        {
            Logging.Fail(message, new ErrorMessage($"Expected {(shouldEqual ? "" : "not ")} '{Expected}' but was '{Actual}'"), true, failHard);
        }
    }
}