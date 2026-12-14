using Newtonsoft.Json.Linq;
using Formatting = Newtonsoft.Json.Formatting;

namespace Softly.AssertionsHelpers;

/// <summary>
/// Provides structural assertions for object values.
/// </summary>
public class AssertionsObjects(object? actual, BaseLog logging, bool failHard = false, AssertionOptions? assertionOptions = null) : IAssertionsObjects
{
    private readonly AssertionOptions? _assertionOptions = assertionOptions;
    /// <summary>
    /// Gets the logging mechanism used to record assertion results.
    /// </summary>
    public BaseLog Logging { get; } = logging;

    /// <summary>
    /// Gets the expected value from the most recent equality assertion.
    /// </summary>
    public object? Expected { get; private set; }

    /// <summary>
    /// Gets the actual value to be validated.
    /// </summary>
    public object? Actual { get; } = actual;

    /// <inheritdoc/>
    public void Equals(object? expected, string message, NullValueHandling nullValueHandling = NullValueHandling.Ignore, Formatting formatting = Formatting.Indented)
    {
        Expected = expected;
        var settings = new JsonSerializerSettings { NullValueHandling = nullValueHandling };
        var expectedJson = JsonConvert.SerializeObject(expected, formatting, settings);
        var actualJson = JsonConvert.SerializeObject(Actual, formatting, settings);
        var expectedToken = JToken.Parse(expectedJson);
        var actualToken = JToken.Parse(actualJson);
        var matches = JToken.DeepEquals(expectedToken, actualToken);
        var description = new StringBuilder()
            .AppendLine("Assertion: Structural equality")
            .AppendLine("Expected:")
            .AppendLine(expectedJson)
            .AppendLine("Actual:")
            .AppendLine(actualJson);

        if (matches)
        {
            Logging.Pass(message, $"Objects are equal for '{message}'", true, description.ToString(), _assertionOptions);
        } else
        {
            var differences = new List<string>();
            AddDifferences(expectedToken, actualToken, "$", differences);
            description.AppendLine("Differences:");
            foreach (var difference in differences)
            {
                description.AppendLine(difference);
            }

            Logging.Fail(message, new ErrorMessage("Objects are not structurally equal."), true, failHard, description.ToString(), _assertionOptions);
        }
    }

    /// <inheritdoc/>
    public void IsNull(string message)
    {
        var description = new StringBuilder()
            .AppendLine("Assertion: IsNull")
            .AppendLine("Expected: <null>")
            .AppendLine($"Actual: {Actual ?? "<null>"}")
            .ToString();

        if (Actual is null)
        {
            Logging.Pass(message, $"Value is null for '{message}'", true, description, _assertionOptions);
        } else
        {
            Logging.Fail(message, new ErrorMessage($"Expected value to be null but was '{Actual}'"), true, failHard, description, _assertionOptions);
        }
    }

    /// <inheritdoc/>
    public void IsNotNull(string message) => RecordTypeResult(Actual is not null, message, "IsNotNull", "non-null value", Actual?.ToString() ?? "<null>", "Expected a non-null value.");

    /// <inheritdoc/>
    public void IsInstanceOf<T>(string message) => RecordTypeResult(Actual is T, message, "IsInstanceOf",
        typeof(T).Name, Actual?.GetType().Name ?? "null", $"Expected a value assignable to '{typeof(T).Name}', but was '{Actual?.GetType().Name ?? "null"}'.");

    /// <inheritdoc/>
    public void IsNotInstanceOf<T>(string message) => RecordTypeResult(Actual is not T, message, "IsNotInstanceOf",
        $"not {typeof(T).Name}", Actual?.GetType().Name ?? "null", $"Expected a value not assignable to '{typeof(T).Name}'.");

    /// <inheritdoc/>
    public void AreSame(object? expected, string message) => RecordTypeResult(ReferenceEquals(Actual, expected), message,
        "AreSame", "same object reference", ReferenceEquals(Actual, expected) ? "same object reference" : "different object reference",
        "Expected actual and expected values to reference the same object.");

    /// <inheritdoc/>
    public void AreNotSame(object? expected, string message) => RecordTypeResult(!ReferenceEquals(Actual, expected), message,
        "AreNotSame", "different object references", ReferenceEquals(Actual, expected) ? "same object reference" : "different object references",
        "Expected actual and expected values to reference different objects.");

    private void RecordTypeResult(bool passed, string message, string assertion, string expected, string actual, string failureReason)
    {
        var details = new StringBuilder()
            .AppendLine($"Assertion: {assertion}")
            .AppendLine($"Expected: {expected}")
            .AppendLine($"Actual: {actual}")
            .ToString();

        if (passed)
        {
            Logging.Pass(message, $"Object assertion passed for '{message}'.", true, details, _assertionOptions);
        } else
        {
            Logging.Fail(message, new ErrorMessage(failureReason), true, failHard, details, _assertionOptions);
        }
    }

    private static void AddDifferences(JToken? expected, JToken? actual, string path, ICollection<string> differences)
    {
        if (JToken.DeepEquals(expected, actual))
        {
            return;
        }

        if (expected is JObject expectedObject && actual is JObject actualObject)
        {
            var propertyNames = expectedObject.Properties().Select(property => property.Name)
                .Union(actualObject.Properties().Select(property => property.Name), StringComparer.Ordinal)
                .OrderBy(name => name, StringComparer.Ordinal);

            foreach (var propertyName in propertyNames)
            {
                var expectedValue = expectedObject[propertyName];
                var actualValue = actualObject[propertyName];
                AddDifferences(expectedValue, actualValue, $"{path}.{propertyName}", differences);
            }

            return;
        }

        if (expected is JArray expectedArray && actual is JArray actualArray)
        {
            for (var index = 0; index < Math.Max(expectedArray.Count, actualArray.Count); index++)
            {
                var expectedValue = index < expectedArray.Count ? expectedArray[index] : null;
                var actualValue = index < actualArray.Count ? actualArray[index] : null;
                AddDifferences(expectedValue, actualValue, $"{path}[{index}]", differences);
            }

            return;
        }

        differences.Add($"{path}: expected {FormatToken(expected)}, actual {FormatToken(actual)}");
    }

    private static string FormatToken(JToken? token) => token?.ToString(Formatting.None) ?? "<missing>";
}