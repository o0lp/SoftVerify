namespace SoftVerify.MSTest.TestMethods;

[TestClass]
[TestCategory(TestTrait.Unit, TestTrait.Verify)]
public sealed class VerifyBehaviorTests
{
    [TestMethod]
    [TestCategory(TestTrait.Negative)]
    public void VerifyCanFailHardImmediatelyWhenRequested()
    {
        var log = new BaseLog(output: TextWriter.Null);

        var exception = Assert.ThrowsExactly<SoftAssertionException>(() =>
            Assertions.Verify(false, log, failHard: true).IsTrue("hard boolean failure"));

        Assert.AreEqual(1, log.FailCount);
        Assert.AreEqual("hard boolean failure", exception.Failures.Single().Message);
    }

    [TestMethod]
    [TestCategory(TestTrait.Negative)]
    public void VerifyDefaultsToSoftFailureWhenFailHardIsOmitted()
    {
        var log = new BaseLog(output: TextWriter.Null);

        Assertions.Verify(false, log).IsTrue("soft boolean failure");

        Assert.AreEqual(1, log.FailCount);
    }

    [TestMethod]
    [TestCategory(TestTrait.Negative)]
    public void MSTestAdapterFailsAfterSoftAssertionFailures()
    {
        var log = new BaseLog(output: TextWriter.Null);
        Assertions.Verify(false, log).IsTrue("boolean mismatch");

        var exception = Assert.ThrowsExactly<AssertFailedException>(log.AssertAll);

        Assert.IsTrue(exception.Message.Contains("soft assertion", StringComparison.OrdinalIgnoreCase));
    }

    [TestMethod]
    [TestCategory(TestTrait.Positive)]
    public void VerifyTrueRecordsAPassingAssertion()
    {
        var log = new BaseLog(output: TextWriter.Null);

        Assertions.Verify(true, log).IsTrue("true value");

        Assert.AreEqual(0, log.FailCount);
        Assert.AreEqual(1, log.LogEntries.Count(entry => entry.IsAssertion));
    }

    [TestMethod]
    [TestCategory(TestTrait.Positive)]
    public void VerifyFalseRecordsAPassingAssertion()
    {
        var log = new BaseLog(output: TextWriter.Null);

        Assertions.Verify(false, log).IsFalse("false value");

        Assert.AreEqual(0, log.FailCount);
    }

    [TestMethod]
    [TestCategory(TestTrait.Positive)]
    public void HardFailureModeDoesNotThrowWhenAssertionPasses()
    {
        var log = new BaseLog(output: TextWriter.Null);

        Assertions.Verify(true, log, failHard: true).IsTrue("hard mode pass");

        Assert.AreEqual(0, log.FailCount);
    }

    [TestMethod]
    [TestCategory(TestTrait.Negative)]
    public void SoftFailureAllowsFollowingAssertionsToRun()
    {
        var log = new BaseLog(output: TextWriter.Null);

        Assertions.Verify(false, log).IsTrue("first assertion fails softly");
        Assertions.Verify(true, log).IsTrue("following assertion runs");

        Assert.AreEqual(1, log.FailCount);
        Assert.AreEqual(2, log.LogEntries.Count(entry => entry.IsAssertion));
    }

    [TestMethod]
    [TestCategory(TestTrait.Negative)]
    public void ExplicitLogOverridesCurrentAmbientLog()
    {
        using var scope = TestLogs.BeginScope(TextWriter.Null);
        var explicitLog = new BaseLog(output: TextWriter.Null);

        Assertions.Verify(false, explicitLog).IsTrue("explicit logger");

        Assert.AreEqual(1, scope.Log.FailCount);
        Assert.AreEqual(1, explicitLog.FailCount);
    }

    [TestMethod]
    [TestCategory(TestTrait.Negative)]
    public void NestedLogScopeRestoresOuterLog()
    {
        using var outerScope = TestLogs.BeginScope(TextWriter.Null);
        var outerLog = TestLogs.Log;
        using (TestLogs.BeginScope(TextWriter.Null))
        {
            Assert.AreNotSame(outerLog, TestLogs.Log);
        }

        Assert.AreSame(outerLog, TestLogs.Log);
    }

    [TestMethod]
    [TestCategory(TestTrait.Negative)]
    public void AssertionFactoryUsesAmbientLogWhenLoggerIsOmitted()
    {
        using var scope = TestLogs.BeginScope(TextWriter.Null);

        Assertions.Verify(false).IsTrue("ambient soft failure");

        Assert.AreEqual(1, scope.Log.FailCount);
    }
}