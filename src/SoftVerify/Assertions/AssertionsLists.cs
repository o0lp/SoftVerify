using Microsoft.VisualStudio.TestTools.UnitTesting;
using Newtonsoft.Json;

namespace SoftVerify.Assertions;

/// <summary>
/// Class for handling assertion logic between two lists of strings.
/// </summary>
public class AssertionsLists(List<string> actual, BaseLog logging) : IAssertionsLists
{
    /// <summary>
    /// Gets the logging mechanism used to record assertion results and errors.
    /// </summary>
    public BaseLog Logging { get; } = logging;

    /// <summary>
    /// Gets the actual list of strings for assertion comparison.
    /// </summary>
    public List<string> Actual { get; } = actual;

    /// <summary>
    /// Gets or sets the expected list of strings for assertion comparison.
    /// </summary>
    public List<string> Expected { get; set; }

    /// <summary>
    /// Verifies that the actual value matches one of the expected values in the provided list.
    /// </summary>
    /// <param name="expected">A list of expected values to compare against.</param>
    /// <param name="message">A message describing the assertion failure, if any.</param>
    /// <param name="sortLists">Flag to determine whether to sort the lists before comparison.</param>
    public void Equals(List<string> expected, string message, bool sortLists = false)
    {
        Expected = expected;
        AreEqual(message, sortLists);
    }

    /// <summary>
    /// Compares two lists to verify they are equal.
    /// Can optionally sort the lists before comparison.
    /// Logs assertion details and handles assertion, argument, and general exceptions.
    /// </summary>
    /// <param name="message">Message to describe the assertion.</param>
    /// <param name="sortLists">Flag to determine whether to sort the lists before comparison.</param>
    private void AreEqual(string message, bool sortLists = false)
    {
        // Trim whitespace from all items in both lists.
        var actual = TrimAllStringListItems(Actual);
        var count = Logging.LogEntries.Count(x => x.IsAssertion) + 1;
        var expected = TrimAllStringListItems(Expected);
        var listFromActualErrors = ""; // Stores errors from the actual list.
        var listFromExpectedErrors = ""; // Stores errors from the expected list.

        // Sort the lists if the flag is set.
        if (sortLists)
        {
            actual = [.. actual.OrderBy(x => x)];
            expected = [.. expected.OrderBy(x => x)];
        }

        try
        {
            // Log the comparison details.
            var description = new StringBuilder()
                .AppendLine()
                .AppendLine($"{count}. ASSERTION: Checking Lists are equal for '{message}'")
                .AppendLine($"Expected: {expected.GetJsonFromObject(formatting: Formatting.None)}")
                .AppendLine($"Actual: {actual.GetJsonFromObject(formatting: Formatting.None)}");
            // Get items that are in one list but not the other.
            var firstNotSecond = actual.Except(expected).ToList();
            var secondNotFirst = expected.Except(actual).ToList();

            listFromActualErrors = string.Join(", ", [.. firstNotSecond]);
            listFromExpectedErrors = string.Join(", ", [.. secondNotFirst]);
            Logging.Write(description.ToString());
            // Assert that both lists are equal
            Assert.AreSequenceEqual(expected, actual, $"Expected and Actual values are not equal for '{message}'");
            Logging.Pass(message, $"Lists are equal for '{message}'", true);
        } catch (AssertFailedException)
        {
            // Handle assertion failure and log the failure details.
            Logging.Write("Expected: ");
            expected.ForEach(x => Logging.Write(x));
            Logging.Write("Actual: ");
            actual.ForEach(x => Logging.Write(x));

            var errorMessage = new ErrorMessage(
                $"String values are not equal.\r\nActual Values:\r\nList From Application: {listFromActualErrors} \r\nList From Test Verification: {listFromExpectedErrors}");
            Logging.Fail(message, errorMessage, true);
        } catch (ArgumentException)
        {
            // Handle empty list scenario and log the error details.
            var errorMessage = new ErrorMessage("One of the lists is empty");
            Logging.Fail(message, errorMessage, true);
        } catch (Exception e)
        {
            // Log any other exception details.
            Logging.Info($"Verify.Strings.AreEqual: {e.Message}");
        }
    }

    /// <summary>
    /// Trims all items in a list of strings, removing leading and trailing whitespace.
    /// </summary>
    /// <param name="list">List of strings to be trimmed.</param>
    /// <returns>A new list with trimmed strings.</returns>
    private static List<string> TrimAllStringListItems(
        List<string> list) => [.. list.Select(item => item.IsNullOrEmpty() ? string.Empty : item.Trim())];

    /// <summary>
    /// Verifies if there are no differences between two lists.
    /// </summary>
    /// <param name="actualNotExpected">Items in the actual list but not in the expected list.</param>
    /// <param name="expectedNotActual">Items in the expected list but not in the actual list.</param>
    /// <returns>True if both lists have no differences; otherwise false.</returns>
    private static bool IsNotAny(
        List<string> actualNotExpected,
        List<string> expectedNotActual) => actualNotExpected.IsEmpty() && expectedNotActual.IsEmpty();
}