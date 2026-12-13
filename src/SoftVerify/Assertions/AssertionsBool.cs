using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace SoftVerify.Assertions;

/// <summary>
/// Provides assertion methods for boolean values and logs assertion results.
/// </summary>
public class AssertionsBool(bool actual, BaseLog logging) : IAssertionsBool
{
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
    public void IsTrue(string message)
    {
        try
        {
            try
            {
                // Count the number of previous assertions for logging context
                var count = Logging.LogEntries.Count(x => x.IsAssertion) + 1;
                var description = new StringBuilder()
                    .AppendLine()
                    .AppendLine($"{count}. ASSERTION: Checking value is true for '{message}'")
                    .AppendLine("Expected Value: true")
                    .AppendLine($"Actual Value: {ActualValue.ToString().ToLower()}");

                Logging.Write(description.ToString());
                Assert.IsTrue(ActualValue, $"Expected the value to be True but was {ActualValue}");
                Logging.Pass(message, $"Value is {ActualValue} for '{message}'", true);
            } catch (AssertFailedException)
            {
                // Log failure with error details if assertion fails
                Logging
                    .Fail(message, new ErrorMessage(new StringBuilder().AppendLine($"Expected the value to be True but was {ActualValue}").ToString()), true);
            }
        } catch (Exception e)
        {
            // Log unexpected errors during assertion
            var errorMessage = new ErrorMessage(e);
            Logging.Error(message, errorMessage, true);
        }
    }

    /// <summary>
    /// Asserts that the actual boolean value is false.
    /// Logs the result and assertion context using the provided message.
    /// </summary>
    /// <param name="message">A descriptive message for the assertion.</param>
    public void IsFalse(string message)
    {
        try
        {
            // Count the number of previous assertions for logging context
            var count = Logging.LogEntries.Count(x => x.IsAssertion) + 1;
            var description = new StringBuilder()
                .AppendLine()
                .AppendLine($"{count}. ASSERTION: Checking value is false for '{message}'")
                .AppendLine("Expected Value: false")
                .AppendLine($"Actual Value: {ActualValue.ToString().ToLower()}");

            Logging.Write(description.ToString());
            Assert.IsFalse(ActualValue, $"Expected the value to be False but was {ActualValue}");
            Logging.Pass(message, $"Value is {ActualValue} for '{message}'", true);
        } catch (AssertFailedException)
        {
            // Log failure with error details if assertion fails
            Logging.Fail(message,
                new ErrorMessage(new StringBuilder().AppendLine($"Expected the value to be False but was {ActualValue}")
                    .ToString()), true);
        } catch (Exception e)
        {
            // Log unexpected errors during assertion
            var errorMessage = new ErrorMessage(e);
            Logging.Error(message, errorMessage, true);
        }
    }
}