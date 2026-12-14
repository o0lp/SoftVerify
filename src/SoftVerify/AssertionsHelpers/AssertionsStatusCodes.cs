namespace SoftVerify.AssertionsHelpers;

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
        Record(Actual == expected, message, $"Expected status code {expected} but was {Actual}.");
    }

    /// <inheritdoc/>
    public void IsSuccess(string message) => Record(IsStatusInRange(200, 299), message, $"Expected a 2xx success status but was {(int)Actual} ({Actual}).");

    /// <inheritdoc/>
    public void IsRedirection(string message) => Record(IsStatusInRange(300, 399), message, $"Expected a 3xx redirection status but was {(int)Actual} ({Actual}).");

    /// <inheritdoc/>
    public void IsClientError(string message) => Record(IsStatusInRange(400, 499), message, $"Expected a 4xx client-error status but was {(int)Actual} ({Actual}).");

    /// <inheritdoc/>
    public void IsServerError(string message) => Record(IsStatusInRange(500, 599), message, $"Expected a 5xx server-error status but was {(int)Actual} ({Actual}).");

    /// <inheritdoc/>
    public void IsInRange(HttpStatusCode minimum, HttpStatusCode maximum, string message)
    {
        if ((int)minimum > (int)maximum)
        {
            throw new ArgumentException("The minimum status code cannot be greater than the maximum status code.", nameof(minimum));
        }

        Record((int)Actual >= (int)minimum && (int)Actual <= (int)maximum, message,
            $"Expected status code '{Actual}' to be in inclusive range [{minimum}, {maximum}].");
    }

    private bool IsStatusInRange(int minimum, int maximum) => (int)Actual >= minimum && (int)Actual <= maximum;

    private void Record(bool passed, string message, string failureReason)
    {
        if (passed)
        {
            Logging.Pass(message, $"Status-code assertion passed for '{message}'.", true);
        } else
        {
            Logging.Fail(message, new ErrorMessage(failureReason), true, failHard);
        }
    }
}