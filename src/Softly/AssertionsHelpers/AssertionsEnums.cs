namespace Softly.AssertionsHelpers;

/// <summary>Provides assertions for enum values.</summary>
/// <typeparam name="TEnum">An enum type.</typeparam>
public sealed class AssertionsEnums<TEnum>(TEnum actual, BaseLog logging, bool failHard = false, AssertionOptions? assertionOptions = null) : IAssertionsEnums<TEnum>
    where TEnum : struct, Enum
{
    private readonly AssertionOptions? _assertionOptions = assertionOptions;
    /// <summary>Gets the actual value.</summary>
    public TEnum Actual { get; } = actual;

    /// <summary>Gets the log used to record assertion results.</summary>
    public BaseLog Logging { get; } = logging;

    /// <inheritdoc/>
    public void Equals(TEnum expected, string message) => Record(EqualityComparer<TEnum>.Default.Equals(Actual, expected), message,
        $"Expected '{expected}', actual '{Actual}'.", "Equals", expected.ToString(), Actual.ToString());

    /// <inheritdoc/>
    public void IsDefined(string message) => Record(Enum.IsDefined(Actual), message,
        CreateFailureReason($"a defined value of '{typeof(TEnum).Name}'", $"'{Actual}' is not a defined value."),
        "IsDefined", $"a defined value of '{typeof(TEnum).Name}'", Actual.ToString());

    /// <inheritdoc/>
    public void IsNotDefined(string message) => Record(!Enum.IsDefined(Actual), message,
        CreateFailureReason($"an undefined value of '{typeof(TEnum).Name}'", $"'{Actual}' is a defined value."),
        "IsNotDefined", $"an undefined value of '{typeof(TEnum).Name}'", Actual.ToString());

    private void Record(bool passed, string message, string failureReason, string assertion, string expected, string actual)
    {
        var details = new StringBuilder()
            .AppendLine(CultureInfo.InvariantCulture, $"Assertion: {assertion}")
            .AppendLine(CultureInfo.InvariantCulture, $"Expected: {expected}")
            .AppendLine(CultureInfo.InvariantCulture, $"Actual: {actual}")
            .ToString();

        if (passed)
        {
            Logging.Pass(message, failureReason, true, details, _assertionOptions);
        } else
        {
            Logging.Fail(message, new ErrorMessage(failureReason), true, failHard, details, _assertionOptions);
        }
    }

    private string CreateFailureReason(string expected, string details) => new StringBuilder()
        .AppendLine(CultureInfo.InvariantCulture, $"Expected: {expected}")
        .AppendLine(CultureInfo.InvariantCulture, $"Actual: '{Actual}'")
        .Append(CultureInfo.InvariantCulture, $"Details: {details}")
        .ToString();
}
