namespace SoftVerify.AssertionsHelpers.Interfaces;

/// <summary>
/// Interface for performing assertions on collections of lists to verify equality.
/// </summary>
public interface IAssertionsCollections
{
    /// <summary>
    /// Gets the expected collection of lists, which serves as the benchmark for validation.
    /// </summary>
    List<List<string>> Expected { get; }

    /// <summary>
    /// Gets the actual collection of lists that needs to be compared against the expected values.
    /// </summary>
    List<List<string>> Actual { get; }

    /// <summary>
    /// Gets the logging mechanism used to record assertion results.
    /// </summary>
    BaseLog Logging { get; }

    /// <summary>
    /// Verifies if the actual value matches the expected two-dimensional list and provides a message if they do not.
    /// </summary>
    /// <param name="expected">The expected 2D list of strings to compare against.</param>
    /// <param name="message">The message to display if the values do not match.</param>
    public void Equals(List<List<string>> expected, string message);
}