namespace Softly.Logging;

/// <summary>
/// Represents an isolated log scope for a single test execution.
/// </summary>
public sealed class TestLogScope : IDisposable
{
    private static readonly AsyncLocal<ActiveScope?> ActiveScopes = new();
    private readonly BaseLog? _previousLog;

    internal TestLogScope(BaseLog log, BaseLog? previousLog)
    {
        Log = log;
        _previousLog = previousLog;
        ActiveScopes.Value = new ActiveScope(this, ActiveScopes.Value);
    }

    /// <summary>Gets the log associated with this scope.</summary>
    public BaseLog Log { get; }

    /// <summary>Restores the log that was active before this scope began.</summary>
    public void Dispose()
    {
        var current = ActiveScopes.Value;
        List<TestLogScope>? newerScopes = null;
        while (current is not null && current.Scope != this)
        {
            (newerScopes ??= []).Add(current.Scope);
            current = current.Previous;
        }

        if (current is null)
        {
            return;
        }

        var remaining = current.Previous;
        if (newerScopes is not null)
        {
            for (var i = newerScopes.Count - 1; i >= 0; i--)
            {
                remaining = new ActiveScope(newerScopes[i], remaining);
            }
        }

        ActiveScopes.Value = remaining;
        TestLogs.Restore(_previousLog);
    }

    private sealed record ActiveScope(TestLogScope Scope, ActiveScope? Previous);
}
