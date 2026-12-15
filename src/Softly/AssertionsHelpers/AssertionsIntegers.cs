namespace Softly.AssertionsHelpers;

/// <summary>
/// Provides assertion methods for integer values and logs assertion results.
/// </summary>
public class AssertionsIntegers(int actual, BaseLog logging, bool failHard = false, AssertionOptions? assertionOptions = null) : IAssertionsIntegers
{
    private readonly AssertionOptions? _assertionOptions = assertionOptions;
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
    public void Equals(int expected, string? message = null) => RecordResult(expected, message, shouldEqual: true);

    /// <summary>
    /// Checks if the actual value does not match the expected value and provides a message if it does.
    /// </summary>
    /// <param name="expected">The expected value to compare against.</param>
    /// <param name="message">The message to display if the values do not match.</param>
    public void DoesNotEqual(int expected, string? message = null) => RecordResult(expected, message, shouldEqual: false);

    /// <inheritdoc/>
    public void IsGreaterThan(int expected, string? message = null) => RecordComparison(Actual > expected, expected, message, "greater than");

    /// <inheritdoc/>
    public void IsGreaterThanOrEqualTo(int expected, string? message = null) => RecordComparison(Actual >= expected, expected, message, "greater than or equal to");

    /// <inheritdoc/>
    public void IsLessThan(int expected, string? message = null) => RecordComparison(Actual < expected, expected, message, "less than");

    /// <inheritdoc/>
    public void IsLessThanOrEqualTo(int expected, string? message = null) => RecordComparison(Actual <= expected, expected, message, "less than or equal to");

    /// <inheritdoc/>
    public void IsInRange(int minimum, int maximum, string? message = null)
    {
        if (minimum > maximum)
        {
            throw new ArgumentException("The minimum value cannot be greater than the maximum value.", nameof(minimum));
        }

        RecordComparison(Actual >= minimum && Actual <= maximum, minimum, message, $"in inclusive range [{minimum}, {maximum}]");
    }

    /// <inheritdoc/>
    public void IsCloseTo(int expected, int tolerance, string? message = null)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(tolerance);

        RecordComparison(Math.Abs((long)Actual - expected) <= tolerance, expected, message, $"within tolerance {tolerance} of");
    }

    /// <summary>
    /// Records whether the actual and expected values satisfy the selected comparison.
    /// </summary>
    /// <param name="expected">The expected value to compare against.</param>
    /// <param name="message">A descriptive message for the assertion.</param>
    /// <param name="shouldEqual">Whether the values are expected to be equal.</param>
    private void RecordResult(int expected, string? message, bool shouldEqual)
    {
        Expected = expected;
        var matches = shouldEqual ? Actual == Expected : Actual != Expected;
        var description = new StringBuilder()
            .AppendLine(CultureInfo.InvariantCulture, $"Assertion: {(shouldEqual ? "Equals" : "DoesNotEqual")}")
            .AppendLine(CultureInfo.InvariantCulture, $"Expected: {Expected}")
            .AppendLine(CultureInfo.InvariantCulture, $"Actual: {Actual}")
            .ToString();

        if (matches)
        {
            Logging.Pass(message, $"Actual and expected values satisfy the assertion for '{message}'", true, description, _assertionOptions);
        } else
        {
            Logging.Fail(message, new ErrorMessage($"Expected {(shouldEqual ? "" : "not ")} '{Expected}' but was '{Actual}'"), true, failHard, description, _assertionOptions);
        }
    }

    private void RecordComparison(bool passed, int expected, string? message, string comparison)
    {
        Expected = expected;
        var description = new StringBuilder()
            .AppendLine("Assertion: Numeric comparison")
            .AppendLine(CultureInfo.InvariantCulture, $"Expected: {expected}")
            .AppendLine(CultureInfo.InvariantCulture, $"Actual: {Actual}")
            .AppendLine(CultureInfo.InvariantCulture, $"Requirement: {comparison}")
            .ToString();

        if (passed)
        {
            Logging.Pass(message, $"Numeric assertion passed for '{message}'.", true, description, _assertionOptions);
        } else
        {
            Logging.Fail(message, new ErrorMessage($"Expected '{Actual}' to be {comparison} '{expected}'."), true, failHard, description, _assertionOptions);
        }
    }
}
