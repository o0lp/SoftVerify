using SoftVerify.Extensions;

namespace SoftVerify.Assertions;

/// <summary>
/// Provides assertion methods for comparing collections of string lists and logs assertion results.
/// </summary>
public class AssertionsCollections(List<List<string>> actual, BaseLog logging) : IAssertionsCollections
{
    /// <summary>
    /// Gets the logging mechanism used to record assertion results and errors.
    /// </summary>
    public BaseLog Logging { get; } = logging;

    /// <summary>
    /// Gets or sets the expected collection of string lists for assertion comparison.
    /// </summary>
    public List<List<string>> Expected { get; set; }

    /// <summary>
    /// Gets the actual collection of string lists for assertion comparison.
    /// </summary>
    public List<List<string>> Actual { get; } = actual;

    /// <summary>
    /// Verifies if the actual value matches the expected two-dimensional list and provides a message if they do not.
    /// </summary>
    /// <param name="expected">The expected 2D list of strings to compare against.</param>
    /// <param name="message">The message to display if the values do not match.</param>
    public void Equals(List<List<string>> expected, string message)
    {
        Expected = expected;
        AreEqual(message);
    }

    /// <summary>
    /// Checks if the actual collection is equal to the expected collection.
    /// Logs assertion details and handles assertion, argument, and general exceptions.
    /// </summary>
    /// <param name="message">A descriptive message for the assertion.</param>
    /// <exception cref="ArgumentException"></exception>
    private void AreEqual(string message)
    {
        try
        {
            // Count the number of previous assertions for logging context.
            var count = Logging.LogEntries.Count(x => x.IsAssertion) + 1;
            var description = new StringBuilder()
                .AppendLine()
                .AppendLine($"{count}. ASSERTION: Checking Collections Are Equal for '{message}'")
                .AppendLine($"Expected: {Expected.GetJsonFromObject(formatting: Formatting.None)}")
                .AppendLine($"Actual: {Actual.GetJsonFromObject(formatting: Formatting.None)}")
                .ToString();

            // Log the description of the assertion process.
            Logging.Write(description);

            // Throw an exception if one of the collections is empty or has fewer items.
            if (Actual.Count == 0 || Expected.Count == 0)
            {
                throw new ArgumentException("One of the collections is empty or has fewer items than the other!");
            }

            // Iterate through each cell in both collections to compare individual values.
            foreach (var (item, i) in Actual.WithIndex())
            {
                foreach (var (_, j) in item.WithIndex())
                {
                    var actual = Actual[i][j].IsNullOrEmpty() ? "<Cell is empty>" : Actual[i][j];
                    var expected = Expected[i][j].IsNullOrEmpty() ? "<Cell is empty>" : Expected[i][j];

                    // Assert that the actual cell value matches the expected cell value.
                    Assert.AreEqual(expected, actual, $"Expected and Actual values are not equal at cell [{i}][{j}]");
                }
            }

            // Log successful assertion.
            Logging.Pass(message, $"Collections are equal for '{message}'", true);
        } catch (AssertFailedException)
        {
            // Handle assertion failure due to mismatched values and log the failure.
            var failMessage = new StringBuilder()
                .AppendLine("Actual and Expected are not equal")
                .AppendLine($"Expected: {Expected.GetJsonFromObject(formatting: Formatting.None)}")
                .AppendLine($"Actual: {Actual.GetJsonFromObject(formatting: Formatting.None)}");
            var errorMessage = new ErrorMessage(failMessage.ToString());

            Logging.Fail(message, errorMessage, true);
        } catch (ArgumentException)
        {
            // Handle exception when collections are empty or have fewer items and log the details.
            var failMessage = new StringBuilder()
                .AppendLine("One of the collections has less items or is empty")
                .AppendLine($"Expected: {Expected.GetJsonFromObject(formatting: Formatting.None)}")
                .AppendLine($"Actual: {Actual.GetJsonFromObject(formatting: Formatting.None)}");
            var errorMessage = new ErrorMessage(failMessage.ToString());

            Logging.Fail(message, errorMessage, true);
        } catch (Exception e)
        {
            // Handle unexpected exceptions and log the error details.
            var errorMessage = new ErrorMessage(e);
            Logging.Error(message, errorMessage, true);
        }
    }
}