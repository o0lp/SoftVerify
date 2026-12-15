namespace Softly.AssertionsHelpers.Interfaces;

/// <summary>
/// Interface for performing assertions on lists to verify equality.
/// </summary>
public interface IAssertionsLists : IAssertionsEnumerable<string>
{
    /// <summary>
    /// Gets the expected list of values.
    /// </summary>
    List<string> Expected { get; }

    /// <summary>
    /// Gets the actual list of values to be compared against the expected list.
    /// </summary>
    List<string> Actual { get; }

    /// <summary>
    /// Verifies that the actual value matches one of the expected values in the provided list.
    /// </summary>
    /// <param name="expected">A list of expected values to compare against.</param>
    /// <param name="message">A message describing the assertion failure, if any.</param>
    /// <param name="sortLists">Flag to determine whether to sort the lists before comparison.</param>
    void Equals(List<string> expected, string? message = null, bool sortLists = false);
}
