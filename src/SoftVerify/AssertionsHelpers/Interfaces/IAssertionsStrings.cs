namespace SoftVerify.AssertionsHelpers.Interfaces;

/// <summary>
/// Interface for performing assertions on string values to verify expected outcomes.
/// </summary>
public interface IAssertionsStrings
{
    /// <summary>
    /// Gets the expected string value, which serves as the benchmark for validation.
    /// </summary>
    string? Expected { get; }

    /// <summary>
    /// Gets the actual string value that needs to be compared against the expected value.
    /// </summary>
    string? Actual { get; }

    /// <summary>
    /// Gets the logging mechanism used to record assertion results.
    /// </summary>
    BaseLog Logging { get; }

    /// <summary>
    /// Verifies that the actual text matches the expected text.
    /// </summary>
    /// <param name="expected">The expected text to compare against.</param>
    /// <param name="message">A message describing the assertion failure, if any.</param>
    /// <param name="ignoreCase">Determines whether the comparison should ignore case sensitivity.</param>
    void Equals(string? expected, string message, bool ignoreCase = false);

    /// <summary>
    /// Verifies that the actual text does not match the expected text.
    /// </summary>
    /// <param name="expected">The expected text to compare against.</param>
    /// <param name="message">A message describing the assertion failure, if any.</param>
    /// <param name="ignoreCase">Determines whether the comparison should ignore case sensitivity.</param>
    void DoesNotEqual(string? expected, string message, bool ignoreCase = false);

    /// <summary>
    /// Verifies that the actual text contains the expected text.
    /// </summary>
    /// <param name="expected">The expected text to compare against.</param>
    /// <param name="message">A message describing the assertion failure, if any.</param>
    /// <param name="ignoreCase">Determines whether the comparison should ignore case sensitivity.</param>
    void Contains(string expected, string message, bool ignoreCase = false);

    /// <summary>
    /// Checks whether the specified string is null or empty.
    /// </summary>
    /// <param name="message">A descriptive message for the assertion.</param>
    void IsNullOrEmpty(string message);

    /// <summary>
    /// Checks whether the specified string is not null or empty.
    /// </summary>
    /// <param name="message">The string to check.</param>
    void IsNotNullOrEmpty(string message);

    /// <summary>Asserts that the actual text starts with the expected text.</summary>
    void StartsWith(string expected, string message, bool ignoreCase = false);

    /// <summary>Asserts that the actual text ends with the expected text.</summary>
    void EndsWith(string expected, string message, bool ignoreCase = false);

    /// <summary>Asserts that the actual text does not contain the expected text.</summary>
    void DoesNotContain(string expected, string message, bool ignoreCase = false);

    /// <summary>Asserts that the actual text matches the regular expression pattern.</summary>
    void Matches(string pattern, string message, RegexOptions options = RegexOptions.None);

    /// <summary>Asserts that the actual text is null, empty, or whitespace.</summary>
    void IsNullOrWhiteSpace(string message);

    /// <summary>Asserts that the actual text contains a non-whitespace character.</summary>
    void IsNotNullOrWhiteSpace(string message);
}