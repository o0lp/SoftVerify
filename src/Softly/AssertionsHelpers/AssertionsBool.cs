namespace Softly.AssertionsHelpers;

/// <summary>
/// Provides assertion methods for boolean values and logs assertion results.
/// </summary>
public class AssertionsBool(bool actual, BaseLog logging, bool failHard = false, AssertionOptions? assertionOptions = null) : IAssertionsBool
{
    private readonly AssertionOptions? _assertionOptions = assertionOptions;
    /// <summary>
    /// Gets the logging mechanism used to record assertion results.
    /// </summary>
    public BaseLog Logging { get; } = logging;

    /// <summary>
    /// Gets the actual boolean value being asserted.
    /// </summary>
    public bool ActualValue { get; } = actual;

    /// <summary>
    /// Asserts that the actual boolean value is true.
    /// Logs the result and assertion context using the provided message.
    /// </summary>
    /// <param name="message">A descriptive message for the assertion.</param>
    public void IsTrue(string? message = null) => RecordAssertion(true, message);

    /// <summary>
    /// Asserts that the actual boolean value is false.
    /// Logs the result and assertion context using the provided message.
    /// </summary>
    /// <param name="message">A descriptive message for the assertion.</param>
    public void IsFalse(string? message = null) => RecordAssertion(false, message);

    private void RecordAssertion(bool expected, string? message)
    {
        var matches = ActualValue == expected;
        var description = new StringBuilder()
            .AppendLine(CultureInfo.InvariantCulture, $"Assertion: Is{(expected ? "True" : "False")}")
            .AppendLine(CultureInfo.InvariantCulture, $"Expected: {expected}")
            .AppendLine(CultureInfo.InvariantCulture, $"Actual: {ActualValue}")
            .ToString();

        if (matches)
        {
            Logging.Pass(message, $"Value is {ActualValue} for '{message}'", true, description, _assertionOptions);
        } else
        {
            Logging.Fail(message, new ErrorMessage($"Expected value to be {expected} but was {ActualValue}"), true, failHard, description, _assertionOptions);
        }
    }
}
