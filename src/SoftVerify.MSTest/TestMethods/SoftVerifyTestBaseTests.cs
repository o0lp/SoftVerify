namespace SoftVerify.MSTest.TestMethods;

[TestClass]
[TestCategory(TestTrait.Unit, TestTrait.Logging)]
public sealed class SoftVerifyTestBaseTests
{
    public TestContext TestContext { get; set; } = null!;

    [TestMethod]
    [TestCategory(TestTrait.Positive)]
    public void InitializeUsesOneAmbientLogAndCleanupRestoresPreviousLog()
    {
        using var previousScope = TestLogs.BeginScope(TextWriter.Null);
        var previousLog = TestLogs.Log;
        var fixture = new Fixture(TestContext);

        fixture.InitializeSoftVerify();

        Assert.AreSame(fixture.Log, TestLogs.Log);
        true.IsTrue("ambient assertion uses the fixture log");
        fixture.CleanupSoftVerify();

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
        fixture.InitializeSoftVerify();
        false.IsTrue("expected cleanup failure");

        var exception = Assert.ThrowsExactly<AssertFailedException>(fixture.CleanupSoftVerify);

        Assert.IsTrue(exception.Message.Contains("expected cleanup failure", StringComparison.Ordinal));
        Assert.AreSame(previousLog, TestLogs.Log);
        Assert.AreEqual(1, fixture.Log.AssertionFailCount);
    }

    private sealed class Fixture : BaseTest
    {
        public Fixture(TestContext testContext)
        {
            TestContext = testContext;
        }

        public BaseLog Log => Logging;
    }
}

[TestClass]
[TestCategory(TestTrait.Unit, TestTrait.Logging)]
public sealed class SoftVerifyTestBaseLifecycleIntegrationTests : BaseTest
{
    [TestMethod]
    [TestCategory(TestTrait.Positive)]
    public void InheritedLifecycleInitializesAmbientLogAndCompletesCleanup()
    {
        Assert.AreSame(Logging, TestLogs.Log);
        true.IsTrue("inherited lifecycle captured assertion");
    }
}
