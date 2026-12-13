using Newtonsoft.Json.Linq;
using Formatting = Newtonsoft.Json.Formatting;

namespace SoftVerify.Assertions;

/// <summary>
/// Class for handling assertions between dynamic objects
/// </summary>
/// <param name="actual"></param>
/// <param name="logging"></param>
public class AssertionsObjects(dynamic actual, BaseLog logging) : IAssertionsObjects
{
    /// <summary>
    /// Property to log assertion actions and results
    /// </summary>
    public BaseLog Logging { get; } = logging;

    /// <summary>
    /// Property representing the expected value for comparison
    /// </summary>
    public object? Expected { get; set; }

    /// <summary>
    /// Property representing the actual value for comparison
    /// </summary>
    public object Actual { get; } = actual;

    /// <summary>
    /// Method to set the expected value and perform equality assertion
    /// </summary>
    /// <param name="expected"></param>
    /// <param name="message"></param>
    /// <param name="nullValueHandling"></param>
    /// <param name="formatting"></param>
    public void Equals(object? expected, string message, NullValueHandling nullValueHandling = NullValueHandling.Ignore, Formatting formatting = Formatting.Indented)
    {
        Expected = expected; // Update the expected value
        AreEqual(message, nullValueHandling, formatting); // Perform equality check
    }

    /// <summary>
    /// Asserts that the actual value is null.
    /// Logs the assertion result, including the expected value (null), the actual value, and a descriptive message.
    /// If the assertion fails, logs the failure with error details.
    /// Handles and logs unexpected exceptions during the assertion process.
    /// </summary>
    /// <param name="message"></param>
    /// <param name="nullValueHandling"></param>
    /// <param name="formatting"></param>
    public void IsNull(string message, NullValueHandling nullValueHandling = NullValueHandling.Ignore, Formatting formatting = Formatting.Indented)
    {
        try
        {
            // Count the number of previous assertions for logging context
            var count = Logging.LogEntries.Count(x => x.IsAssertion) + 1;
            var description = new StringBuilder()
                .AppendLine()
                .AppendLine($"{count}. ASSERTION: Checking value is null for '{message}'")
                .AppendLine("Expected Value: null");

            Logging.Write(description.ToString());
            Assert.IsNull(Actual, $"Expected the value to be Null but was {Actual}");
            Logging.Pass(message, $"Value is Null for '{message}'", true);
        } catch (AssertFailedException)
        {
            // Log failure with error details if assertion fails
            Logging.Fail(message,
                new ErrorMessage(new StringBuilder().AppendLine($"Expected the value to be Null but was {Actual}")
                    .ToString()), true);
        } catch (Exception e)
        {
            // Log unexpected errors during assertion
            var errorMessage = new ErrorMessage(e);
            Logging.Error(message, errorMessage, true);
        }
    }

    /// <summary>
    /// Method to assert that the actual value is equal to the expected value
    /// </summary>
    /// <param name="message"></param>
    /// <param name="nullValueHandling"></param>
    /// <param name="formatting"></param>
    private void AreEqual(
        string message,
        NullValueHandling nullValueHandling = NullValueHandling.Ignore,
        Formatting formatting = Formatting.Indented)
    {
        var expected = Expected;
        var stringFromActual = Actual.GetJsonFromObject(formatting: formatting);
        var stringFromExpected = expected?.GetJsonFromObject(formatting: formatting) ?? "null";

        try
        {
            // Log assertion details
            var count = Logging.LogEntries.Count(x => x.IsAssertion) + 1;
            var description = new StringBuilder()
                .AppendLine()
                .AppendLine($"{count}. ASSERTION: Checking Objects are equal for '{message}'")
                .AppendLine($"Expected: {expected?.GetJsonFromObject(formatting: formatting) ?? "null"}")
                .AppendLine($"Actual: {Actual.GetJsonFromObject(formatting: formatting)}");

            Logging.Write(description.ToString());

            // Trim whitespace and compare actual and expected strings
            var expectedString = expected?.GetJsonFromObject(formatting: formatting) ?? "null";
            var actualString = Actual.GetJsonFromObject(formatting: formatting);

            expectedString = expectedString.Trim();
            actualString = actualString.Trim();

            if (string.Equals(expectedString, actualString, StringComparison.OrdinalIgnoreCase))
            {
                // Log success if objects are equal
                Logging.Pass(message, $"Objects are equal for '{message}'", true);
            } else
            {
                // Log differences if objects are not equal
                var expectedJToken = JToken.Parse(expectedString);
                var actualJToken = JToken.Parse(actualString);
                var actualDifferences = FindDiff(expectedJToken, actualJToken); // Find differences in the actual object
                var actualDifferencesJson = actualDifferences.ToString(formatting);
                var expectedDifferences = FindDiff(actualJToken, expectedJToken); // Find differences in the expected object
                var expectedDifferencesJson = expectedDifferences.ToString(formatting);
                var failMessage = new StringBuilder()
                    .AppendLine("Objects are NOT equal")
                    .AppendLine("Expected:")
                    .AppendLine($"{expectedString}")
                    .AppendLine()
                    .AppendLine("Actual:")
                    .AppendLine($"{actualString}")
                    .AppendLine()
                    .AppendLine("Expected Differences:")
                    .AppendLine($"{expectedDifferencesJson}")
                    .AppendLine()
                    .AppendLine("Actual Differences:")
                    .AppendLine($"{actualDifferencesJson}");
                var errorMessage = new ErrorMessage(failMessage.ToString());

                Logging.Fail(message, errorMessage, true);
            }
        } catch (AssertFailedException ex)
        {
            // Handle assertion failure exception
            Logging.Write(ex.Message);
            var failMessage = new StringBuilder()
                .AppendLine("Objects are NOT equal")
                .AppendLine($"Actual model: \r\n{stringFromActual}")
                .AppendLine($"Expected model: \r\n{stringFromExpected}");
            var errorMessage = new ErrorMessage(failMessage.ToString());

            Logging.Fail(message, errorMessage, true);
        } catch (ArgumentException ex)
        {
            // Handle argument exception
            Logging.Write(ex.Message);
            var error = new ErrorMessage("\r\nOne of the Objects is empty");
            Logging.Fail(message, error, true);
        } catch (Exception ex)
        {
            // Handle general exceptions
            Logging.Warning(ex.Message);
        }
    }

    // Method to find differences between two JTokens (JSON objects)
    private static JObject FindDiff(JToken? currentParam, JToken? modelParam)
    {
        var diff = new JObject();

        if (JToken.DeepEquals(currentParam, modelParam))
        {
            return diff; // Return empty object if no differences are found
        }

        if (currentParam is null)
        {
            diff["-"] = modelParam;
            return diff;
        }

        if (modelParam is null)
        {
            diff["+"] = currentParam;
            return diff;
        }

        // ReSharper disable once SwitchStatementHandlesSomeKnownEnumValuesWithDefault
        switch (currentParam.Type)
        {
            case JTokenType.Object:
                // Find differences in JSON objects
                if (currentParam is not JObject currentObj || modelParam is not JObject modelObj)
                {
                    diff["+"] = currentParam;
                    diff["-"] = modelParam;
                    break;
                }

                var addedKeys = currentObj.Properties().Select(c => c.Name).Except(modelObj.Properties().Select(c => c.Name)).ToList();
                var removedKeys = modelObj.Properties().Select(c => c.Name).Except(currentObj.Properties().Select(c => c.Name)).ToList();
                var unchangedKeys = currentObj.Properties().Where(c => JToken.DeepEquals(c.Value, modelParam[c.Name])).Select(c => c.Name);

                addedKeys.ForEach(k => diff[k] = new JObject { ["+"] = currentParam[k] });
                removedKeys.ForEach(k => diff[k] = new JObject { ["-"] = currentParam[k] });

                var potentiallyModifiedKeys = currentObj
                    .Properties()
                    .Select(c => c.Name)
                    .Except(addedKeys)
                    .Except(unchangedKeys);

                foreach (var k in potentiallyModifiedKeys)
                {
                    var foundDiff = FindDiff(currentObj[k], modelObj[k]);

                    if (!foundDiff.HasValues)
                    {
                        continue;
                    }

                    diff[k] = foundDiff;
                }

                break;
            case JTokenType.Array:
                {
                    // Find differences in JSON arrays
                if (currentParam is not JArray current || modelParam is not JArray model)
                {
                    diff["+"] = currentParam;
                    diff["-"] = modelParam;
                    break;
                }

                var plus = new JArray(current.Except(model, new JTokenEqualityComparer()));
                    var minus = new JArray(model.Except(current, new JTokenEqualityComparer()));

                    if (plus.HasValues)
                    {
                        diff["+"] = plus;
                    }

                    if (minus.HasValues)
                    {
                        diff["-"] = minus;
                    }
                }
                break;
            default:
                // Handle other data types
                diff["+"] = currentParam;
                diff["-"] = modelParam;
                break;
        }

        return diff; // Return the differences as a JSON object
    }
}