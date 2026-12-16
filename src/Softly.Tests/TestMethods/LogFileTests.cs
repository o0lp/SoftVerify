namespace Softly.Tests.TestMethods;

[TestClass]
[TestCategory(TestTrait.Unit, TestTrait.Logging)]
public sealed class LogFileTests
{
    public TestContext TestContext { get; set; } = null!;

    [TestMethod]
    [TestCategory(TestTrait.Positive)]
    public void TextFormatterWritesHeaderEntriesDetailsAndSummary()
    {
        using var scope = TestLogs.BeginScope(TextWriter.Null);
        var log = scope.Log;
        log.Info("starting");
        log.Warning("careful");
        log.KnownIssue("known");
        log.Bug("BUG-1");
        log.Error("broken");
        log.Error(new ErrorMessage(Thrown()));
        log.Pass("plain pass", "reason", isAssertion: false);
        log.Fail("plain fail", new ErrorMessage("why"), isAssertion: false);
        Assertions.Verify(1, log).Equals(1, "numbers match");
        Assertions.Verify(1, log).Equals(2, "numbers differ");

        var report = new TextLogFormatter().Format(log, "Checkout flow");

        StringAssert.Contains(report, "Test: Checkout flow");
        StringAssert.Contains(report, "Result: FAILED (1 passed, 1 failed of 2 assertions; 2 error(s), 1 warning(s))");
        StringAssert.Contains(report, "[INFO] starting");
        StringAssert.Contains(report, "[WARNING] careful");
        StringAssert.Contains(report, "[KNOWN ISSUE] known");
        StringAssert.Contains(report, "[BUG] BUG-1");
        StringAssert.Contains(report, "[ERROR] broken");
        StringAssert.Contains(report, "Stack Trace:");
        StringAssert.Contains(report, "Message: numbers match");
        StringAssert.Contains(report, "Message: numbers differ");
        StringAssert.Contains(report, "[PASS]");
        StringAssert.Contains(report, "[FAIL]");
        StringAssert.Contains(report, "Total: FAILED - 2 failure(s)");
        Assert.AreEqual(report.Replace(GeneratedLine(report), string.Empty), log.ToReport("Checkout flow").Replace(GeneratedLine(log.ToReport("Checkout flow")), string.Empty));
    }

    private static InvalidOperationException Thrown()
    {
        try
        {
            throw new InvalidOperationException("boom");
        } catch (InvalidOperationException ex)
        {
            return ex;
        }
    }

    [TestMethod]
    [TestCategory(TestTrait.Positive)]
    public void TextFormatterReportsPassedWhenNothingFailed()
    {
        using var scope = TestLogs.BeginScope(TextWriter.Null);
        Assertions.Verify(true, scope.Log).IsTrue("is true");

        var report = new TextLogFormatter().Format(scope.Log);

        StringAssert.Contains(report, "Result: PASSED (1 passed, 0 failed of 1 assertions");
        Assert.IsFalse(report.Contains("Test:", StringComparison.Ordinal));
        Assert.AreEqual(".txt", new TextLogFormatter().FileExtension);
        Assert.ThrowsExactly<ArgumentNullException>(() => new TextLogFormatter().Format(null!));
    }

    [TestMethod]
    [DoNotParallelize]
    [TestCategory(TestTrait.Positive)]
    public async Task LogFilesAreNamedAfterTheTestAndContainTheReport()
    {
        using var temp = new TempLogDirectory();
        using var scope = TestLogs.BeginScope(TextWriter.Null);
        Assertions.Verify(2, scope.Log).Equals(3, "mismatch is reported");

        var syncPath = await SoftlyLogFiles.WriteAsync(scope.Log, "Login: valid/invalid user");
        var asyncPath = await SoftlyLogFiles.WriteAsync(scope.Log, "   ");
        var content = await File.ReadAllTextAsync(syncPath);

        Assert.AreEqual(temp.Path, Path.GetDirectoryName(syncPath));
        StringAssert.StartsWith(Path.GetFileName(syncPath), "Login__valid_invalid_user_");
        StringAssert.EndsWith(syncPath, ".txt");
        StringAssert.Contains(content, "Test: Login: valid/invalid user");
        StringAssert.Contains(content, "Message: mismatch is reported");
        StringAssert.StartsWith(Path.GetFileName(asyncPath), "Output");
        Assert.AreNotEqual(syncPath, asyncPath);
    }

    [TestMethod]
    [DoNotParallelize]
    [TestCategory(TestTrait.Positive)]
    public void LongTestNamesAreTruncatedInFileNames()
    {
        using var temp = new TempLogDirectory();
        using var scope = TestLogs.BeginScope(TextWriter.Null);

        var path = SoftlyLogFiles.Write(scope.Log, new string('a', 500));

        Assert.IsTrue(Path.GetFileName(path).StartsWith(new string('a', 100) + "_", StringComparison.Ordinal));
        Assert.IsFalse(Path.GetFileName(path).StartsWith(new string('a', 101), StringComparison.Ordinal));
    }

    [TestMethod]
    [DoNotParallelize]
    [TestCategory(TestTrait.Positive)]
    public void WriteIfEnabledHonorsExplicitSettingAndEnvironmentVariable()
    {
        using var temp = new TempLogDirectory();
        using var scope = TestLogs.BeginScope(TextWriter.Null);
        var previous = Environment.GetEnvironmentVariable(SoftlyLogFiles.EnabledVariable);

        try
        {
            SoftlyLogFiles.Enabled = false;
            Assert.IsNull(SoftlyLogFiles.WriteIfEnabled(scope.Log, "disabled"));

            SoftlyLogFiles.Enabled = true;
            Assert.IsNotNull(SoftlyLogFiles.WriteIfEnabled(scope.Log, "enabled"));

            SoftlyLogFiles.Enabled = null;
            Environment.SetEnvironmentVariable(SoftlyLogFiles.EnabledVariable, "TRUE");
            Assert.IsTrue(SoftlyLogFiles.IsEnabled);
            Environment.SetEnvironmentVariable(SoftlyLogFiles.EnabledVariable, "1");
            Assert.IsTrue(SoftlyLogFiles.IsEnabled);
            Environment.SetEnvironmentVariable(SoftlyLogFiles.EnabledVariable, "no");
            Assert.IsFalse(SoftlyLogFiles.IsEnabled);
            Environment.SetEnvironmentVariable(SoftlyLogFiles.EnabledVariable, null);
            Assert.IsFalse(SoftlyLogFiles.IsEnabled);
            Assert.AreEqual(1, Directory.GetFiles(temp.Path).Length);
        } finally
        {
            Environment.SetEnvironmentVariable(SoftlyLogFiles.EnabledVariable, previous);
        }
    }

    [TestMethod]
    [DoNotParallelize]
    [TestCategory(TestTrait.Positive)]
    public void DirectoryFallsBackToEnvironmentVariableThenDefault()
    {
        var previousDirectory = SoftlyLogFiles.Directory;
        var previousVariable = Environment.GetEnvironmentVariable(SoftlyLogFiles.DirectoryVariable);

        try
        {
            SoftlyLogFiles.Directory = null;
            Environment.SetEnvironmentVariable(SoftlyLogFiles.DirectoryVariable, "from-env");
            Assert.AreEqual("from-env", SoftlyLogFiles.ResolveDirectory());

            Environment.SetEnvironmentVariable(SoftlyLogFiles.DirectoryVariable, null);
            Assert.AreEqual(Path.Combine(Environment.CurrentDirectory, "TestResults", "Softly"), SoftlyLogFiles.ResolveDirectory());
        } finally
        {
            SoftlyLogFiles.Directory = previousDirectory;
            Environment.SetEnvironmentVariable(SoftlyLogFiles.DirectoryVariable, previousVariable);
        }
    }

    [TestMethod]
    [DoNotParallelize]
    [TestCategory(TestTrait.Positive)]
    public void CustomFormatterControlsContentAndExtension()
    {
        using var temp = new TempLogDirectory();
        var previous = SoftlyLogFiles.Formatter;

        try
        {
            SoftlyLogFiles.Formatter = new CsvFormatter();
            using var scope = TestLogs.BeginScope(TextWriter.Null);
            scope.Log.Info("one");

            var path = SoftlyLogFiles.Write(scope.Log, "csv");

            StringAssert.EndsWith(path, ".csv");
            Assert.AreEqual("csv:1", File.ReadAllText(path));
            Assert.AreEqual("csv:1", scope.Log.ToReport("csv"));
        } finally
        {
            SoftlyLogFiles.Formatter = previous;
        }
    }

    [TestMethod]
    [DoNotParallelize]
    [TestCategory(TestTrait.Positive)]
    public void MSTestCleanupWritesAndAttachesLogFileWhenEnabled()
    {
        using var temp = new TempLogDirectory();
        SoftlyLogFiles.Enabled = true;

        try
        {
            SoftlyLogFiles.Enabled = true;
            SoftlyMSTestLifecycle.Initialize(TestContext);
            true.IsTrue("adapter writes the file");
            SoftlyMSTestLifecycle.Cleanup(TestContext);

            var file = Directory.GetFiles(temp.Path, "*.txt").Single();
            StringAssert.Contains(File.ReadAllText(file), "Message: adapter writes the file");
            StringAssert.Contains(File.ReadAllText(file), $"Test: {TestContext.TestDisplayName}");
        } finally
        {
            SoftlyLogFiles.Enabled = null;
        }
    }

    [TestMethod]
    [TestCategory(TestTrait.Positive)]
    public void ExplicitLogIsAuthoritativeForOptionsNumberingAndOutputButMirrorsIntoTheActiveScope()
    {
        using var scope = TestLogs.BeginScope(TextWriter.Null);
        var output = new StringWriter();
        var custom = new BaseLog(output: output, assertionOptions: new AssertionOptions { LogPassingAssertions = false });

        Assertions.Verify(1, custom).Equals(1, "first");
        Assertions.Verify(2, custom).Equals(2, "second");

        Assert.AreEqual(string.Empty, output.ToString());
        Assert.AreEqual(2, custom.PassCount);
        Assert.AreEqual(2, scope.Log.PassCount);
        Assert.AreEqual(2, custom.LogEntries[1].AssertionNumber);
    }

    [TestMethod]
    [TestCategory(TestTrait.Negative)]
    public void FailuresOnACustomLogStillFailTheActiveScope()
    {
        using var scope = TestLogs.BeginScope(TextWriter.Null);
        var custom = new BaseLog(output: TextWriter.Null);

        Assertions.Verify(1, custom).Equals(2, "recorded on custom log");

        Assert.AreEqual(1, custom.AssertionFailCount);
        Assert.ThrowsExactly<SoftlyException>(scope.Log.ThrowIfFailed);
    }

    private static string GeneratedLine(string report) => report.Split(Environment.NewLine).First(line => line.StartsWith("Generated:", StringComparison.Ordinal));

    private sealed class CsvFormatter : ILogFormatter
    {
        public string FileExtension => ".csv";

        public string Format(BaseLog log, string? testName = null) => $"csv:{log.Count}";
    }

    private sealed class TempLogDirectory : IDisposable
    {
        private readonly string? _previousDirectory = SoftlyLogFiles.Directory;

        public TempLogDirectory()
        {
            Path = System.IO.Path.Combine(System.IO.Path.GetTempPath(), $"Softly-{Guid.NewGuid():N}");
            SoftlyLogFiles.Directory = Path;
        }

        public string Path { get; }

        public void Dispose()
        {
            SoftlyLogFiles.Directory = _previousDirectory;
            if (Directory.Exists(Path))
            {
                Directory.Delete(Path, recursive: true);
            }
        }
    }
}
