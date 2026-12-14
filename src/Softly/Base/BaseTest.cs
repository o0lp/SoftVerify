namespace Softly.MSTest;

/// <summary>
/// Provides opt-in per-test Softly logging and fails the MSTest when soft assertions fail.
/// </summary>

[TestClass]
public abstract class BaseTest
{
    private TestLogScope? _logScope;

    /// <summary>Gets or sets the MSTest context for the current test.</summary>
    public TestContext TestContext { get; set; } = null!;

    /// <summary>Gets the log shared by ambient extensions and explicit Verify calls.</summary>
    protected BaseLog Logging { get; private set; } = null!;

    /// <summary>Gets the assertion output options for each test. Override to customize pass logging.</summary>
    protected virtual AssertionOptions AssertionLogOptions => Softly.Logging.AssertionOptions.Default;

    /// <summary>Starts an isolated assertion log for the current test.</summary>
    [TestInitialize]
    public void InitializeSoftly()
    {
        ArgumentNullException.ThrowIfNull(TestContext);

        if (_logScope is not null)
        {
            throw new InvalidOperationException("The Softly test log has already been initialized.");
        }

        _logScope = TestLogs.BeginScope(new TestContextTextWriter(TestContext), AssertionLogOptions);
        Logging = _logScope.Log;
    }

    /// <summary>Fails the current test if assertions failed, then restores the previous log.</summary>
    [TestCleanup]
    public void CleanupSoftly()
    {
        var logScope = _logScope;
        if (logScope is null)
        {
            return;
        }

        try
        {
            Logging.AssertAll();
        }
        finally
        {
            logScope.Dispose();
            _logScope = null;
        }
    }

    private sealed class TestContextTextWriter(TestContext testContext) : TextWriter
    {
        public override Encoding Encoding => System.Text.Encoding.UTF8;

        public override void WriteLine(string? value) => testContext.WriteLine(value ?? string.Empty);
    }
}