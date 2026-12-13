namespace SoftVerify.Logging;

/// <summary>
/// Provides a base logging mechanism with a shared static instance.
/// </summary>
public class TestLogs
{
    private static BaseLog _log = new([]);

    /// <summary>
    /// Gets or sets the shared base log instance.
    /// Returns a no-op fallback instance when the log has not yet been initialized,
    /// so callers in <c>ClassInitialize</c> or <c>AssemblyInitialize</c> never encounter a
    /// <see cref="NullReferenceException"/> before <c>TestInitialize</c> has run.
    /// </summary>
    public static BaseLog Log
    {
        get => _log ??= new BaseLog([]);
        set => _log = value;
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="Log"/> class,
    /// setting the shared logging instance.
    /// </summary>
    /// <param name="baseLog">The base log instance to be used.</param>
    public TestLogs(BaseLog baseLog)
    {
        Log = baseLog;
    }
}