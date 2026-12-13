namespace SoftVerify.Assertions.Interfaces;

/// <summary>
/// Interface for performing assertions on string values to verify expected outcomes.
/// </summary>
public interface IAssertionsStrings
{
    /// <summary>
    /// Gets the expected string value, which serves as the benchmark for validation.
    /// </summary>
    string Expected { get; }

    /// <summary>
    /// Gets the actual string value that needs to be compared against the expected value.
    /// </summary>
    string Actual { get; }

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
    void Equals(string expected, string message, bool ignoreCase = false);

    /// <summary>
    /// Verifies that the actual text does not match the expected text.
    /// </summary>
    /// <param name="expected">The expected text to compare against.</param>
    /// <param name="message">A message describing the assertion failure, if any.</param>
    /// <param name="ignoreCase">Determines whether the comparison should ignore case sensitivity.</param>
    void DoesNotEqual(string expected, string message, bool ignoreCase = false);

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
    /// <param name="message">The string to check.</param>
    /// <param name="ignoreCase">Optional. If true, performs a case-insensitive check. Default is false.</param>
    void IsNullOrEmpty(string message, bool ignoreCase = false);

    /// <summary>
    /// Checks whether the specified string is not null or empty.
    /// </summary>
    /// <param name="message">The string to check.</param>
    /// <param name="ignoreCase">Optional. If true, performs a case-insensitive check. Default is false.</param>
    void IsNotNullOrEmpty(string message, bool ignoreCase = false);
}