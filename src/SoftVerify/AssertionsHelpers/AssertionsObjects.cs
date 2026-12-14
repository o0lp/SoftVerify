using Newtonsoft.Json.Linq;
using Formatting = Newtonsoft.Json.Formatting;

namespace SoftVerify.AssertionsHelpers;

/// <summary>
/// Provides structural assertions for object values.
/// </summary>
public class AssertionsObjects(object? actual, BaseLog logging, bool failHard = false) : IAssertionsObjects
{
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
        var matches = JToken.DeepEquals(JToken.Parse(expectedJson), JToken.Parse(actualJson));
        var count = Logging.LogEntries.Count(entry => entry.IsAssertion) + 1;
        var description = new StringBuilder()
            .AppendLine()
            .AppendLine($"{count}. ASSERTION: Checking objects are structurally equal for '{message}'")
            .AppendLine($"Expected: {expectedJson}")
            .AppendLine($"Actual: {actualJson}");
        Logging.Write(description.ToString(), false);

        if (matches)
        {
            Logging.Pass(message, $"Objects are equal for '{message}'", true);
        } else
        {
            var failure = new StringBuilder()
                .AppendLine("Objects are not structurally equal.")
                .AppendLine("Expected:")
                .AppendLine(expectedJson)
                .AppendLine("Actual:")
                .AppendLine(actualJson);
            Logging.Fail(message, new ErrorMessage(failure.ToString()), true, failHard);
        }
    }

    /// <inheritdoc/>
    public void IsNull(string message)
    {
        var count = Logging.LogEntries.Count(entry => entry.IsAssertion) + 1;
        var description = new StringBuilder()
            .AppendLine()
            .AppendLine($"{count}. ASSERTION: Checking object is null for '{message}'")
            .AppendLine($"Actual: {Actual ?? "<null>"}");
        Logging.Write(description.ToString(), false);

        if (Actual is null)
        {
            Logging.Pass(message, $"Value is null for '{message}'", true);
        } else
        {
            Logging.Fail(message, new ErrorMessage($"Expected value to be null but was '{Actual}'"), true, failHard);
        }
    }

    /// <inheritdoc/>
    public void IsNotNull(string message) => RecordTypeResult(Actual is not null, message, "Expected a non-null value.");

    /// <inheritdoc/>
    public void IsInstanceOf<T>(string message) => RecordTypeResult(Actual is T, message,
        $"Expected a value assignable to '{typeof(T).Name}', but was '{Actual?.GetType().Name ?? "null"}'.");

    /// <inheritdoc/>
    public void IsNotInstanceOf<T>(string message) => RecordTypeResult(Actual is not T, message,
        $"Expected a value not assignable to '{typeof(T).Name}'.");

    /// <inheritdoc/>
    public void AreSame(object? expected, string message) => RecordTypeResult(ReferenceEquals(Actual, expected), message,
        "Expected actual and expected values to reference the same object.");

    /// <inheritdoc/>
    public void AreNotSame(object? expected, string message) => RecordTypeResult(!ReferenceEquals(Actual, expected), message,
        "Expected actual and expected values to reference different objects.");

    private void RecordTypeResult(bool passed, string message, string failureReason)
    {
        if (passed)
        {
            Logging.Pass(message, $"Object assertion passed for '{message}'.", true);
        } else
        {
            Logging.Fail(message, new ErrorMessage(failureReason), true, failHard);
        }
    }
}