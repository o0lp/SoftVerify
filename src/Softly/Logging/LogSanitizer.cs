namespace Softly.Logging;

internal static class LogSanitizer
{
    private const string SensitiveNames = "password|passwd|pwd|pw|client_secret|secret|token|access_token|refresh_token|api_key|apikey";
    private const RegexOptions Flags = RegexOptions.IgnoreCase | RegexOptions.CultureInvariant;
    private static readonly TimeSpan Timeout = TimeSpan.FromSeconds(5);

    private static readonly Regex QueryParameters = new($"(?<=[?&;]|^)((?:{SensitiveNames})=)[^&\\s\"';]*", Flags, Timeout);
    private static readonly Regex JsonProperties = new($"(\"(?:{SensitiveNames})\"\\s*:\\s*)\"(?:[^\"\\\\]|\\\\.)*\"", Flags, Timeout);

    public const string Mask = "***";

    public static string? Apply(string? text, AssertionOptions options)
    {
        if (string.IsNullOrEmpty(text))
        {
            return text;
        }

        if (options.RedactSensitiveValues)
        {
            try
            {
                text = QueryParameters.Replace(text, $"$1{Mask}");
                text = JsonProperties.Replace(text, $"$1\"{Mask}\"");
            } catch (RegexMatchTimeoutException)
            {
                // Never leak unredacted values, and never let logging crash the assertion.
                text = Mask;
            }
        }

        if (options.Redact is not null)
        {
            text = options.Redact(text);
        }

        if (options.MaxDetailLength is { } max && text.Length > max)
        {
            text = $"{text[..max]}... [truncated {text.Length - max} characters]";
        }

        return text;
    }
}
