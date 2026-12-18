namespace Softly.AssertionsHelpers;

/// <summary>Implements soft assertions for <see cref="Uri"/> values.</summary>
public sealed class AssertionsUris(Uri? actual, BaseLog logging, bool failHard = false, AssertionOptions? assertionOptions = null) : IAssertionsUris
{
    private static readonly char[] QuerySeparator = ['&'];
    private static readonly char[] ValueSeparator = ['='];

    /// <summary>Gets the log used to record assertion results.</summary>
    public BaseLog Logging { get; } = logging;

    /// <inheritdoc/>
    public void IsNull(string? message = null) => Record(actual is null, message, "Expected the URI to be null.", "IsNull", "<null>");

    /// <inheritdoc/>
    public void IsNotNull(string? message = null) => Record(actual is not null, message, "Expected the URI not to be null.", "IsNotNull", "not null");

    /// <inheritdoc/>
    public void Equals(Uri expected, string? message = null)
    {
        Guard.ThrowIfNull(expected);
        Record(actual is not null && actual.Equals(expected), message, $"Expected '{expected}', actual '{Text}'.", "Equals", expected.OriginalString);
    }

    /// <inheritdoc/>
    public void HasScheme(string expected, string? message = null) => Record(IsAbsolute && string.Equals(actual!.Scheme, expected, StringComparison.OrdinalIgnoreCase), message,
        $"Expected scheme '{expected}', actual '{Text}'.", "HasScheme", expected);

    /// <inheritdoc/>
    public void HasHost(string expected, string? message = null) => Record(IsAbsolute && string.Equals(actual!.Host, expected, StringComparison.OrdinalIgnoreCase), message,
        $"Expected host '{expected}', actual '{Text}'.", "HasHost", expected);

    /// <inheritdoc/>
    public void HasPath(string expected, string? message = null) => Record(IsAbsolute && string.Equals(actual!.AbsolutePath, expected, StringComparison.Ordinal), message,
        $"Expected path '{expected}', actual '{Text}'.", "HasPath", expected);

    /// <inheritdoc/>
    public void HasQueryParameter(string name, string? expectedValue = null, string? message = null)
    {
        Guard.ThrowIfNullOrEmpty(name);
        var found = false;
        if (IsAbsolute)
        {
            foreach (var pair in actual!.Query.TrimStart('?').Split(QuerySeparator, StringSplitOptions.RemoveEmptyEntries))
            {
                var parts = pair.Split(ValueSeparator, 2);
                if (string.Equals(Uri.UnescapeDataString(parts[0]), name, StringComparison.Ordinal) &&
                    (expectedValue is null || (parts.Length == 2 && string.Equals(Uri.UnescapeDataString(parts[1]), expectedValue, StringComparison.Ordinal))))
                {
                    found = true;
                    break;
                }
            }
        }

        var expected = expectedValue is null ? $"query parameter '{name}'" : $"query parameter '{name}={expectedValue}'";
        Record(found, message, $"Expected {expected} in '{Text}'.", "HasQueryParameter", expected);
    }

    private bool IsAbsolute => actual is { IsAbsoluteUri: true };

    private string Text => actual?.OriginalString ?? "<null>";

    private void Record(bool passed, string? message, string failureReason, string assertion, string expected) =>
        AssertionRecorder.Record(Logging, failHard, assertionOptions, passed, message, failureReason, assertion, expected, Text);
}
