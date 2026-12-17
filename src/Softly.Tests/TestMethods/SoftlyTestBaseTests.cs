namespace Softly.Tests.TestMethods;

[TestClass]
[TestCategory(TestTrait.Unit, TestTrait.Logging)]
public sealed class SoftlyTestBaseTests
{
    public TestContext TestContext { get; set; } = null!;

    [TestMethod]
    [TestCategory(TestTrait.Positive)]
    public void InitializeUsesOneAmbientLogAndCleanupRestoresPreviousLog()
    {
        using var previousScope = TestLogs.BeginScope(TextWriter.Null);
        var previousLog = TestLogs.Log;
        var fixture = new Fixture(TestContext);

        fixture.InitializeSoftly();

        Assert.AreSame(fixture.Log, TestLogs.Log);
        true.IsTrue("ambient assertion uses the fixture log");
        fixture.CleanupSoftly();

        Assert.AreSame(previousLog, TestLogs.Log);
        Assert.AreEqual(1, fixture.Log.PassCount);
    }

    [TestMethod]
    [TestCategory(TestTrait.Negative)]
    public void CleanupFailsMSTestForSoftAssertionFailuresAndRestoresPreviousLog()
    {
        using var previousScope = TestLogs.BeginScope(TextWriter.Null);
        var previousLog = TestLogs.Log;
        var fixture = new Fixture(TestContext);
        fixture.InitializeSoftly();
        false.IsTrue("expected cleanup failure");

        var exception = Assert.ThrowsExactly<AssertFailedException>(fixture.CleanupSoftly);

        Assert.IsTrue(exception.Message.Contains("expected cleanup failure", StringComparison.Ordinal));
        Assert.AreSame(previousLog, TestLogs.Log);
        Assert.AreEqual(1, fixture.Log.AssertionFailCount);
    }

    [TestMethod]
    [TestCategory(TestTrait.Positive)]
    public void InitializeUsesOverriddenAssertionOptions()
    {
        using var previousScope = TestLogs.BeginScope(TextWriter.Null);
        var options = new AssertionOptions { LogPassingAssertions = false };
        var fixture = new Fixture(TestContext, options);

        fixture.InitializeSoftly();

        Assert.IsFalse(fixture.Log.AssertionOptions.LogPassingAssertions);
        fixture.CleanupSoftly();
    }

    [TestMethod]
    [TestCategory(TestTrait.Negative)]
    public void InitializeTwiceThrowsAndCleanupWithoutInitializeIsNoOp()
    {
        using var previousScope = TestLogs.BeginScope(TextWriter.Null);
        var fixture = new Fixture(TestContext);
        fixture.CleanupSoftly();

        fixture.InitializeSoftly();
        Assert.ThrowsExactly<InvalidOperationException>(fixture.InitializeSoftly);
        Assert.ThrowsExactly<InvalidOperationException>(() => SoftlyMSTestLifecycle.Initialize(TestContext));
        fixture.CleanupSoftly();

        SoftlyMSTestLifecycle.Cleanup();
        Assert.ThrowsExactly<ArgumentNullException>(() => SoftlyMSTestLifecycle.Initialize(null!));
        Assert.ThrowsExactly<ArgumentNullException>(() => new Fixture(null!).InitializeSoftly());
        Assert.ThrowsExactly<ArgumentNullException>(() => BaseLogMSTestExtensions.AssertAll(null!));
    }

    [TestMethod]
    [DoNotParallelize]
    [TestCategory(TestTrait.Positive)]
    public void CleanupWritesAndAttachesLogFileWhenEnabled()
    {
        var directory = Path.Combine(Path.GetTempPath(), $"Softly-{Guid.NewGuid():N}");
        var previousDirectory = SoftlyLogFiles.Directory;
        var previous = SoftlyLogFiles.Enabled;
        SoftlyLogFiles.Directory = directory;
        try
        {
            SoftlyLogFiles.Enabled = true;
            using var previousScope = TestLogs.BeginScope(TextWriter.Null);
            var fixture = new Fixture(TestContext);
            fixture.InitializeSoftly();
            true.IsTrue("logged");
            fixture.CleanupSoftly();

            Assert.AreEqual(1, Directory.GetFiles(directory).Length);
        } finally
        {
            SoftlyLogFiles.Enabled = previous;
            SoftlyLogFiles.Directory = previousDirectory;
            if (Directory.Exists(directory))
            {
                Directory.Delete(directory, recursive: true);
            }
        }
    }

    [TestMethod]
    [TestCategory(TestTrait.Negative)]
    public void AssumeUsesDefaultMessage()
    {
        var exception = Assert.ThrowsExactly<AssertInconclusiveException>(() => SoftlyAssume.That(false));

        Assert.Contains("Assumption failed.", exception.Message);
    }

    private sealed class Fixture : SoftlyMSTestTest
    {
        private readonly AssertionOptions _assertionOptions;

        public Fixture(TestContext testContext, AssertionOptions? assertionOptions = null)
        {
            TestContext = testContext;
            _assertionOptions = assertionOptions ?? AssertionOptions.Default;
        }

        public BaseLog Log => Logging;

        protected override AssertionOptions AssertionLogOptions => _assertionOptions;
    }
}

[TestClass]
[TestCategory(TestTrait.Unit, TestTrait.Logging)]
public sealed class ConsumerManagedSoftlyLifecycleIntegrationTests
{
    public TestContext TestContext { get; set; } = null!;

    [TestInitialize]
    public void InitializeSoftly() => SoftlyMSTestLifecycle.Initialize(TestContext);

    [TestCleanup]
    public void CleanupSoftly() => SoftlyMSTestLifecycle.Cleanup();

    [TestMethod]
    [TestCategory(TestTrait.Positive)]
    public void LifecycleHooksInitializeAndCleanUpWithoutBaseTest()
    {
        true.IsTrue("consumer-managed assertion");

        Assert.AreEqual(1, TestLogs.Log.PassCount);
    }
}

[TestClass]
[TestCategory(TestTrait.Unit, TestTrait.Logging)]
public sealed class SoftlyTestBaseLifecycleIntegrationTests : SoftlyMSTestTest
{
    [TestMethod]
    [TestCategory(TestTrait.Positive)]
    public void InheritedLifecycleInitializesAmbientLogAndCompletesCleanup()
    {
        Assert.AreSame(Logging, TestLogs.Log);
        true.IsTrue("inherited lifecycle captured assertion");
    }
}
