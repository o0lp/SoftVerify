namespace Softly.AssertionsHelpers;

/// <summary>Implements soft assertions for <see cref="HttpResponseMessage"/> values.</summary>
public sealed class AssertionsHttpResponses(HttpResponseMessage? actual, BaseLog logging, bool failHard = false, AssertionOptions? assertionOptions = null) : IAssertionsHttpResponses
{
    /// <summary>Gets the log used to record assertion results.</summary>
    public BaseLog Logging { get; } = logging;

    /// <inheritdoc/>
    public void HasStatus(HttpStatusCode expected, string? message = null) => Record(actual?.StatusCode == expected, message,
        $"Expected status code {expected} but was {StatusText}.", "HasStatus", expected.ToString(), StatusText);

    /// <inheritdoc/>
    public void IsSuccess(string? message = null) => Record(actual is { IsSuccessStatusCode: true }, message,
        $"Expected a 2xx success status but was {StatusText}.", "IsSuccess", "2xx success status", StatusText);

    /// <inheritdoc/>
    public void HasHeader(string name, string? message = null) => Record(TryGetHeader(name, out _), message,
        $"Expected header '{name}' to be present.", "HasHeader", $"header '{name}'", HeaderNames());

    /// <inheritdoc/>
    public void HasHeaderValue(string name, string expected, string? message = null)
    {
        var found = TryGetHeader(name, out var values);
        var actualText = found ? string.Join(", ", values) : "<header not found>";
        Record(found && values.Contains(expected, StringComparer.Ordinal), message, $"Expected header '{name}' to contain '{expected}', but was {actualText}.",
            "HasHeaderValue", $"{name}: {expected}", actualText);
    }

    /// <inheritdoc/>
    public void HasContentType(string mediaType, string? message = null)
    {
        var actualType = actual?.Content?.Headers.ContentType?.MediaType;
        Record(string.Equals(actualType, mediaType, StringComparison.OrdinalIgnoreCase), message, $"Expected content type '{mediaType}' but was '{actualType ?? "<none>"}'.",
            "HasContentType", mediaType, actualType ?? "<none>");
    }

    /// <inheritdoc/>
    public async Task ContentContainsAsync(string expected, string? message = null)
    {
        Guard.ThrowIfNull(expected);
        var body = actual?.Content is null ? null : await actual.Content.ReadAsStringAsync().ConfigureAwait(false);
#if NETSTANDARD2_0
        Record(body is not null && body.IndexOf(expected, StringComparison.Ordinal) >= 0, message, $"Expected the response body to contain '{expected}'.",
            "ContentContains", $"body contains '{expected}'", body ?? "<no content>");
#else
        Record(body is not null && body.Contains(expected, StringComparison.Ordinal), message, $"Expected the response body to contain '{expected}'.",
            "ContentContains", $"body contains '{expected}'", body ?? "<no content>");
#endif
    }

    private string StatusText => actual is null ? "<null response>" : $"{(int)actual.StatusCode} ({actual.StatusCode})";

    private string HeaderNames() => actual is null ? "<null response>" : string.Join(", ", actual.Headers.Concat(actual.Content?.Headers ?? Enumerable.Empty<KeyValuePair<string, IEnumerable<string>>>()).Select(header => header.Key));

    private bool TryGetHeader(string name, out IEnumerable<string> values)
    {
        values = [];
        if (actual is null)
        {
            return false;
        }

        return actual.Headers.TryGetValues(name, out values!) || (actual.Content?.Headers.TryGetValues(name, out values!) ?? false);
    }

    private void Record(bool passed, string? message, string failureReason, string assertion, string expected, string actualText) =>
        AssertionRecorder.Record(Logging, failHard, assertionOptions, passed, message, failureReason, assertion, expected, actualText);
}
