using Softly.Exceptions;
using Softly.Logging;
using System.Text;
using Xunit;

namespace Softly.XUnit.V3;

/// <summary>
/// Provides opt-in per-test Softly logging for xUnit v3. Inherit from this class; assertion failures are raised when the
/// test class instance is disposed, which fails the test.
/// </summary>
public abstract class SoftlyXUnitTest : IDisposable, IAsyncDisposable
{
    private readonly ITestOutputHelper _output;
    private readonly TestLogScope _scope;
    private bool _disposed;

    /// <summary>Starts an isolated assertion log that writes to the xUnit test output.</summary>
    /// <param name="output">The xUnit output helper injected into the test class.</param>
    /// <param name="assertionOptions">Optional pass-output defaults for this test.</param>
    protected SoftlyXUnitTest(ITestOutputHelper output, AssertionOptions? assertionOptions = null)
    {
        ArgumentNullException.ThrowIfNull(output);
        _output = output;
        _scope = TestLogs.BeginScope(new OutputWriter(output), assertionOptions);
    }

    /// <summary>Gets the log shared by ambient extensions and explicit Verify calls.</summary>
    protected BaseLog Logging => _scope.Log;

    /// <summary>Gets or sets an optional test name used when writing log files. Defaults to the test class name.</summary>
    protected string? TestName { get; set; }

    /// <summary>Fails the current test if assertions failed, writes the log file when enabled, then restores the previous log.</summary>
    public void Dispose()
    {
        Dispose(true);
        GC.SuppressFinalize(this);
    }

    /// <summary>Runs asynchronous cleanup and then finalizes the Softly log.</summary>
    public ValueTask DisposeAsync()
    {
        GC.SuppressFinalize(this);
        if (_disposed)
        {
            return ValueTask.CompletedTask;
        }

        ValueTask cleanup;
        try
        {
            cleanup = OnDisposeAsync();
        } catch
        {
            Dispose(true);
            throw;
        }

        _scope.Dispose();
        return CompleteDisposalAsync(cleanup);
    }

    /// <summary>Override to perform asynchronous cleanup before Softly checks for failures.</summary>
    protected virtual ValueTask OnDisposeAsync() => ValueTask.CompletedTask;

    private async ValueTask CompleteDisposalAsync(ValueTask cleanup)
    {
        try
        {
            await cleanup.ConfigureAwait(false);
        } finally
        {
            FinalizeDisposal();
        }
    }

    private void FinalizeDisposal() => Dispose(true);

    /// <summary>Releases the Softly log, raising a <see cref="SoftlyException"/> when any assertion failed.</summary>
    /// <param name="disposing">True when called from <see cref="Dispose()"/>.</param>
    protected virtual void Dispose(bool disposing)
    {
        if (_disposed || !disposing)
        {
            return;
        }

        _disposed = true;
        try
        {
            var path = SoftlyLogFiles.WriteIfEnabled(_scope.Log, TestName ?? GetType().Name);
            if (path is not null)
            {
                _output.WriteLine($"Softly log file: {path}");
            }

            _scope.Log.ThrowIfFailed();
        } finally
        {
            _scope.Dispose();
        }
    }

    private sealed class OutputWriter(ITestOutputHelper output) : TextWriter
    {
        public override Encoding Encoding => Encoding.UTF8;

        public override void Write(char value) => output.Write(value.ToString());

        public override void Write(string? value) => output.Write(value ?? string.Empty);

        public override void WriteLine() => output.WriteLine(string.Empty);

        public override void WriteLine(string? value) => output.WriteLine(value ?? string.Empty);
    }
}
