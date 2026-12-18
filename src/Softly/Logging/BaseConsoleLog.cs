namespace Softly.Logging;

/// <summary>
/// Represents a console log entry that captures messages, log levels, additional information, error details, assertion status, and timestamps.
/// </summary>
public class BaseConsoleLog
{
    /// <summary>
    /// Gets or sets the log message associated with this entry.
    /// </summary>
    public string Message { get; } = string.Empty;

    /// <summary>
    /// Gets the error details associated with this log entry (if any).
    /// </summary>
    public ErrorMessage? Error { get; }

    /// <summary>
    /// Gets the logging level indicating the severity or type of the log entry.
    /// </summary>
    public LogLevel LogLevel { get; }

    /// <summary>
    /// Gets additional information related to the log entry.
    /// </summary>
    public string AdditionalInfo { get; } = string.Empty;

    /// <summary>
    /// Gets the date and time when the log entry was created.
    /// </summary>
    public DateTime EntryDateTime { get; }

    /// <summary>
    /// Gets a value indicating whether this log entry is related to an assertion.
    /// </summary>
    public bool IsAssertion { get; }

    /// <summary>Gets the one-based position of this assertion within its test log.</summary>
    public int? AssertionNumber { get; init; }

    /// <summary>
    /// Initializes a new instance of the <see cref="BaseConsoleLog"/> class with default values.
    /// </summary>
    public BaseConsoleLog()
    {
        // No initialization performed for properties in the default constructor.
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="BaseConsoleLog"/> class with a log message.
    /// Other properties remain uninitialized.
    /// </summary>
    /// <param name="message">The log message to associate with the entry.</param>
    public BaseConsoleLog(string message)
    {
        Message = message;
        EntryDateTime = DateTime.Now;
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="BaseConsoleLog"/> class with a log message and logging level.
    /// </summary>
    /// <param name="msg">The log message.</param>
    /// <param name="logLevel">The logging level indicating the type or severity of the log entry.</param>
    public BaseConsoleLog(string msg, LogLevel logLevel)
    {
        Message = msg;
        LogLevel = logLevel;
        EntryDateTime = DateTime.Now;
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="BaseConsoleLog"/> class with a log message, logging level, additional information, and assertion status.
    /// </summary>
    /// <param name="msg">The log message.</param>
    /// <param name="logLevel">The logging level indicating the type or severity of the log entry.</param>
    /// <param name="additionalInfo">Additional information related to the log entry.</param>
    /// <param name="isAssertion">Determines if the log is from an assertion.</param>
    public BaseConsoleLog(string msg, LogLevel logLevel, string additionalInfo, bool isAssertion)
    {
        Message = msg;
        LogLevel = logLevel;
        AdditionalInfo = additionalInfo;
        EntryDateTime = DateTime.Now;
        IsAssertion = isAssertion;
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="BaseConsoleLog"/> class with a log message, logging level, error details, and assertion status.
    /// </summary>
    /// <param name="msg">The log message.</param>
    /// <param name="logLevel">The logging level indicating the type or severity of the log entry.</param>
    /// <param name="error">The error details associated with this log entry.</param>
    /// <param name="isAssertion">Determines if the log is from an assertion.</param>
    public BaseConsoleLog(string msg, LogLevel logLevel, ErrorMessage error, bool isAssertion)
    {
        Message = msg;
        Error = error;
        LogLevel = logLevel;
        EntryDateTime = DateTime.Now;
        IsAssertion = isAssertion;
    }

    /// <summary>
    /// Initializes a failure entry with both its error and assertion context.
    /// </summary>
    /// <param name="msg">The consumer-provided message.</param>
    /// <param name="logLevel">The logging level.</param>
    /// <param name="error">The associated failure reason.</param>
    /// <param name="isAssertion">Whether the entry is an assertion.</param>
    /// <param name="additionalInfo">Assertion type and expected/actual details.</param>
    public BaseConsoleLog(string msg, LogLevel logLevel, ErrorMessage error, bool isAssertion, string additionalInfo)
    {
        Message = msg;
        Error = error;
        LogLevel = logLevel;
        AdditionalInfo = additionalInfo;
        EntryDateTime = DateTime.Now;
        IsAssertion = isAssertion;
    }

    internal static string FormatPass(BaseConsoleLog entry, bool includeDetails)
    {
        var output = new StringBuilder().AppendLine("[PASS]");
        var additionalInfo = entry.AdditionalInfo;
        var hasAdditionalInfo = !string.IsNullOrWhiteSpace(additionalInfo);

        if (entry.IsAssertion)
        {
            output.Append("Assertion");
            if (entry.AssertionNumber is int assertionNumber)
            {
                output.Append(" #").Append(assertionNumber);
            }

            using var reader = new StringReader(additionalInfo);
            var firstLine = reader.ReadLine();
            if (firstLine?.StartsWith("Assertion: ", StringComparison.Ordinal) == true)
            {
                output.Append(": ").AppendLine(firstLine.Substring("Assertion: ".Length));
                if (includeDetails)
                {
                    while (reader.ReadLine() is { } line)
                    {
                        output.AppendLine(line);
                    }
                }
            } else
            {
                output.AppendLine();
                if (includeDetails && hasAdditionalInfo)
                {
                    output.Append("Reason: ").AppendLine(additionalInfo.Trim());
                }
            }
        } else
        {
            output.AppendLine(entry.Message);
            return output.ToString().TrimEnd('\r', '\n');
        }

        return output.Append(CultureInfo.InvariantCulture, $"Message: {entry.Message}").ToString();
    }

    internal static string FormatFailure(BaseConsoleLog entry)
    {
        var output = new StringBuilder().AppendLine("[FAIL]");
        var additionalInfo = entry.AdditionalInfo;
        var hasAdditionalInfo = !string.IsNullOrWhiteSpace(additionalInfo);

        if (entry.IsAssertion)
        {
            output.Append("Assertion");
            if (entry.AssertionNumber is int assertionNumber)
            {
                output.Append(" #").Append(assertionNumber);
            }

            using var reader = new StringReader(additionalInfo);
            var firstLine = reader.ReadLine();
            if (firstLine?.StartsWith("Assertion: ", StringComparison.Ordinal) == true)
            {
                output.Append(": ").AppendLine(firstLine.Substring("Assertion: ".Length));
                while (reader.ReadLine() is { } line)
                {
                    output.AppendLine(line);
                }
            } else
            {
                output.AppendLine();
                if (hasAdditionalInfo)
                {
                    output.Append(additionalInfo.TrimEnd()).AppendLine();
                }
            }
        } else if (hasAdditionalInfo)
        {
            output.AppendLine(additionalInfo.TrimEnd());
        }

        if (!hasAdditionalInfo)
        {
            output.Append("Reason: ").AppendLine((entry.Error?.FailureReason ?? string.Empty).Trim());
        }

        return output.Append(CultureInfo.InvariantCulture, $"Message: {entry.Message}").ToString();
    }
}
