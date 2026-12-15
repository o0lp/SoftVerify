namespace Softly.AssertionsHelpers;

/// <summary>
/// Provides assertion methods for nullable string values.
/// </summary>
public class AssertionsStrings(string? actual, BaseLog logging, bool failHard = false, AssertionOptions? assertionOptions = null) : IAssertionsStrings
{
    private readonly AssertionOptions? _assertionOptions = assertionOptions;
    /// <summary>
    /// Gets the logging mechanism used to record assertion results.
    /// </summary>
    public BaseLog Logging { get; } = logging;

    /// <summary>
    /// Gets the expected string value for the most recent assertion.
    /// </summary>
    public string? Expected { get; private set; }

    /// <summary>
    /// Gets the actual string value to be validated.
    /// </summary>
    public string? Actual { get; } = actual;

    /// <inheritdoc/>
    public void Equals(string? expected, string? message = null, bool? ignoreCase = null)
    {
        Expected = expected;
        var comparison = GetComparison(ignoreCase);
        RecordResult(string.Equals(Actual, expected, comparison), message, $"equal to '{expected}'");
    }

    /// <inheritdoc/>
    public void DoesNotEqual(string? expected, string? message = null, bool? ignoreCase = null)
    {
        Expected = expected;
        var comparison = GetComparison(ignoreCase);
        RecordResult(!string.Equals(Actual, expected, comparison), message, $"not equal to '{expected}'");
    }

    /// <inheritdoc/>
    public void Contains(string expected, string? message = null, bool? ignoreCase = null)
    {
        ArgumentNullException.ThrowIfNull(expected);
        Expected = expected;
        var comparison = GetComparison(ignoreCase);
        RecordResult(Actual?.Contains(expected, comparison) == true, message, $"contain '{expected}'");
    }

    /// <inheritdoc/>
    public void IsNullOrEmpty(string? message = null)
    {
        Expected = null;
        RecordResult(string.IsNullOrEmpty(Actual), message, "be null or empty");
    }

    /// <inheritdoc/>
    public void IsNotNullOrEmpty(string? message = null)
    {
        Expected = null;
        RecordResult(!string.IsNullOrEmpty(Actual), message, "not be null or empty");
    }

    /// <summary>Asserts that the actual string starts with the expected value.</summary>
    public void StartsWith(string expected, string? message = null, bool? ignoreCase = null)
    {
        ArgumentNullException.ThrowIfNull(expected);
        Expected = expected;
        var comparison = GetComparison(ignoreCase);
        RecordResult(Actual?.StartsWith(expected, comparison) == true, message, $"start with '{expected}'");
    }

    /// <summary>Asserts that the actual string ends with the expected value.</summary>
    public void EndsWith(string expected, string? message = null, bool? ignoreCase = null)
    {
        ArgumentNullException.ThrowIfNull(expected);
        Expected = expected;
        var comparison = GetComparison(ignoreCase);
        RecordResult(Actual?.EndsWith(expected, comparison) == true, message, $"end with '{expected}'");
    }

    /// <summary>Asserts that the actual string does not contain the expected value.</summary>
    public void DoesNotContain(string expected, string? message = null, bool? ignoreCase = null)
    {
        ArgumentNullException.ThrowIfNull(expected);
        Expected = expected;
        var comparison = GetComparison(ignoreCase);
        RecordResult(Actual?.Contains(expected, comparison) != true, message, $"not contain '{expected}'");
    }

    /// <summary>Asserts that the actual string matches the regular expression.</summary>
    public void Matches(string pattern, string? message = null, RegexOptions options = RegexOptions.None)
    {
        ArgumentNullException.ThrowIfNull(pattern);
        Expected = pattern;
        if (GetIgnoreCase(null))
        {
            options |= RegexOptions.IgnoreCase;
        }

        var matches = Actual is not null && Regex.IsMatch(Actual, pattern, options, TimeSpan.FromSeconds(1));
        RecordResult(matches, message, $"match regular expression '{pattern}'");
    }

    /// <summary>Asserts that the actual string is null, empty, or consists only of whitespace.</summary>
    public void IsNullOrWhiteSpace(string? message = null) => RecordResult(string.IsNullOrWhiteSpace(Actual), message, "be null, empty, or whitespace");

    /// <summary>Asserts that the actual string contains a non-whitespace character.</summary>
    public void IsNotNullOrWhiteSpace(string? message = null) => RecordResult(!string.IsNullOrWhiteSpace(Actual), message, "contain a non-whitespace character");

    private bool GetIgnoreCase(bool? ignoreCase) => ignoreCase ?? _assertionOptions?.IgnoreCase ?? Logging.AssertionOptions.IgnoreCase;

    private StringComparison GetComparison(bool? ignoreCase) => GetIgnoreCase(ignoreCase)
        ? StringComparison.OrdinalIgnoreCase
        : StringComparison.Ordinal;

    private void RecordResult(bool passed, string? message, string expectation)
    {
        var description = new StringBuilder()
            .AppendLine(CultureInfo.InvariantCulture, $"Assertion: String should {expectation}")
            .AppendLine(CultureInfo.InvariantCulture, $"Expected: {Expected ?? "<null>"}")
            .AppendLine(CultureInfo.InvariantCulture, $"Actual: {Actual ?? "<null>"}")
            .ToString();

        if (passed)
        {
            Logging.Pass(message, $"Actual string satisfies the assertion for '{message}'", true, description, _assertionOptions);
        } else
        {
            Logging.Fail(message, new ErrorMessage($"Expected string to {expectation}, but actual value was '{Actual ?? "<null>"}'"), true, failHard, description, _assertionOptions);
        }
    }
}
