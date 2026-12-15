namespace Softly.AssertionsHelpers;

/// <summary>Implements soft assertions for <see cref="TimeSpan"/> values.</summary>
public sealed class AssertionsTimeSpans(TimeSpan actual, BaseLog logging, bool failHard = false, AssertionOptions? assertionOptions = null) : IAssertionsTimeSpans
{
    /// <summary>Gets the log used to record assertion results.</summary>
    public BaseLog Logging { get; } = logging;

    /// <inheritdoc/>
    public void Equals(TimeSpan expected, string? message = null) => Record(actual == expected, message, $"Expected '{expected}', actual '{actual}'.", "Equals", expected.ToString());

    /// <inheritdoc/>
    public void DoesNotEqual(TimeSpan expected, string? message = null) => Record(actual != expected, message, $"Expected a value other than '{expected}'.", "DoesNotEqual", $"not {expected}");

    /// <inheritdoc/>
    public void IsGreaterThan(TimeSpan expected, string? message = null) => Record(actual > expected, message, $"Expected '{actual}' to be greater than '{expected}'.", "IsGreaterThan", $"greater than {expected}");

    /// <inheritdoc/>
    public void IsLessThan(TimeSpan expected, string? message = null) => Record(actual < expected, message, $"Expected '{actual}' to be less than '{expected}'.", "IsLessThan", $"less than {expected}");

    /// <inheritdoc/>
    public void IsCloseTo(TimeSpan expected, TimeSpan tolerance, string? message = null)
    {
        if (tolerance < TimeSpan.Zero)
        {
            throw new ArgumentOutOfRangeException(nameof(tolerance), "The tolerance cannot be negative.");
        }

        Record((actual - expected).Duration() <= tolerance, message, $"Expected '{actual}' to be within '{tolerance}' of '{expected}'.", "IsCloseTo", $"{expected} ± {tolerance}");
    }

    /// <inheritdoc/>
    public void IsInRange(TimeSpan minimum, TimeSpan maximum, string? message = null)
    {
        if (minimum > maximum)
        {
            throw new ArgumentException("The minimum cannot be greater than the maximum.", nameof(minimum));
        }

        Record(actual >= minimum && actual <= maximum, message, $"Expected '{actual}' to be in range [{minimum}, {maximum}].", "IsInRange", $"[{minimum}, {maximum}]");
    }

    private void Record(bool passed, string? message, string failureReason, string assertion, string expected) =>
        AssertionRecorder.Record(Logging, failHard, assertionOptions, passed, message, failureReason, assertion, expected, actual.ToString());
}
