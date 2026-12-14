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
        CreateFailureReason($"a defined value of '{typeof(TEnum).Name}'", $"'{Actual}' is not a defined value."));

    /// <inheritdoc/>
    public void IsNotDefined(string message) => Record(!Enum.IsDefined(Actual), message,
        CreateFailureReason($"an undefined value of '{typeof(TEnum).Name}'", $"'{Actual}' is a defined value."));

    private void Record(bool passed, string message, string failureReason)
    {
        if (passed)
        {
            Logging.Pass(message, failureReason, true);
        } else
        {
            Logging.Fail(message, new ErrorMessage(failureReason), true, failHard);
        }
    }

    private string CreateFailureReason(string expected, string details) => new StringBuilder()
        .AppendLine($"Expected: {expected}")
        .AppendLine($"Actual: '{Actual}'")
        .Append($"Details: {details}")
        .ToString();
}
