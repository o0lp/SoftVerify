namespace Softly.Tests.TestMethods;

[TestClass]
[TestCategory(TestTrait.Unit, TestTrait.Verify)]
public sealed class AssertionsVerifyCompatibilityTests
{
    public TestContext TestContext { get; set; } = null!;

    [TestInitialize]
    public void InitializeSoftly() => SoftlyMSTestLifecycle.Initialize(TestContext);

    [TestCleanup]
    public void CleanupSoftly() => SoftlyMSTestLifecycle.Cleanup();

    [TestMethod]
    [TestCategory(TestTrait.Positive)]
    public void DirectVerifyWorksWithMSTestAssertionsAndAdapterFailureReporting()
    {
        Assertions.Verify(true).IsTrue("direct Verify success");
        Assert.AreEqual(1, TestLogs.Log.PassCount);

        using var failures = TestLogs.BeginScope(new TestContextLogWriter(TestContext));
        Assertions.Verify(false).IsTrue("direct Verify failure");

        var exception = Assert.ThrowsExactly<AssertFailedException>(failures.Log.AssertAll);
        Assert.IsTrue(exception.Message.Contains("direct Verify failure", StringComparison.Ordinal));
    }

    [TestMethod]
    [TestCategory(TestTrait.Positive)]
    public void DirectVerifyCanTargetAnExplicitAmbientLog()
    {
        var ambientLog = TestLogs.Log;
        using var explicitScope = TestLogs.BeginScope(new TestContextLogWriter(TestContext));

        Assertions.Verify(false, explicitScope.Log).IsTrue("explicit logger failure");

        Assert.AreEqual(0, ambientLog.AssertionFailCount);
        Assert.AreEqual(1, explicitScope.Log.AssertionFailCount);
    }
}
