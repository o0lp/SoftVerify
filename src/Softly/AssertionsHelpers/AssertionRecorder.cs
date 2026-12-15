namespace Softly.AssertionsHelpers;

/// <summary>Shared pass/fail recording for assertion classes.</summary>
internal static class AssertionRecorder
{
    internal static void Record(BaseLog logging, bool failHard, AssertionOptions? options, bool passed, string? message, string failureReason, string assertion, string expected, string actual)
    {
        var details = new StringBuilder()
            .AppendLine(CultureInfo.InvariantCulture, $"Assertion: {assertion}")
            .AppendLine(CultureInfo.InvariantCulture, $"Expected: {expected}")
            .AppendLine(CultureInfo.InvariantCulture, $"Actual: {actual}")
            .ToString();

        if (passed)
        {
            logging.Pass(message, failureReason, true, details, options);
        } else
        {
            logging.Fail(message, new ErrorMessage(failureReason), true, failHard, details, options);
        }
    }

    internal static string Format(object? value) => value switch
    {
        null => "<null>",
        string text => SoftlyJson.Serialize(text, NullValueHandling.Include, Formatting.None),
        Enum enumValue => enumValue.ToString(),
        Uri uri => uri.OriginalString,
        IFormattable formattable when value.GetType().IsPrimitive || value is decimal or DateTime or DateTimeOffset or Guid or TimeSpan
            => formattable.ToString(null, CultureInfo.InvariantCulture),
        _ => $"<{value.GetType().Name}>"
    };
}
