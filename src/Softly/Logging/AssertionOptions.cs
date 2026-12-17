namespace Softly.Logging;

/// <summary>Controls passing assertion output for a test log or an individual assertion.</summary>
public sealed record AssertionOptions
{
    private int? _maxDetailLength;

    /// <summary>Gets the default options, which write passing assertions with their details.</summary>
    public static AssertionOptions Default { get; } = new();

    /// <summary>Gets whether passing assertion lines are written. Defaults to <see langword="true"/>.</summary>
    public bool LogPassingAssertions { get; init; } = true;

    /// <summary>Gets whether expected and actual details are included with passing assertions. Defaults to <see langword="true"/>.</summary>
    public bool LogDetailedPassingAssertions { get; init; } = true;

    /// <summary>Gets whether assertion failures should throw immediately. Defaults to <see langword="false"/>.</summary>
    public bool FailHard { get; init; }

    /// <summary>Gets whether string comparisons should ignore case when no per-comparison setting is supplied. Defaults to <see langword="false"/>.</summary>
    public bool IgnoreCase { get; init; }

    /// <summary>Gets whether common secrets (password, client_secret, pw, token, api_key and similar) in URL query strings and JSON properties are masked in logs. Defaults to <see langword="true"/>.</summary>
    public bool RedactSensitiveValues { get; init; } = true;

    /// <summary>Gets an optional callback that rewrites log text, for example to mask organisation-specific secrets, before it is written or stored.</summary>
    public Func<string, string>? Redact { get; init; }

    /// <summary>
    /// Gets an optional callback invoked after each failed assertion is recorded, for example to capture a screenshot or response body and
    /// attach it with <see cref="BaseLog.AddResultFilePath(string)"/>. Exceptions thrown by the callback are logged as warnings and never fail the test.
    /// </summary>
    public Action<AssertionFailure>? OnFailure { get; init; }

    /// <summary>Gets the maximum length of the message, details and failure reason written for one assertion; longer text is truncated. <see langword="null"/> means unlimited. Values must be non-negative.</summary>
    public int? MaxDetailLength
    {
        get => _maxDetailLength;
        init
        {
            if (value is < 0)
            {
                throw new ArgumentOutOfRangeException(nameof(MaxDetailLength), "Maximum detail length cannot be negative.");
            }

            _maxDetailLength = value;
        }
    }
}
