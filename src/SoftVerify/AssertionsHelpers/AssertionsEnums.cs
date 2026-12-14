namespace SoftVerify.AssertionsHelpers;

/// <summary>Provides assertions for enum values.</summary>
/// <typeparam name="TEnum">An enum type.</typeparam>
public sealed class AssertionsEnums<TEnum>(TEnum actual, BaseLog logging, bool failHard = false) : IAssertionsEnums<TEnum>
    where TEnum : struct, Enum
{
    /// <summary>Gets the actual value.</summary>
    public TEnum Actual { get; } = actual;

    /// <summary>Gets the log used to record assertion results.</summary>
    public BaseLog Logging { get; } = logging;

    /// <inheritdoc/>
    public void Equals(TEnum expected, string message) => Record(EqualityComparer<TEnum>.Default.Equals(Actual, expected), message,
        $"Expected '{expected}', actual '{Actual}'.");

    /// <inheritdoc/>
    public void IsDefined(string message) => Record(Enum.IsDefined(Actual), message,
        $"'{Actual}' is not a defined value of '{typeof(TEnum).Name}'.");

    /// <inheritdoc/>
    public void IsNotDefined(string message) => Record(!Enum.IsDefined(Actual), message,
        $"'{Actual}' is a defined value of '{typeof(TEnum).Name}'.");

    private void Record(bool passed, string message, string failureReason)
    {
        if (passed)
        {
            Logging.Pass(message, $"Enum assertion passed for '{message}'.", true);
        } else
        {
            Logging.Fail(message, new ErrorMessage(failureReason), true, failHard);
        }
    }
}
