using SoftVerify.Exceptions;
using SoftVerify.Logging;
using SoftAssertions = SoftVerify.Assertions.Assertions;

namespace SoftVerify.MSTest;

[TestClass]
[TestCategory("Verify")]
public sealed class VerifyBehaviorTests
{
    [TestMethod]
    public void VerifyCanFailHardImmediatelyWhenRequested()
    {
        var log = new BaseLog(output: TextWriter.Null);

        var exception = Assert.ThrowsExactly<SoftAssertionException>(() =>
            SoftAssertions.Verify(false, log, failHard: true).IsTrue("hard boolean failure"));

        Assert.AreEqual(1, log.FailCount);
        Assert.AreEqual("hard boolean failure", exception.Failures.Single().Message);
    }

    [TestMethod]
    public void VerifyDefaultsToSoftFailureWhenFailHardIsOmitted()
    {
        var log = new BaseLog(output: TextWriter.Null);

        SoftAssertions.Verify(false, log).IsTrue("soft boolean failure");

        Assert.AreEqual(1, log.FailCount);
    }

    [TestMethod]
    public void MSTestAdapterFailsAfterSoftAssertionFailures()
    {
        var log = new BaseLog(output: TextWriter.Null);
        SoftAssertions.Verify(false, log).IsTrue("boolean mismatch");

        var exception = Assert.ThrowsExactly<AssertFailedException>(log.AssertAll);

        Assert.IsTrue(exception.Message.Contains("soft assertion", StringComparison.OrdinalIgnoreCase));
    }
}