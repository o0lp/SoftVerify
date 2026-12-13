using SoftVerify.Exceptions;
using SoftVerify.Logging;
using SoftAssertions = SoftVerify.Assertions.Assertions;

namespace SoftVerify.MSTest;

[TestClass]
[TestCategory("Logging")]
public sealed class BaseLogTests
{
    [TestMethod]
    public void ThrowIfFailedAggregatesEverySoftAssertionFailure()
    {
        var log = new BaseLog(output: TextWriter.Null);
        SoftAssertions.Verify(1, log).Equals(2, "integer mismatch");
        SoftAssertions.Verify("actual", log).Equals("expected", "string mismatch");

        var exception = Assert.ThrowsExactly<SoftAssertionException>(log.ThrowIfFailed);

        Assert.AreEqual(2, exception.Failures.Count);
        Assert.IsTrue(exception.Message.Contains("integer mismatch", StringComparison.Ordinal));
        Assert.IsTrue(exception.Message.Contains("string mismatch", StringComparison.Ordinal));
    }

    [TestMethod]
    public void LogEntriesRemainConsistentDuringConcurrentWrites()
    {
        var log = new BaseLog(output: TextWriter.Null);

        Parallel.For(0, 500, index => log.Info(index.ToString()));

        Assert.AreEqual(500, log.Count);
    }
}