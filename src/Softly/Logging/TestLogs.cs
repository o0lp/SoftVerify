namespace Softly.Logging;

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
    /// Starts an isolated log scope for a test and makes it the current log until disposed.
    /// </summary>
    /// <param name="output">Optional log output writer. Defaults to no console output.</param>
    /// <param name="assertionOptions">Default assertion options for the scope. Defaults to detailed pass output and soft failures.</param>
    /// <returns>A scope that exposes the test log and restores the previous log when disposed.</returns>
    public static TestLogScope BeginScope(TextWriter? output = null, AssertionOptions? assertionOptions = null)
    {
        var previousLog = CurrentLog.Value;
        var log = new BaseLog(output: output ?? TextWriter.Null, assertionOptions: assertionOptions);
        CurrentLog.Value = log;
        return new TestLogScope(log, previousLog);
    }

    internal static BaseLog? Current => CurrentLog.Value;

    internal static void Restore(BaseLog? log) => CurrentLog.Value = log;

    /// <summary>
    /// Initializes a new instance of the <see cref="TestLogs"/> class and sets the current context's log.
    /// </summary>
    /// <param name="baseLog">The base log instance to be used.</param>
    public TestLogs(BaseLog baseLog)
    {
        Log = baseLog;
    }
}
