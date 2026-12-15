namespace Softly.AssertionsHelpers.Interfaces;

/// <summary>
/// Defines an interface for assertion objects used for comparing expected and actual values.
/// </summary>
public interface IAssertionsObjects
{
    /// <summary>
    /// Verifies that the actual and expected objects are structurally equal after removing the named members (at any depth, case-insensitive),
    /// for example generated ids or timestamps.
    /// </summary>
    /// <param name="expected">The expected object.</param>
    /// <param name="message">A descriptive assertion message.</param>
    /// <param name="ignoreMembers">Member names to exclude from the comparison.</param>
    /// <param name="nullValueHandling">Whether null members are compared.</param>
    /// <param name="formatting">The JSON layout used in the log.</param>
    void IsEquivalentTo(object? expected, string? message = null, IEnumerable<string>? ignoreMembers = null, NullValueHandling nullValueHandling = NullValueHandling.Ignore, Formatting formatting = Formatting.Indented);
    /// <summary>
    /// Gets the logging instance used for assertion reporting.
    /// </summary>
    BaseLog Logging { get; }

    /// <summary>
    /// Gets the expected value in the assertion.
    /// </summary>
    object? Expected { get; }

    /// <summary>
    /// Gets the actual value being compared in the assertion.
    /// </summary>
    object? Actual { get; }

    /// <summary>
    /// Asserts that the expected and actual objects are equal.
    /// Performs a comparison between the provided expected object and the actual value.
    /// Logs the result of the assertion, including any differences found.
    /// </summary>
    /// <param name="expected">The expected object to compare against the actual value.</param>
    /// <param name="message">A descriptive message for the assertion.</param>
    /// <param name="nullValueHandling">Specifies how null values are handled during JSON comparison.</param>
    /// <param name="formatting">Specifies the formatting style for JSON output.</param>
    void Equals(object? expected, string? message = null, NullValueHandling nullValueHandling = NullValueHandling.Ignore, Formatting formatting = Formatting.Indented);

    /// <summary>
    /// Asserts that the provided object is null.
    /// Logs the result of the assertion, indicating whether the object is null as expected.
    /// </summary>
    /// <param name="message">A descriptive message for the assertion.</param>
    void IsNull(string? message = null);

    /// <summary>Asserts that the actual value is not null.</summary>
    void IsNotNull(string? message = null);

    /// <summary>Asserts that the actual value is assignable to the requested type.</summary>
    void IsInstanceOf<T>(string? message = null);

    /// <summary>Asserts that the actual value is not assignable to the requested type.</summary>
    void IsNotInstanceOf<T>(string? message = null);

    /// <summary>Asserts that the actual and expected values are the same object reference.</summary>
    void AreSame(object? expected, string? message = null);

    /// <summary>Asserts that the actual and expected values are not the same object reference.</summary>
    void AreNotSame(object? expected, string? message = null);
}
