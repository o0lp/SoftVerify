namespace Softly.AssertionsHelpers;

/// <summary>Provides equality assertions for any value type, such as booleans, enums, numbers and structs.</summary>
internal sealed class AssertionsEquality<T>(T actual, BaseLog logging, AssertionOptions? assertionOptions)
{
    public void Equals(T expected, string? message)
    {
        var expectedText = Format(expected);
        var actualText = Format(actual);
        Record(AreEqual(actual, expected), message, "Equals",
            $"Expected '{expectedText}', actual '{actualText}'.", expectedText, actualText);
    }

    public void DoesNotEqual(T expected, string? message)
    {
        var expectedText = Format(expected);
        var actualText = Format(actual);
        Record(!AreEqual(actual, expected), message, "DoesNotEqual",
            $"Expected value to differ from '{expectedText}', actual '{actualText}'.", $"not {expectedText}", actualText);
    }

    // Floating-point types keep IEEE semantics (NaN != NaN) to match the numeric assertions.
    private static bool AreEqual(T left, T right) => left switch
    {
        double l when right is double r => l == r,
        float l when right is float r => l == r,
#if NET5_0_OR_GREATER
        Half l when right is Half r => l == r,
#endif
        _ => EqualityComparer<T>.Default.Equals(left, right)
    };

    private static string Format(T? value)
    {
        try
        {
            return value switch
            {
                null => "<null>",
                string text => text,
                BigInteger number => number.ToString(CultureInfo.InvariantCulture),
                Enum or IConvertible or Guid or TimeSpan or DateTimeOffset => Convert.ToString(value, CultureInfo.InvariantCulture) ?? string.Empty,
                _ => FormatComplex(value)
            };
        } catch (Exception)
        {
            return "<unavailable>";
        }
    }

    private static string FormatComplex(T? value)
    {
        try
        {
            var json = SoftlyJson.Serialize(value, NullValueHandling.Include, Formatting.None);
            if (json.Length > 2)
            {
                return json;
            }
        } catch (Exception)
        {
        }

        return value?.ToString() ?? string.Empty;
    }

    private void Record(bool passed, string? message, string assertion, string failureReason, string expected, string actualText)
    {
        var details = new StringBuilder()
            .AppendLine(CultureInfo.InvariantCulture, $"Assertion: {assertion}")
            .AppendLine(CultureInfo.InvariantCulture, $"Expected: {expected}")
            .AppendLine(CultureInfo.InvariantCulture, $"Actual: {actualText}")
            .ToString();

        if (passed)
        {
            logging.Pass(message, failureReason, true, details, assertionOptions);
        } else
        {
            logging.Fail(message, new ErrorMessage(failureReason), true, false, details, assertionOptions);
        }
    }
}
