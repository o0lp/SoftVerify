namespace Softly.MSTest;

/// <summary>
/// Provides opt-in per-test Softly logging and fails the MSTest when soft assertions fail.
/// </summary>

[TestClass]
public abstract class SoftlyMSTestTest
{
    private bool _initialized;

    /// <summary>Gets or sets the MSTest context for the current test.</summary>
    public TestContext TestContext { get; set; } = null!;

    /// <summary>Gets the log shared by ambient extensions and explicit Verify calls.</summary>
    protected BaseLog Logging { get; private set; } = null!;

    /// <summary>Gets the assertion options for each test. Override to customize output, fail-hard behavior, or case sensitivity.</summary>
    protected virtual AssertionOptions AssertionLogOptions => AssertionOptions.Default;

    /// <summary>Starts an isolated assertion log for the current test.</summary>
    [TestInitialize]
    public void InitializeSoftly()
    {
#if NET6_0_OR_GREATER
        ArgumentNullException.ThrowIfNull(TestContext);
#else
        if (TestContext is null)
        {
            throw new ArgumentNullException(nameof(TestContext));
        }
#endif

        if (_initialized)
        {
            throw new InvalidOperationException("The Softly test log has already been initialized.");
        }

        Logging = SoftlyMSTestLifecycle.Initialize(TestContext, AssertionLogOptions);
        _initialized = true;
    }

    /// <summary>Fails the current test if assertions failed, then restores the previous log.</summary>
    [TestCleanup]
    public void CleanupSoftly()
    {
        if (!_initialized)
        {
            return;
        }

        try
        {
            SoftlyMSTestLifecycle.Cleanup(TestContext);
        } finally
        {
            _initialized = false;
        }
    }
}
