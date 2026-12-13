namespace SoftVerify.Logging;

/// <summary>
/// Provides a base log associated with the current asynchronous execution context.
/// </summary>
public class TestLogs
{
    private static readonly AsyncLocal<BaseLog?> CurrentLog = new();

    /// <summary>
    /// Gets or sets the base log associated with the current asynchronous execution context.
    /// </summary>
    public static BaseLog Log
    {
        get => CurrentLog.Value ??= new BaseLog();
        set => CurrentLog.Value = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="TestLogs"/> class and sets the current context's log.
    /// </summary>
    /// <param name="baseLog">The base log instance to be used.</param>
    public TestLogs(BaseLog baseLog)
    {
        Log = baseLog;
    }
}