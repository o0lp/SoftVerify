using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace SoftVerify.Assertions;

/// <summary>
/// Class for asserting HTTP status codes.
/// Provides methods to verify expected and actual HTTP status codes
/// with detailed logging functionality.
/// </summary>
public class AssertionsStatusCodes(HttpStatusCode actual, BaseLog logging) : IAssertionsStatusCodes
{
    /// <summary>
    /// Property for logging mechanism used to record assertion results.
    /// </summary>
    public BaseLog Logging { get; } = logging;

    /// <summary>
    /// Property for the actual HTTP status code to be verified.
    /// </summary>
    public HttpStatusCode Actual { get; } = actual;

    /// <summary>
    /// Verifies that the actual HTTP status code matches the expected status code.
    /// Logs assertion details including success or failure information.
    /// </summary>
    /// <param name="expected">The Expected Status Code</param>
    /// <param name="message">A descriptive message for the assertion being performed.</param>
    public void Equals(HttpStatusCode expected, string message)
    {
        ToHaveStatusCode(expected, message);
    }

    /// <summary>
    /// Verifies that the actual HTTP status code matches the expected status code.
    /// Logs assertion details including success or failure information.
    /// </summary>
    /// <param name="expected">The Expected Status Code</param>
    /// <param name="message">A descriptive message for the assertion being performed.</param>
    private void ToHaveStatusCode(HttpStatusCode expected, string message)
    {
        try
        {
            var count = Logging.LogEntries.Count(x => x.IsAssertion) + 1;
            // Create a detailed log message describing the assertion.
            var description = new StringBuilder()
                .AppendLine()
                .AppendLine($"{count}. ASSERTION: Checking status codes for '{message}'")
                .AppendLine($"Expected Status Code: {expected.ToString()}")
                .AppendLine($"Actual Status Code: {Actual.ToString()}"); // Convert actual status code to lowercase for readability.

            Logging.Write(description.ToString());
            // Perform the assertion to check if the status codes match.
            Assert.AreEqual(expected, Actual, $"Expected and Actual values are not equal for '{message}'");
            Logging.Pass(message, $"Value is {Actual.ToString()} for '{message}'", true); // Log the successful assertion.
        } catch (AssertFailedException)
        {
            // Handle assertion failure and create an error message with details.
            Logging.Fail(message,
                new ErrorMessage(new StringBuilder().AppendLine($"Expected the Status Code to be {expected.ToString()} but was {Actual.ToString()}")
                    .ToString()), true);
        } catch (Exception e)
        {
            // Handle unexpected exceptions and log an error message with the exception details.
            var errorMessage = new ErrorMessage(e);
            Logging.Error(message, errorMessage, true);
        }
    }
}