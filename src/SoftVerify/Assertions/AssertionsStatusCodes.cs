namespace SoftVerify.Assertions;

/// <summary>
/// Class for asserting HTTP status codes.
/// Provides methods to verify expected and actual HTTP status codes
/// with detailed logging functionality.
/// </summary>
public class AssertionsStatusCodes(HttpStatusCode actual, BaseLog logging, bool failHard = false) : IAssertionsStatusCodes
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
        var matches = Actual == expected;
        var count = Logging.LogEntries.Count(entry => entry.IsAssertion) + 1;
        Logging.Write($"{Environment.NewLine}{count}. ASSERTION: Checking status code for '{message}'{Environment.NewLine}Expected: {expected}{Environment.NewLine}Actual: {Actual}{Environment.NewLine}");

        if (matches)
        {
            Logging.Pass(message, $"Status code is {Actual} for '{message}'", true);
        } else
        {
            Logging.Fail(message, new ErrorMessage($"Expected status code {expected} but was {Actual}"), true, failHard);
        }
    }
}