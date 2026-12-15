namespace Softly.AssertionsHelpers.Interfaces;

/// <summary>Defines soft assertions for <see cref="HttpResponseMessage"/> values.</summary>
public interface IAssertionsHttpResponses
{
    /// <summary>Asserts that the response has the expected status code.</summary>
    void HasStatus(HttpStatusCode expected, string? message = null);

    /// <summary>Asserts that the response has a 2xx success status.</summary>
    void IsSuccess(string? message = null);

    /// <summary>Asserts that the response contains the named header (response or content header).</summary>
    void HasHeader(string name, string? message = null);

    /// <summary>Asserts that the named header contains the expected value.</summary>
    void HasHeaderValue(string name, string expected, string? message = null);

    /// <summary>Asserts that the response content type has the expected media type, such as <c>application/json</c>.</summary>
    void HasContentType(string mediaType, string? message = null);

    /// <summary>Asserts that the response body contains the expected text.</summary>
    Task ContentContainsAsync(string expected, string? message = null);
}
