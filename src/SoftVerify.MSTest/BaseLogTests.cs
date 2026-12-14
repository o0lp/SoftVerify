namespace SoftVerify.MSTest;

[TestClass]
[TestCategory("Logging")]
public sealed class BaseLogTests
{
    [TestMethod]
    [TestCategory("Negative")]
    public void ThrowIfFailedAggregatesEverySoftAssertionFailure()
    {
        var log = new BaseLog(output: TextWriter.Null);
        Verify(1, log).Equals(2, "integer mismatch");
        Verify("actual", log).Equals("expected", "string mismatch");

        var exception = Assert.ThrowsExactly<SoftAssertionException>(log.ThrowIfFailed);

        Assert.AreEqual(2, exception.Failures.Count);
        Assert.IsTrue(exception.Message.Contains("integer mismatch", StringComparison.Ordinal));
        Assert.IsTrue(exception.Message.Contains("string mismatch", StringComparison.Ordinal));
    }

    [TestMethod]
    [TestCategory("Exploratory")]
    public void LogEntriesRemainConsistentDuringConcurrentWrites()
    {
        var log = new BaseLog(output: TextWriter.Null);

        Parallel.For(0, 500, index => log.Info(index.ToString()));

        Assert.AreEqual(500, log.Count);
    }

    [TestMethod]
    [TestCategory("Positive")]
    public void InfoAddsAnEntryAndIncrementsInfoCount()
    {
        var log = new BaseLog(output: TextWriter.Null);

        log.Info("details");

        Assert.AreEqual(1, log.InfoCount);
        Assert.AreEqual("details", log.LogEntries.Single().Message);
    }

    [TestMethod]
    [TestCategory("Positive")]
    public void WarningIsCountedWithoutChangingOtherLevels()
    {
        var log = new BaseLog(output: TextWriter.Null);

        log.Warning("careful");

        Assert.AreEqual(1, log.WarningCount);
        Assert.AreEqual(0, log.ErrorCount);
        Assert.AreEqual(0, log.FailCount);
    }

    [TestMethod]
    [TestCategory("Positive")]
    public void ErrorOverloadRecordsErrorDetails()
    {
        var log = new BaseLog(output: TextWriter.Null);

        log.Error("operation failed");

        Assert.AreEqual(1, log.ErrorCount);
        Assert.IsTrue(log.LogEntries.Single().Error?.FailureReason.Contains("operation failed", StringComparison.Ordinal) == true);
    }

    [TestMethod]
    [TestCategory("Positive")]
    public void PassRecordsPassEntryWithoutFailure()
    {
        var log = new BaseLog(output: TextWriter.Null);

        log.Pass("check", "condition met", true);

        Assert.AreEqual(1, log.Count);
        Assert.AreEqual(0, log.FailCount);
    }

    [TestMethod]
    [TestCategory("Negative")]
    public void FailRecordsEntryBeforeThrowingInHardMode()
    {
        var log = new BaseLog(output: TextWriter.Null);

        Assert.ThrowsExactly<SoftAssertionException>(() =>
            log.Fail("hard failure", new ErrorMessage("bad value"), true, failHard: true));

        Assert.AreEqual(1, log.FailCount);
        Assert.AreEqual("hard failure", log.LogEntries.Single().Message);
    }

    [TestMethod]
    [TestCategory("Exploratory")]
    public void ResultFilePathsAreUniqueWithoutCaseSensitivity()
    {
        var log = new BaseLog(output: TextWriter.Null);
        log.AddResultFilePath("artifact.txt");
        log.AddResultFilePath("ARTIFACT.TXT");

        Assert.AreEqual(1, log.GetResultFilePaths().Count);
    }

    [TestMethod]
    [TestCategory("Exploratory")]
    public void ClearingResultFilePathsLeavesLogEntriesUntouched()
    {
        var log = new BaseLog(output: TextWriter.Null);
        log.AddResultFilePath("artifact.txt");
        log.Info("still present");

        log.ClearResultFilePaths();

        Assert.AreEqual(0, log.GetResultFilePaths().Count);
        Assert.AreEqual(1, log.Count);
    }

    [TestMethod]
    [TestCategory("Exploratory")]
    public void ReturnedEntryListIsDetachedFromLogSnapshot()
    {
        var log = new BaseLog(output: TextWriter.Null);
        log.Info("retained");
        var entries = log.GetLogEntries();

        entries.Clear();

        Assert.AreEqual(1, log.Count);
    }
}