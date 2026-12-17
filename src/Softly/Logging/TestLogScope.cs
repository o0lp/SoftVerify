namespace Softly.Logging;

/// <summary>
/// Represents an isolated log scope for a single test execution.
/// </summary>
public sealed class TestLogScope : IDisposable
{
    private readonly BaseLog? _previousLog;
    private readonly AsyncLocal<bool> _disposed = new();

    internal TestLogScope(BaseLog log, BaseLog? previousLog)
    {
        Log = log;
        _previousLog = previousLog;
    }

    /// <summary>Gets the log associated with this scope.</summary>
    public BaseLog Log { get; }

    /// <summary>Restores the log that was active before this scope began.</summary>
    public void Dispose()
    {
        if (_disposed.Value)
        {
            return;
        }

        TestLogs.Restore(_previousLog);
        _disposed.Value = true;
    }
}
