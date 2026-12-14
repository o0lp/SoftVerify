namespace Softly.MSTest.TestMethods;

[TestClass]
[TestCategory(TestTrait.Unit, TestTrait.Logging)]
public sealed class BaseLogTests
{
    [TestMethod]
    [TestCategory(TestTrait.Negative)]
    public void ThrowIfFailedAggregatesEverySoftAssertionFailure()
    {
        var log = new BaseLog(output: TextWriter.Null);
        Assertions.Verify(1, log).Equals(2, "integer mismatch");
        Assertions.Verify("actual", log).Equals("expected", "string mismatch");

        var exception = Assert.ThrowsExactly<SoftAssertionException>(log.ThrowIfFailed);

        Assert.AreEqual(2, exception.Failures.Count);
        Assert.IsTrue(exception.Message.Contains("integer mismatch", StringComparison.Ordinal));
        Assert.IsTrue(exception.Message.Contains("string mismatch", StringComparison.Ordinal));
        Assert.IsTrue(exception.Message.Contains("Assertion #1", StringComparison.Ordinal));
        Assert.IsTrue(exception.Message.Contains("Assertion #2", StringComparison.Ordinal));
        Assert.IsFalse(exception.Message.Contains("Details:", StringComparison.Ordinal));
        Assert.IsTrue(exception.Message.Contains("Expected: 2", StringComparison.Ordinal));
        Assert.IsTrue(exception.Message.Contains("Actual: 1", StringComparison.Ordinal));
        Assert.IsTrue(exception.Message.TrimEnd().EndsWith("Message: string mismatch", StringComparison.Ordinal));
    }

    [TestMethod]
    [TestCategory(TestTrait.Negative)]
    public void LogEntriesRemainConsistentDuringConcurrentWrites()
    {
        var log = new BaseLog(output: TextWriter.Null);

        Parallel.For(0, 500, index => log.Info(index.ToString()));

        Assert.AreEqual(500, log.Count);
    }

    [TestMethod]
    [TestCategory(TestTrait.Positive)]
    public void InfoAddsAnEntryAndIncrementsInfoCount()
    {
        var log = new BaseLog(output: TextWriter.Null);

        log.Info("details");

        Assert.AreEqual(1, log.InfoCount);
        Assert.AreEqual("details", log.LogEntries.Single().Message);
    }

    [TestMethod]
    [TestCategory(TestTrait.Positive)]
    public void WarningIsCountedWithoutChangingOtherLevels()
    {
        var log = new BaseLog(output: TextWriter.Null);

        log.Warning("careful");

        Assert.AreEqual(1, log.WarningCount);
        Assert.AreEqual(0, log.ErrorCount);
        Assert.AreEqual(0, log.FailCount);
    }

    [TestMethod]
    [TestCategory(TestTrait.Positive)]
    public void ErrorOverloadsWriteDetailsAndStackTrace()
    {
        var output = new StringWriter(new StringBuilder());
        var log = new BaseLog(output: output);
        log.Error(new ErrorMessage("simple error"));

        var exception = new InvalidOperationException("stacked error");
        try
        {
            throw exception;
        } catch (InvalidOperationException)
        {
        }

        log.Error("operation", new ErrorMessage(exception), isAssertion: false);

        Assert.AreEqual(2, log.ErrorCount);
        Assert.IsTrue(output.ToString().Contains("Stack Trace:", StringComparison.Ordinal));
        Assert.IsTrue(log.LogEntries.Any(entry => entry.Message.Contains("operation", StringComparison.Ordinal)));
    }

    [TestMethod]
    [TestCategory(TestTrait.Positive)]
    public void KnownIssueAndBugAreRecordedAndWritten()
    {
        var output = new StringWriter(new StringBuilder());
        var log = new BaseLog(output: output);

        log.KnownIssue("known issue details");
        log.Bug("bug details");

        Assert.AreEqual(LogLevel.KnownIssue, log.LogEntries[0].LogLevel);
        Assert.AreEqual(LogLevel.Bug, log.LogEntries[1].LogLevel);
        Assert.IsTrue(output.ToString().Contains("KNOWN ISSUE:known issue details", StringComparison.Ordinal));
        Assert.IsTrue(output.ToString().Contains("ACTIVE BUG LINKED:bug details", StringComparison.Ordinal));
    }

    [TestMethod]
    [TestCategory(TestTrait.Positive)]
    public void OutputMethodsWriteNumberedErrorsAndFailures()
    {
        var output = new StringWriter(new StringBuilder());
        var log = new BaseLog(
        [
            new BaseConsoleLog("error entry", LogLevel.Error, new ErrorMessage("error details"), false),
            new BaseConsoleLog("failure entry", LogLevel.Fail, new ErrorMessage("failure details"), false)
        ], output);

        log.OutputErrors();
        log.OutputFailures();

        Assert.IsTrue(output.ToString().Contains("ERROR:1", StringComparison.Ordinal));
        Assert.IsTrue(output.ToString().Contains("[FAIL]", StringComparison.Ordinal));
        Assert.IsFalse(output.ToString().Contains("Assertion #", StringComparison.Ordinal));
        Assert.IsTrue(output.ToString().Contains("Reason: failure details", StringComparison.Ordinal));
        Assert.IsTrue(output.ToString().Contains("error details", StringComparison.Ordinal));
        Assert.IsTrue(output.ToString().Contains("failure entry", StringComparison.Ordinal));
        Assert.AreEqual($"error entry\r\nfailure entry", log.ToString());
    }

    [TestMethod]
    [DoNotParallelize]
    [TestCategory(TestTrait.Exploratory)]
    public async Task DisposeMethodsWriteLogFilesAndRestoreEnvironment()
    {
        var previousDirectory = Environment.GetEnvironmentVariable("SOFTLY_LOG_DIRECTORY");
        var directory = Path.Combine(Path.GetTempPath(), $"Softly-{Guid.NewGuid():N}");
        Directory.CreateDirectory(directory);
        Environment.SetEnvironmentVariable("SOFTLY_LOG_DIRECTORY", directory);

        try
        {
            var log = new BaseLog(output: TextWriter.Null);
            log.Info("file content");
            await log.DisposeBaseLogAsync(enableOutputLogs: true);

            var files = Directory.GetFiles(directory, "Output*.txt");
            Assert.AreEqual(1, files.Length);
            var fileContents = await Task.WhenAll(files.Select(file => File.ReadAllTextAsync(file)));
            Assert.IsTrue(fileContents.All(content => content.Contains("file content", StringComparison.Ordinal)));

            BaseLog.DisposeBaseLog(directory, "direct.txt", "direct content");
            Assert.AreEqual("direct content", await File.ReadAllTextAsync(Path.Combine(directory, "direct.txt")));
        } finally
        {
            Environment.SetEnvironmentVariable("SOFTLY_LOG_DIRECTORY", previousDirectory);
            Directory.Delete(directory, recursive: true);
        }
    }

    [TestMethod]
    [DoNotParallelize]
    [TestCategory(TestTrait.Exploratory)]
    public void DisposeBaseLogWritesSynchronousOutput()
    {
        var previousDirectory = Environment.GetEnvironmentVariable("SOFTLY_LOG_DIRECTORY");
        var directory = Path.Combine(Path.GetTempPath(), $"Softly-{Guid.NewGuid():N}");
        Directory.CreateDirectory(directory);
        Environment.SetEnvironmentVariable("SOFTLY_LOG_DIRECTORY", directory);

        try
        {
            var log = new BaseLog(output: TextWriter.Null);
            log.Info("sync file content");
            log.DisposeBaseLog(enableOutputLogs: true);

            var file = Directory.GetFiles(directory, "Output*.txt").Single();
            Assert.IsTrue(File.ReadAllText(file).Contains("sync file content", StringComparison.Ordinal));
        } finally
        {
            Environment.SetEnvironmentVariable("SOFTLY_LOG_DIRECTORY", previousDirectory);
            Directory.Delete(directory, recursive: true);
        }
    }

    [TestMethod]
    [DoNotParallelize]
    [TestCategory(TestTrait.Exploratory)]
    public void DisposeBaseLogReportsDisabledOutput()
    {
        var originalOutput = Console.Out;
        var output = new StringWriter(new StringBuilder());

        try
        {
            Console.SetOut(output);
            var log = new BaseLog(output: TextWriter.Null);
            log.DisposeBaseLog(enableOutputLogs: false);
        } finally
        {
            Console.SetOut(originalOutput);
        }

        Assert.AreEqual(1, output.ToString().Split("Output logs are disabled.", StringSplitOptions.None).Length - 1);
    }

    [TestMethod]
    [DoNotParallelize]
    [TestCategory(TestTrait.Exploratory)]
    public async Task DisposeBaseLogAsyncReportsDisabledOutput()
    {
        var originalOutput = Console.Out;
        var output = new StringWriter(new StringBuilder());

        try
        {
            Console.SetOut(output);
            var log = new BaseLog(output: TextWriter.Null);
            await log.DisposeBaseLogAsync(enableOutputLogs: false);
        } finally
        {
            Console.SetOut(originalOutput);
        }

        Assert.AreEqual(1, output.ToString().Split("Output logs are disabled.", StringSplitOptions.None).Length - 1);
    }

    [TestMethod]
    [TestCategory(TestTrait.Positive)]
    public void ErrorOverloadRecordsErrorDetails()
    {
        var log = new BaseLog(output: TextWriter.Null);

        log.Error("operation failed");

        Assert.AreEqual(1, log.ErrorCount);
        Assert.IsTrue(log.LogEntries.Single().Error?.FailureReason.Contains("operation failed", StringComparison.Ordinal) == true);
    }

    [TestMethod]
    [TestCategory(TestTrait.Positive)]
    public void PassRecordsPassEntryWithoutFailure()
    {
        var log = new BaseLog(output: TextWriter.Null);

        log.Pass("check", "condition met", true);

        Assert.AreEqual(1, log.Count);
        Assert.AreEqual(1, log.PassCount);
        Assert.AreEqual(0, log.AssertionFailCount);
        Assert.AreEqual(0, log.FailCount);
    }

    [TestMethod]
    [TestCategory(TestTrait.Negative)]
    public void FailRecordsEntryBeforeThrowingInHardMode()
    {
        var log = new BaseLog(output: TextWriter.Null);

        Assert.ThrowsExactly<SoftAssertionException>(() =>
            log.Fail("hard failure", new ErrorMessage("bad value"), true, failHard: true));

        Assert.AreEqual(1, log.FailCount);
        Assert.AreEqual(1, log.AssertionFailCount);
        Assert.AreEqual("hard failure", log.LogEntries.Single().Message);
    }

    [TestMethod]
    [TestCategory(TestTrait.Negative)]
    public void ResultFilePathsAreUniqueWithoutCaseSensitivity()
    {
        var log = new BaseLog(output: TextWriter.Null);
        log.AddResultFilePath(null!);
        log.AddResultFilePath("  ");
        log.AddResultFilePath("artifact.txt");
        log.AddResultFilePath("ARTIFACT.TXT");

        Assert.AreEqual(1, log.GetResultFilePaths().Count);
    }

    [TestMethod]
    [TestCategory(TestTrait.Negative)]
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
    [TestCategory(TestTrait.Positive)]
    public void WriteLineAddsEntryAndConsoleLogMetadataIsInitialized()
    {
        var output = new StringWriter(new StringBuilder());
        var log = new BaseLog(output: output);

        log.WriteLine("line entry");

        var entry = log.LogEntries.Single();
        var defaultEntry = new BaseConsoleLog();
        var messageEntry = new BaseConsoleLog("message entry");
        var timestampedEntry = new BaseConsoleLog("timed entry", LogLevel.Info);

        Assert.AreEqual("line entry", entry.Message);
        Assert.AreEqual(DateTime.MinValue, entry.EntryDateTime);
        Assert.AreEqual("line entry" + Environment.NewLine, output.ToString());
        Assert.AreEqual(string.Empty, defaultEntry.Message);
        Assert.AreEqual("message entry", messageEntry.Message);
        Assert.AreEqual(string.Empty, messageEntry.AdditionalInfo);
        Assert.IsTrue(timestampedEntry.EntryDateTime > DateTime.MinValue);
    }

    [TestMethod]
    [TestCategory(TestTrait.Negative)]
    public void ReturnedEntryListIsDetachedFromLogSnapshot()
    {
        var log = new BaseLog(output: TextWriter.Null);
        log.Info("retained");
        var entries = log.GetLogEntries();

        entries.Clear();

        Assert.AreEqual(1, log.Count);
    }
}