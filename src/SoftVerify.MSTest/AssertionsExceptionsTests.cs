using SoftVerify.Logging;
using SoftAssertions = SoftVerify.Assertions.Assertions;

namespace SoftVerify.MSTest;

[TestClass]
[TestCategory("Assertions.Exceptions")]
public sealed class AssertionsExceptionsTests
{
    [TestMethod]
    public async Task ExceptionAssertionsSupportSyncAsyncAndExactTypes()
    {
        var log = new BaseLog(output: TextWriter.Null);
        var syncException = SoftAssertions.Throws<ArgumentException>(
            () => throw new ArgumentNullException("name"), log, "derived exception accepted");
        var asyncException = await SoftAssertions.ThrowsAsync<InvalidOperationException>(
            () => Task.FromException(new InvalidOperationException("async")), log, "expected async exception");

        Assert.IsInstanceOfType<ArgumentNullException>(syncException);
        Assert.AreEqual("async", asyncException?.Message);
        Assert.AreEqual(0, log.FailCount);

        var mismatchLog = new BaseLog(output: TextWriter.Null);
        var mismatch = SoftAssertions.Throws<ArgumentException>(
            () => throw new ArgumentNullException("name"), mismatchLog, "exact type", exactType: true);
        Assert.IsNull(mismatch);
        Assert.AreEqual(1, mismatchLog.FailCount);

        var missingLog = new BaseLog(output: TextWriter.Null);
        SoftAssertions.Throws<InvalidOperationException>(() => { }, missingLog, "missing exception");
        Assert.AreEqual(1, missingLog.FailCount);
    }
}