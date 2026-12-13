using Newtonsoft.Json;

namespace SoftVerify.Assertions.Interfaces;

/// <summary>
/// Defines an interface for assertion objects used for comparing expected and actual values.
/// </summary>
public interface IAssertionsObjects
{
    /// <summary>
    /// Gets the logging instance used for assertion reporting.
    /// </summary>
    BaseLog Logging { get; }

    /// <summary>
    /// Gets the expected value in the assertion.
    /// </summary>
    object Expected { get; }

    /// <summary>
    /// Gets the actual value being compared in the assertion.
    /// </summary>
    object Actual { get; }

    /// <summary>
    /// Asserts that the expected and actual objects are equal.
    /// Performs a comparison between the provided expected object and the actual value.
    /// Logs the result of the assertion, including any differences found.
    /// </summary>
    /// <param name="expected">The expected object to compare against the actual value.</param>
    /// <param name="message">A descriptive message for the assertion.</param>
    /// <param name="nullValueHandling">Specifies how null values are handled during JSON comparison. Default is <see cref="NullValueHandling.Ignore"/>.</param>
    /// <param name="formatting">Specifies the formatting style for JSON output. Default is <see cref="Formatting.Indented"/>.</param>
    void Equals(object expected, string message, NullValueHandling nullValueHandling = NullValueHandling.Ignore, Formatting formatting = Formatting.Indented);

    /// <summary>
    /// Asserts that the provided object is null.
    /// Logs the result of the assertion, indicating whether the object is null as expected.
    /// </summary>
    /// <param name="message">A descriptive message for the assertion.</param>
    /// <param name="nullValueHandling">Specifies how null values are handled during JSON comparison. Default is <see cref="NullValueHandling.Ignore"/>.</param>
    /// <param name="formatting">Specifies the formatting style for JSON output. Default is <see cref="Formatting.Indented"/>.</param>
    void IsNull(string message, NullValueHandling nullValueHandling = NullValueHandling.Ignore, Formatting formatting = Formatting.Indented);
}