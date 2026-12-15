using Softly.Logging;

namespace Softly.NUnit;

/// <summary>Provides opt-in per-test Softly logging and fails the NUnit test when soft assertions fail.</summary>
public abstract class SoftlyNUnitTest
{
    /// <summary>Gets the log shared by ambient extensions and explicit Verify calls.</summary>
    protected BaseLog Logging { get; private set; } = null!;

    /// <summary>Gets the assertion options for each test. Override to customize output, fail-hard behavior, or case sensitivity.</summary>
    protected virtual AssertionOptions AssertionLogOptions => AssertionOptions.Default;

    /// <summary>Starts an isolated assertion log for the current test.</summary>
    [SetUp]
    public void InitializeSoftly() => Logging = SoftlyNUnitLifecycle.Initialize(AssertionLogOptions);

    /// <summary>Fails the current test if assertions failed, then restores the previous log.</summary>
    [TearDown]
    public void CleanupSoftly() => SoftlyNUnitLifecycle.Cleanup();
}
