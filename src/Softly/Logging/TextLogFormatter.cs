namespace Softly.Logging;

/// <summary>
/// Formats a <see cref="BaseLog"/> as a human-readable text report with a result header, every entry in order
/// (with timestamps, assertion numbers and expected/actual details), and a closing summary.
/// </summary>
public sealed class TextLogFormatter : ILogFormatter
{
    private const string Separator = "================================================================";

    /// <inheritdoc />
    public string FileExtension => ".txt";

    /// <inheritdoc />
    public string Format(BaseLog log, string? testName = null)
    {
        ArgumentNullException.ThrowIfNull(log);

        var entries = log.LogEntries;
        var passed = entries.Count(entry => entry.IsAssertion && entry.LogLevel == LogLevel.Pass);
        var failed = entries.Count(entry => entry.IsAssertion && entry.LogLevel == LogLevel.Fail);
        var failures = entries.Count(entry => entry.LogLevel == LogLevel.Fail);
        var errors = entries.Count(entry => entry.LogLevel == LogLevel.Error);
        var warnings = entries.Count(entry => entry.LogLevel == LogLevel.Warning);
        var result = failures > 0 ? "FAILED" : "PASSED";

        var report = new StringBuilder();
        report.AppendLine("Softly test log");
        if (!string.IsNullOrWhiteSpace(testName))
        {
            report.Append("Test: ").AppendLine(testName);
        }

        report.Append("Generated: ").AppendLine(DateTimeOffset.Now.ToString("yyyy-MM-dd HH:mm:ss zzz", CultureInfo.InvariantCulture));
        report.Append("Result: ").Append(result)
            .Append(CultureInfo.InvariantCulture, $" ({passed} passed, {failed} failed of {passed + failed} assertions; {errors} error(s), {warnings} warning(s))")
            .AppendLine();
        report.AppendLine(Separator);

        foreach (var entry in entries)
        {
            report.AppendLine(FormatEntry(entry));
        }

        report.AppendLine(Separator);
        report.Append("Total: ").Append(result).Append(" - ").Append(failures).Append(" failure(s)").AppendLine();
        return report.ToString();
    }

    private static string FormatEntry(BaseConsoleLog entry)
    {
        var timestamp = entry.EntryDateTime == default
            ? string.Empty
            : entry.EntryDateTime.ToString("HH:mm:ss.fff ", CultureInfo.InvariantCulture);

        var body = entry.LogLevel switch
        {
            LogLevel.Pass => BaseConsoleLog.FormatPass(entry, includeDetails: true),
            LogLevel.Fail => BaseConsoleLog.FormatFailure(entry),
            LogLevel.Info => $"[INFO] {entry.Message}",
            LogLevel.Warning => $"[WARNING] {entry.Message}",
            LogLevel.KnownIssue => $"[KNOWN ISSUE] {entry.Message}",
            LogLevel.Bug => $"[BUG] {entry.Message}",
            LogLevel.Severe => $"[SEVERE] {entry.Message}",
            _ => FormatError(entry)
        };

        return $"{timestamp}{body}{Environment.NewLine}";
    }

    private static string FormatError(BaseConsoleLog entry)
    {
        var text = new StringBuilder().Append("[ERROR] ").Append(entry.Message.Trim());
        if (!string.IsNullOrWhiteSpace(entry.Error?.StackTrace))
        {
            text.AppendLine().Append("Stack Trace: ").Append(entry.Error.StackTrace.Trim());
        }

        return text.ToString();
    }
}
