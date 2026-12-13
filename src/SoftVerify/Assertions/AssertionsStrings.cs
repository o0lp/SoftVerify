namespace SoftVerify.Assertions;

/// <summary>
/// Provides assertion methods for nullable string values.
/// </summary>
public class AssertionsStrings(string? actual, BaseLog logging, bool failHard = false) : IAssertionsStrings
{
    /// <summary>
    /// Gets the logging mechanism used to record assertion results.
    /// </summary>
    public BaseLog Logging { get; } = logging;

    /// <summary>
    /// Gets the expected string value for the most recent assertion.
    /// </summary>
    public string? Expected { get; private set; }

    /// <summary>
    /// Gets the actual string value to be validated.
    /// </summary>
    public string? Actual { get; } = actual;

    /// <inheritdoc/>
    public void Equals(string? expected, string message, bool ignoreCase = false)
    {
        Expected = expected;
        var comparison = ignoreCase ? StringComparison.OrdinalIgnoreCase : StringComparison.Ordinal;
        RecordResult(string.Equals(Actual, expected, comparison), message, $"equal to '{expected}'");
    }

    /// <inheritdoc/>
    public void DoesNotEqual(string? expected, string message, bool ignoreCase = false)
    {
        Expected = expected;
        var comparison = ignoreCase ? StringComparison.OrdinalIgnoreCase : StringComparison.Ordinal;
        RecordResult(!string.Equals(Actual, expected, comparison), message, $"not equal to '{expected}'");
    }

    /// <inheritdoc/>
    public void Contains(string expected, string message, bool ignoreCase = false)
    {
        ArgumentNullException.ThrowIfNull(expected);
        Expected = expected;
        var comparison = ignoreCase ? StringComparison.OrdinalIgnoreCase : StringComparison.Ordinal;
        RecordResult(Actual?.Contains(expected, comparison) == true, message, $"contain '{expected}'");
    }

    /// <inheritdoc/>
    public void IsNullOrEmpty(string message)
    {
        Expected = null;
        RecordResult(string.IsNullOrEmpty(Actual), message, "be null or empty");
    }

    /// <inheritdoc/>
    public void IsNotNullOrEmpty(string message)
    {
        Expected = null;
        RecordResult(!string.IsNullOrEmpty(Actual), message, "not be null or empty");
    }

    private void RecordResult(bool passed, string message, string expectation)
    {
        var count = Logging.LogEntries.Count(entry => entry.IsAssertion) + 1;
        Logging.Write($"{Environment.NewLine}{count}. ASSERTION: Expected string to {expectation} for '{message}'. Actual: '{Actual ?? "<null>"}'{Environment.NewLine}");

        if (passed)
        {
            Logging.Pass(message, $"Actual string satisfies the assertion for '{message}'", true);
        } else
        {
            Logging.Fail(message, new ErrorMessage($"Expected string to {expectation}, but actual value was '{Actual ?? "<null>"}'"), true, failHard);
        }
    }
}