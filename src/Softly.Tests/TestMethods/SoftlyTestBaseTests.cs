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
