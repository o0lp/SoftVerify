namespace SoftVerify.AssertionsHelpers;

/// <summary>Provides date/time assertions using the supplied difference calculation.</summary>
/// <typeparam name="T">The date/time value type.</typeparam>
public sealed class AssertionsDateTimes<T>(T actual, BaseLog logging, Func<T, T, TimeSpan> difference, bool failHard = false) : IAssertionsDateTimes<T>
    where T : struct, IComparable<T>
{
    /// <summary>Gets the actual value.</summary>
    public T Actual { get; } = actual;

    /// <summary>Gets the log used to record assertion results.</summary>
    public BaseLog Logging { get; } = logging;

    /// <inheritdoc/>
    public void Equals(T expected, string message) => Record(Actual.CompareTo(expected) == 0, message, $"Expected '{expected}', actual '{Actual}'.");

    /// <inheritdoc/>
    public void IsBefore(T expected, string message) => Record(Actual.CompareTo(expected) < 0, message, $"Expected '{Actual}' to be before '{expected}'.");

    /// <inheritdoc/>
    public void IsAfter(T expected, string message) => Record(Actual.CompareTo(expected) > 0, message, $"Expected '{Actual}' to be after '{expected}'.");

    /// <inheritdoc/>
    public void IsWithin(T expected, TimeSpan tolerance, string message)
    {
        if (tolerance < TimeSpan.Zero)
        {
            throw new ArgumentOutOfRangeException(nameof(tolerance), "Tolerance cannot be negative.");
        }

        Record(difference(Actual, expected).Duration() <= tolerance, message,
            $"Expected '{Actual}' to be within '{tolerance}' of '{expected}'.");
    }

    private void Record(bool passed, string message, string failureReason)
    {
        if (passed)
        {
            Logging.Pass(message, $"Date/time assertion passed for '{message}'.", true);
        } else
        {
            Logging.Fail(message, new ErrorMessage(failureReason), true, failHard);
        }
    }
}
