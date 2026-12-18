namespace Softly.Logging;

internal static class LogSanitizer
{
    private const string SensitiveNames = "password|passwd|pwd|pw|client_secret|secret|token|access_token|refresh_token|api_key|apikey";
    private const RegexOptions Flags = RegexOptions.IgnoreCase | RegexOptions.CultureInvariant;
    private static readonly TimeSpan Timeout = TimeSpan.FromSeconds(5);

    private static readonly Regex QueryParameters = new($"(?<=[?&;]|^)((?:{SensitiveNames})=)[^&\\s\"';]*", Flags, Timeout);
    private static readonly Regex JsonProperties = new($"(\"(?:{SensitiveNames})\"\\s*:\\s*)\"(?:[^\"\\\\]|\\\\.)*\"", Flags, Timeout);

    public const string Mask = "***";

    public static string? Apply(string? text, AssertionOptions options, Action<string>? warning = null)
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
            try
            {
                text = options.Redact(text!);
                if (text is null)
                {
                    warning?.Invoke("Custom log redaction returned null; affected text was masked.");
                    text = Mask;
                }
            } catch (Exception exception)
            {
                warning?.Invoke($"Custom log redaction failed ({exception.GetType().Name}); affected text was masked.");
                text = Mask;
            }
        }

        if (options.MaxDetailLength is { } max && text!.Length > max)
        {
            text = $"{text.Substring(0, max)}... [truncated {text.Length - max} characters]";
        }

        return text;
    }
}
