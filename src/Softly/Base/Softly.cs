namespace Softly.MSTest;

/// <summary>Provides reusable MSTest initialization and cleanup for consumers who do not inherit from <see cref="BaseTest"/>.</summary>
public static class Softly
{
    private static readonly AsyncLocal<TestLogScope?> CurrentScope = new();

    /// <summary>Starts an isolated Softly log and routes assertion output to the MSTest result.</summary>
    /// <param name="testContext">The current MSTest context.</param>
    /// <param name="assertionOptions">Optional pass-output defaults for this test.</param>
    /// <returns>The log associated with the current test.</returns>
    public static BaseLog Initialize(TestContext testContext, AssertionOptions? assertionOptions = null)
    {
        ArgumentNullException.ThrowIfNull(testContext);

        if (CurrentScope.Value is not null)
        {
            throw new InvalidOperationException("The Softly test log has already been initialized.");
        }

        var scope = TestLogs.BeginScope(new TestContextTextWriter(testContext), assertionOptions);
        CurrentScope.Value = scope;
        return scope.Log;
    }

    /// <summary>Fails the MSTest if any soft assertions failed, then restores the previous log.</summary>
    public static void Cleanup()
    {
        var scope = CurrentScope.Value;
        if (scope is null)
        {
            return;
        }

        try
        {
            scope.Log.AssertAll();
        }
        finally
        {
            scope.Dispose();
            CurrentScope.Value = null;
        }
    }

    private sealed class TestContextTextWriter(TestContext testContext) : TextWriter
    {
        public override Encoding Encoding => Encoding.UTF8;

        public override void WriteLine(string? value) => testContext.WriteLine(value ?? string.Empty);
    }
}