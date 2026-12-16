namespace Softly.Tests.TestMethods;

[TestClass]
[TestCategory(TestTrait.Unit, TestTrait.Verify)]
public sealed class VerifyBehaviorTests
{
    public TestContext TestContext { get; set; } = null!;

    [TestInitialize]
    public void InitializeSoftly() => SoftlyMSTestLifecycle.Initialize(TestContext);

    [TestCleanup]
    public void CleanupSoftly() => SoftlyMSTestLifecycle.Cleanup();

    [TestMethod]
    [TestCategory(TestTrait.Negative)]
    public void VerifyCanFailHardImmediatelyWhenRequested()
    {
        using var scope = TestLogs.BeginScope(new TestContextLogWriter(TestContext));
        var exception = ((Action)(() => false.IsTrue("hard boolean failure", options: new AssertionOptions { FailHard = true })))
            .ThrowsExactly<SoftlyException>("hard boolean failure throws", new AssertionOptions { FailHard = true });
        exception?.Failures.Single().Message.IsEqualTo("hard boolean failure", "failure message", new AssertionOptions { FailHard = true });
    }

    [TestMethod]
    [TestCategory(TestTrait.Negative)]
    public void VerifyDefaultsToSoftFailureWhenFailHardIsOmitted()
    {
        using var scope = TestLogs.BeginScope(new TestContextLogWriter(TestContext));
        false.IsTrue("soft boolean failure");
        ((Action)scope.Log.ThrowIfFailed).ThrowsExactly<SoftlyException>("soft boolean failure is aggregated", new AssertionOptions { FailHard = true });
    }

    [TestMethod]
    [TestCategory(TestTrait.Positive)]
    public void VerifyTrueRecordsAPassingAssertion()
    {
        true.IsTrue("true value");
    }

    [TestMethod]
    [TestCategory(TestTrait.Positive)]
    public void VerifyFalseRecordsAPassingAssertion()
    {
        false.IsFalse("false value");
    }

    [TestMethod]
    [TestCategory(TestTrait.Positive)]
    public void HardFailureModeDoesNotThrowWhenAssertionPasses()
    {
        true.IsTrue("hard mode pass", options: new AssertionOptions { FailHard = true });
    }

    [TestMethod]
    [TestCategory(TestTrait.Negative)]
    public void SoftFailureAllowsFollowingAssertionsToRun()
    {
        using var scope = TestLogs.BeginScope(new TestContextLogWriter(TestContext));
        false.IsTrue("first assertion fails softly");
        true.IsTrue("following assertion runs");
        var assertionCount = scope.Log.LogEntries.Count(entry => entry.IsAssertion);
        assertionCount.IsEqualTo(2, "soft failure does not stop following assertions", new AssertionOptions { FailHard = true });
        ((Action)scope.Log.ThrowIfFailed).ThrowsExactly<SoftlyException>("soft failure is aggregated", new AssertionOptions { FailHard = true });
    }

    [TestMethod]
    [TestCategory(TestTrait.Negative)]
    public void NestedLogScopeRestoresOuterLog()
    {
        using var outerScope = TestLogs.BeginScope(new TestContextLogWriter(TestContext));
        var outerLog = TestLogs.Log;
        using (TestLogs.BeginScope(new TestContextLogWriter(TestContext)))
        {
            TestLogs.Log.IsNotSameAs(outerLog, "nested scope uses a different log");
        }

        TestLogs.Log.IsSameAs(outerLog, "outer scope is restored");
    }

    [TestMethod]
    [TestCategory(TestTrait.Negative)]
    public void AssertionFactoryUsesAmbientLogWhenLoggerIsOmitted()
    {
        using var scope = TestLogs.BeginScope(new TestContextLogWriter(TestContext));
        false.IsTrue("ambient soft failure");
        ((Action)scope.Log.ThrowIfFailed).ThrowsExactly<SoftlyException>("ambient failure is aggregated", new AssertionOptions { FailHard = true });
    }
}
