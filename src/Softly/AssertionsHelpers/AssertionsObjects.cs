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
    public void Equals(object? expected, string? message = null, NullValueHandling nullValueHandling = NullValueHandling.Ignore, Formatting formatting = Formatting.Indented) =>
        CompareStructure(expected, message, nullValueHandling, formatting, null, "Structural equality");

    /// <inheritdoc/>
    public void IsEquivalentTo(object? expected, string? message = null, IEnumerable<string>? ignoreMembers = null, NullValueHandling nullValueHandling = NullValueHandling.Ignore, Formatting formatting = Formatting.Indented) =>
        CompareStructure(expected, message, nullValueHandling, formatting, ignoreMembers is null ? null : new HashSet<string>(ignoreMembers, StringComparer.OrdinalIgnoreCase), "Structural equivalence");

    private void CompareStructure(object? expected, string? message, NullValueHandling nullValueHandling, Formatting formatting, HashSet<string>? ignored, string assertion)
    {
        Expected = expected;
        bool matches;
        string details;
        try
        {
            var expectedToken = JsonNode.Parse(SoftlyJson.Serialize(expected, nullValueHandling, formatting, enumNames: false));
            var actualToken = JsonNode.Parse(SoftlyJson.Serialize(Actual, nullValueHandling, formatting, enumNames: false));
            var expectedDisplay = JsonNode.Parse(SoftlyJson.Serialize(expected, nullValueHandling, formatting));
            var actualDisplay = JsonNode.Parse(SoftlyJson.Serialize(Actual, nullValueHandling, formatting));
            if (ignored is { Count: > 0 })
            {
                expectedToken = RemoveMembers(expectedToken, ignored);
                actualToken = RemoveMembers(actualToken, ignored);
                expectedDisplay = RemoveMembers(expectedDisplay, ignored);
                actualDisplay = RemoveMembers(actualDisplay, ignored);
            }

            var jsonOptions = SoftlyJson.CreateOptions(nullValueHandling, formatting);
            var expectedJson = expectedDisplay?.ToJsonString(jsonOptions) ?? "null";
            var actualJson = actualDisplay?.ToJsonString(jsonOptions) ?? "null";
            matches = JsonNode.DeepEquals(expectedToken, actualToken);
            var description = new StringBuilder()
                .AppendLine(CultureInfo.InvariantCulture, $"Assertion: {assertion}")
                .AppendLine(ignored is { Count: > 0 } ? $"Ignored members: {string.Join(", ", ignored.OrderBy(name => name, StringComparer.OrdinalIgnoreCase))}" : "Ignored members: none")
                .AppendLine("Expected:")
                .AppendLine(expectedJson)
                .AppendLine("Actual:")
                .AppendLine(actualJson);

            if (!matches)
            {
                var differences = new List<string>();
                AddDifferences(expectedToken, actualToken, expectedDisplay, actualDisplay, "$", differences);
                description.AppendLine("Differences:");
                foreach (var difference in differences)
                {
                    description.AppendLine(difference);
                }
            }

            details = description.ToString();
        } catch (Exception exception)
        {
            var reason = $"Structural comparison could not be completed ({exception.GetType().Name}).";
            var failureDetails = new StringBuilder()
                .AppendLine(CultureInfo.InvariantCulture, $"Assertion: {assertion}")
                .AppendLine("Comparison error:")
                .Append(exception.GetType().Name)
                .ToString();
            Logging.Fail(message, new ErrorMessage(reason), true, failHard, failureDetails, _assertionOptions);
            return;
        }

        if (matches)
        {
            Logging.Pass(message, $"Objects are equal for '{message}'", true, details, _assertionOptions);
        } else
        {
            Logging.Fail(message, new ErrorMessage("Objects are not structurally equal."), true, failHard, details, _assertionOptions);
        }
    }

    /// <inheritdoc/>
    public void IsNull(string? message = null)
    {
        var description = new StringBuilder()
            .AppendLine("Assertion: IsNull")
            .AppendLine("Expected: <null>")
            .AppendLine(CultureInfo.InvariantCulture, $"Actual: {Actual ?? "<null>"}")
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
    public void IsNotNull(string? message = null) => RecordTypeResult(Actual is not null, message, "IsNotNull", "non-null value", Actual?.ToString() ?? "<null>", "Expected a non-null value.");

    /// <inheritdoc/>
    public void IsInstanceOf<T>(string? message = null) => RecordTypeResult(Actual is T, message, "IsInstanceOf",
        typeof(T).Name, Actual?.GetType().Name ?? "null", $"Expected a value assignable to '{typeof(T).Name}', but was '{Actual?.GetType().Name ?? "null"}'.");

    /// <inheritdoc/>
    public void IsNotInstanceOf<T>(string? message = null) => RecordTypeResult(Actual is not T, message, "IsNotInstanceOf",
        $"not {typeof(T).Name}", Actual?.GetType().Name ?? "null", $"Expected a value not assignable to '{typeof(T).Name}'.");

    /// <inheritdoc/>
    public void AreSame(object? expected, string? message = null) => RecordTypeResult(ReferenceEquals(Actual, expected), message,
        "AreSame", "same object reference", ReferenceEquals(Actual, expected) ? "same object reference" : "different object reference",
        "Expected actual and expected values to reference the same object.");

    /// <inheritdoc/>
    public void AreNotSame(object? expected, string? message = null) => RecordTypeResult(!ReferenceEquals(Actual, expected), message,
        "AreNotSame", "different object references", ReferenceEquals(Actual, expected) ? "same object reference" : "different object references",
        "Expected actual and expected values to reference different objects.");

    private void RecordTypeResult(bool passed, string? message, string assertion, string expected, string actual, string failureReason)
    {
        var details = new StringBuilder()
            .AppendLine(CultureInfo.InvariantCulture, $"Assertion: {assertion}")
            .AppendLine(CultureInfo.InvariantCulture, $"Expected: {expected}")
            .AppendLine(CultureInfo.InvariantCulture, $"Actual: {actual}")
            .ToString();

        if (passed)
        {
            Logging.Pass(message, $"Object assertion passed for '{message}'.", true, details, _assertionOptions);
        } else
        {
            Logging.Fail(message, new ErrorMessage(failureReason), true, failHard, details, _assertionOptions);
        }
    }

    private static JsonNode? RemoveMembers(JsonNode? node, HashSet<string> ignored)
    {
        switch (node)
        {
            case JsonObject obj:
                foreach (var name in obj.Select(property => property.Key).Where(ignored.Contains).ToList())
                {
                    obj.Remove(name);
                }

                foreach (var property in obj.ToList())
                {
                    RemoveMembers(property.Value, ignored);
                }

                break;
            case JsonArray array:
                foreach (var item in array)
                {
                    RemoveMembers(item, ignored);
                }

                break;
        }

        return node;
    }

    private static void AddDifferences(JsonNode? expected, JsonNode? actual, JsonNode? expectedDisplay, JsonNode? actualDisplay, string path, ICollection<string> differences)
    {
        if (JsonNode.DeepEquals(expected, actual))
        {
            return;
        }

        if (expected is JsonObject expectedObject && actual is JsonObject actualObject)
        {
            var propertyNames = expectedObject.Select(property => property.Key)
                .Union(actualObject.Select(property => property.Key), StringComparer.Ordinal)
                .OrderBy(name => name, StringComparer.Ordinal);

            foreach (var propertyName in propertyNames)
            {
                var expectedValue = expectedObject[propertyName];
                var actualValue = actualObject[propertyName];
                AddDifferences(expectedValue, actualValue, (expectedDisplay as JsonObject)?[propertyName], (actualDisplay as JsonObject)?[propertyName], $"{path}.{propertyName}", differences);
            }

            return;
        }

        if (expected is JsonArray expectedArray && actual is JsonArray actualArray)
        {
            for (var index = 0; index < Math.Max(expectedArray.Count, actualArray.Count); index++)
            {
                var expectedValue = index < expectedArray.Count ? expectedArray[index] : null;
                var actualValue = index < actualArray.Count ? actualArray[index] : null;
                var expectedDisplayValue = expectedDisplay is JsonArray expectedDisplayArray && index < expectedDisplayArray.Count ? expectedDisplayArray[index] : null;
                var actualDisplayValue = actualDisplay is JsonArray actualDisplayArray && index < actualDisplayArray.Count ? actualDisplayArray[index] : null;
                AddDifferences(expectedValue, actualValue, expectedDisplayValue, actualDisplayValue, $"{path}[{index}]", differences);
            }

            return;
        }

        if (JsonNode.DeepEquals(expectedDisplay, actualDisplay))
        {
            expectedDisplay = expected;
            actualDisplay = actual;
        }

        differences.Add($"{path}: expected {FormatToken(expectedDisplay)}, actual {FormatToken(actualDisplay)}");
    }

    private static string FormatToken(JsonNode? token) => token?.ToJsonString() ?? "null";
}
