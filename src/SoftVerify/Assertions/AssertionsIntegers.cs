using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace SoftVerify.Assertions;

/// <summary>
/// Provides assertion methods for integer values and logs assertion results.
/// </summary>
public class AssertionsIntegers(int actual, BaseLog logging) : IAssertionsIntegers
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
    public void Equals(int expected, string message)
    {
        Expected = expected; // Update the expected value
        AreEqual(message); // Perform equality check
    }

    /// <summary>
    /// Checks if the actual value does not match the expected value and provides a message if it does.
    /// </summary>
    /// <param name="expected">The expected value to compare against.</param>
    /// <param name="message">The message to display if the values do not match.</param>
    public void DoesNotEqual(int expected, string message)
    {
        Expected = expected; // Update the expected value
        AreNotEqual(message); // Perform inequality check
    }

    /// <summary>
    /// Verifies that the actual integer value equals the expected integer value.
    /// Logs the results or errors and handles exceptions.
    /// </summary>
    /// <param name="message">A descriptive message for the assertion.</param>
    private void AreEqual(string message)
    {
        try
        {
            // Count the number of previous assertions for logging context.
            var count = Logging.LogEntries.Count(x => x.IsAssertion) + 1;
            var description = new StringBuilder()
                .AppendLine()
                .AppendLine($"{count} ASSERTION: Checking Int are equal for '{message}'")
                .AppendLine($"Expected: {Expected}")
                .AppendLine($"Actual: {Actual}");

            // Log the description of the assertion.
            Logging.Write(description.ToString());
            // Check if the actual value equals the expected value.
            Assert.AreEqual(Expected, Actual, $"Expected and Actual values are not equal for '{message}'");
            // Log the successful assertion.
            Logging.Pass(message, $"Actual Int and Expected Int are equal for '{message}'", true);
        } catch (AssertFailedException)
        {
            // Handle assertion failure and log the failure details.
            var failMessage = new StringBuilder()
                .AppendLine($"Actual and Expected are not equal for '{message}'")
                .AppendLine($"Expected: {Expected}")
                .AppendLine($"Actual: {Actual}");
            var errorMessage = new ErrorMessage(failMessage.ToString());

            Logging.Fail(message, errorMessage, true);
        } catch (Exception e)
        {
            // Handle unexpected exceptions and log the error.
            var errorMessage = new ErrorMessage(e);
            Logging.Error(message, errorMessage, true);
        }
    }

    /// <summary>
    /// Verifies that the actual integer value does not equal the expected integer value.
    /// Logs the results or errors and handles exceptions.
    /// </summary>
    /// <param name="message">A descriptive message for the assertion.</param>
    private void AreNotEqual(string message)
    {
        try
        {
            // Count the number of previous assertions for logging context.
            var count = Logging.LogEntries.Count(x => x.IsAssertion) + 1;
            var description = new StringBuilder()
                .AppendLine()
                .AppendLine($"{count}. ASSERTION: Checking Int are not equal for '{message}'")
                .AppendLine($"Expected: {Expected}")
                .AppendLine($"Actual: {Actual}");

            // Log the description of the assertion.
            Logging.Write(description.ToString());
            // Check if the actual value does not equal the expected value.
            Assert.AreNotEqual(Expected, Actual, $"Expected and Actual values are equal for '{message}'");
            // Log the successful assertion.
            Logging.Pass(message, $"Actual Int and Expected Int are NOT equal for '{message}'", true);
        } catch (AssertFailedException)
        {
            // Handle assertion failure and log the failure details.
            var failMessage = new StringBuilder()
                .AppendLine($"Actual and Expected are equal for '{message}'")
                .AppendLine($"Expected: {Expected}")
                .AppendLine($"Actual: {Actual}");
            var errorMessage = new ErrorMessage(failMessage.ToString());

            Logging.Fail(message, errorMessage, true);
        } catch (Exception e)
        {
            // Handle unexpected exceptions and log the error.
            var errorMessage = new ErrorMessage(e);
            Logging.Error(message, errorMessage, true);
        }
    }
}