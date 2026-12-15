using Softly.Exceptions;
using Softly.Logging;
using System.Text;

namespace Softly.NUnit;

/// <summary>Provides reusable NUnit initialization and cleanup for consumers who do not inherit from <see cref="SoftlyNUnitTest"/>.</summary>
public static class SoftlyNUnitLifecycle
{
    private static readonly AsyncLocal<TestLogScope?> CurrentScope = new();

    /// <summary>Starts an isolated Softly log and routes assertion output to the NUnit test output.</summary>
    /// <param name="assertionOptions">Optional pass-output defaults for this test.</param>
    /// <returns>The log associated with the current test.</returns>
    public static BaseLog Initialize(AssertionOptions? assertionOptions = null)
    {
        if (CurrentScope.Value is not null)
        {
            throw new InvalidOperationException("The Softly test log has already been initialized.");
        }

        var scope = TestLogs.BeginScope(new NUnitTextWriter(), assertionOptions);
        CurrentScope.Value = scope;
        return scope.Log;
    }

    /// <summary>
    /// Fails the NUnit test if any soft assertions failed, writes the log file when <see cref="SoftlyLogFiles"/> is enabled,
    /// attaches that file to the NUnit result, then restores the previous log.
    /// </summary>
    public static void Cleanup()
    {
        var scope = CurrentScope.Value;
        if (scope is null)
        {
            return;
        }

        try
        {
            var path = SoftlyLogFiles.WriteIfEnabled(scope.Log, TestContext.CurrentContext.Test.FullName);
            if (path is not null)
            {
                TestContext.AddTestAttachment(path);
            }

            try
            {
                scope.Log.ThrowIfFailed();
            } catch (SoftlyException exception)
            {
                Assert.Fail(exception.Message);
            }
        }
        finally
        {
            scope.Dispose();
            CurrentScope.Value = null;
        }
    }

    private sealed class NUnitTextWriter : TextWriter
    {
        public override Encoding Encoding => Encoding.UTF8;

        public override void WriteLine(string? value) => TestContext.Out.WriteLine(value ?? string.Empty);
    }
}
