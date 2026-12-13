namespace SoftVerify.Assertions.Interfaces;

/// <summary>
/// Interface for verifying HTTP status code assertions.
/// Provides properties to retrieve the expected and actual status codes
/// and a method to validate their equality with detailed logging.
/// </summary>
public interface IAssertionsStatusCodes
{
    /// <summary>
    /// Gets the logging mechanism used to record assertion results and details.
    /// </summary>
    BaseLog Logging { get; }

    /// <summary>
    /// Gets the actual HTTP status code that is being verified.
    /// </summary>
    HttpStatusCode Actual { get; }

    /// <summary>
    /// Validates that the actual HTTP status code matches the expected status code.
    /// Logs the assertion result, including success or failure details, using the provided message.
    /// </summary>
    /// <param name="expected">The Expected Status Code</param>
    /// <param name="message">A descriptive message for the assertion being validated.</param>
    void Equals(HttpStatusCode expected, string message);
}