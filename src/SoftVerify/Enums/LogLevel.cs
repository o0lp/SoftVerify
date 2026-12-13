namespace SoftVerify.Enums;

/// <summary>
/// Defines log levels for automation logging.
/// </summary>
public enum LogLevel
{
    /// <summary>
    /// Informational log entry.
    /// </summary>
    Info,

    /// <summary>
    /// Warning log entry.
    /// </summary>
    Warning,

    /// <summary>
    /// Log entry indicating a passing condition.
    /// </summary>
    Pass,

    /// <summary>
    /// Log entry indicating a failed condition.
    /// </summary>
    Fail,

    /// <summary>
    /// Log entry for errors.
    /// </summary>
    Error,

    /// <summary>
    /// Log entry for known issues.
    /// </summary>
    KnownIssue,

    /// <summary>
    /// Log entry for bugs.
    /// </summary>
    Bug,

    /// <summary>
    /// Indicates a severe level, typically used to represent critical or fatal conditions.
    /// </summary>
    Severe
}