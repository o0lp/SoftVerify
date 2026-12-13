namespace SoftVerify.Assertions.Interfaces;

/// <summary>
/// Interface for performing integer-based assertions to verify equality or inequality.
/// </summary>
public interface IAssertionsIntegers
{
    /// <summary>
    /// Gets the expected integer value, which serves as the benchmark for validation.
    /// </summary>
    int Expected { get; }

    /// <summary>
    /// Gets the actual integer value that needs to be compared against the expected value.
    /// </summary>
    int Actual { get; }

    /// <summary>
    /// Gets the logging mechanism used to record assertion results.
    /// </summary>
    BaseLog Logging { get; }

    /// <summary>
    /// Checks if the actual value matches the expected value and provides a message if it does not.
    /// </summary>
    /// <param name="expected">The expected value to compare against.</param>
    /// <param name="message">The message to display if the values do not match.</param>
    public void Equals(int expected, string message);

    /// <summary>
    /// Checks if the actual value does not match the expected value and provides a message if it does.
    /// </summary>
    /// <param name="expected">The expected value to compare against.</param>
    /// <param name="message">The message to display if the values do not match.</param>
    public void DoesNotEqual(int expected, string message);
}