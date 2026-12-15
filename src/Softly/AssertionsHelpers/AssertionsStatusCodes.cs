namespace Softly.AssertionsHelpers;

/// <summary>
/// Class for asserting HTTP status codes.
/// Provides methods to verify expected and actual HTTP status codes
/// with detailed logging functionality.
/// </summary>
public class AssertionsStatusCodes(HttpStatusCode actual, BaseLog logging, bool failHard = false, AssertionOptions? assertionOptions = null) : IAssertionsStatusCodes
{
    private readonly AssertionOptions? _assertionOptions = assertionOptions;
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
    public void Equals(HttpStatusCode expected, string? message = null)
    {
        Record(Actual == expected, message, $"Expected status code {expected} but was {Actual}.", "Equals", expected.ToString(), Actual.ToString());
    }

    /// <inheritdoc/>
    public void IsSuccess(string? message = null) => Record(IsStatusInRange(200, 299), message, $"Expected a 2xx success status but was {(int)Actual} ({Actual}).", "IsSuccess", "2xx success status", $"{(int)Actual} ({Actual})");

    /// <inheritdoc/>
    public void IsRedirection(string? message = null) => Record(IsStatusInRange(300, 399), message, $"Expected a 3xx redirection status but was {(int)Actual} ({Actual}).", "IsRedirection", "3xx redirection status", $"{(int)Actual} ({Actual})");

    /// <inheritdoc/>
    public void IsClientError(string? message = null) => Record(IsStatusInRange(400, 499), message, $"Expected a 4xx client-error status but was {(int)Actual} ({Actual}).", "IsClientError", "4xx client-error status", $"{(int)Actual} ({Actual})");

    /// <inheritdoc/>
    public void IsServerError(string? message = null) => Record(IsStatusInRange(500, 599), message, $"Expected a 5xx server-error status but was {(int)Actual} ({Actual}).", "IsServerError", "5xx server-error status", $"{(int)Actual} ({Actual})");

    /// <inheritdoc/>
    public void IsInRange(HttpStatusCode minimum, HttpStatusCode maximum, string? message = null)
    {
        if ((int)minimum > (int)maximum)
        {
            throw new ArgumentException("The minimum status code cannot be greater than the maximum status code.", nameof(minimum));
        }

        Record((int)Actual >= (int)minimum && (int)Actual <= (int)maximum, message,
            $"Expected status code '{Actual}' to be in inclusive range [{minimum}, {maximum}].", "IsInRange", $"[{minimum}, {maximum}]", Actual.ToString());
    }

    /// <inheritdoc/>
    public void IsOk(string? message = null) => Equals(HttpStatusCode.OK, message);

    /// <inheritdoc/>
    public void IsCreated(string? message = null) => Equals(HttpStatusCode.Created, message);

    /// <inheritdoc/>
    public void IsNoContent(string? message = null) => Equals(HttpStatusCode.NoContent, message);

    /// <inheritdoc/>
    public void IsBadRequest(string? message = null) => Equals(HttpStatusCode.BadRequest, message);

    /// <inheritdoc/>
    public void IsUnauthorized(string? message = null) => Equals(HttpStatusCode.Unauthorized, message);

    /// <inheritdoc/>
    public void IsForbidden(string? message = null) => Equals(HttpStatusCode.Forbidden, message);

    /// <inheritdoc/>
    public void IsNotFound(string? message = null) => Equals(HttpStatusCode.NotFound, message);

    private bool IsStatusInRange(int minimum, int maximum) => (int)Actual >= minimum && (int)Actual <= maximum;

    private void Record(bool passed, string? message, string failureReason, string assertion, string expected, string actual)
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
}
