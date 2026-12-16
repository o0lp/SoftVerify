namespace Softly.Tests.TestMethods;

[TestClass]
[TestCategory(TestTrait.Unit, TestTrait.Logging)]
public sealed class AssertionSummaryTests
{
    public TestContext TestContext { get; set; } = null!;

    [TestInitialize]
    public void InitializeSoftly() => SoftlyMSTestLifecycle.Initialize(TestContext);

    [TestCleanup]
    public void CleanupSoftly() => SoftlyMSTestLifecycle.Cleanup();

    [TestMethod]
    [TestCategory(TestTrait.Positive)]
    public void TakeSummaryReturnsZeroCountsWhenNoAssertionsWereRecorded()
    {
        var summary = Assertions.TakeSummary();

        summary.Passed.IsEqualTo(0, "no passing assertions", new AssertionOptions { FailHard = true });
        summary.Failed.IsEqualTo(0, "no failed assertions", new AssertionOptions { FailHard = true });
        summary.Total.IsEqualTo(0, "no assertions total", new AssertionOptions { FailHard = true });
    }

    [TestMethod]
    [TestCategory(TestTrait.Positive)]
    public void TakeSummaryCountsPassingAssertions()
    {
        true.IsTrue("true assertion");
        5.IsEqualTo(5, "equal numbers");

        var summary = Assertions.TakeSummary();

        summary.Passed.IsEqualTo(2, "passing assertion count", new AssertionOptions { FailHard = true });
        summary.Failed.IsEqualTo(0, "failed assertion count", new AssertionOptions { FailHard = true });
    }

    [TestMethod]
    [TestCategory(TestTrait.Negative)]
    public void TakeSummaryCountsFailedAssertions()
    {
        using var scope = TestLogs.BeginScope(new TestContextLogWriter(TestContext));
        false.IsTrue("false assertion");

        var summary = Assertions.TakeSummary();

        summary.Passed.IsEqualTo(0, "passing assertion count", new AssertionOptions { FailHard = true });
        summary.Failed.IsEqualTo(1, "failed assertion count", new AssertionOptions { FailHard = true });
    }

    [TestMethod]
    [TestCategory(TestTrait.Exploratory)]
    public void TakeSummaryCountsPassingAndFailingAssertionsTogether()
    {
        using var scope = TestLogs.BeginScope(new TestContextLogWriter(TestContext));
        true.IsTrue("pass");
        false.IsTrue("fail");
        2.IsEqualTo(2, "second pass");

        var summary = Assertions.TakeSummary();

        summary.Passed.IsEqualTo(2, "passing assertion count", new AssertionOptions { FailHard = true });
        summary.Failed.IsEqualTo(1, "failed assertion count", new AssertionOptions { FailHard = true });
        summary.Total.IsEqualTo(3, "total assertion count", new AssertionOptions { FailHard = true });
    }

    [TestMethod]
    [TestCategory(TestTrait.Exploratory)]
    public void TakingSummaryResetsAssertionCounts()
    {
        true.IsTrue("first scope assertion");

        var firstSummary = Assertions.TakeSummary();
        var secondSummary = Assertions.TakeSummary();

        firstSummary.Passed.IsEqualTo(1, "first summary count", new AssertionOptions { FailHard = true });
        secondSummary.Total.IsEqualTo(0, "second summary starts empty", new AssertionOptions { FailHard = true });
    }

    [TestMethod]
    [TestCategory(TestTrait.Positive)]
    public void PassingAssertionWritesAssertionNumberAndExpectedActualDetails()
    {
        var output = new StringWriter(new StringBuilder());
        using var scope = TestLogs.BeginScope(new TestContextLogWriter(TestContext, output));

        42.IsEqualTo(42, "expected answer");

        var expectedOutput = $"[PASS]{Environment.NewLine}Assertion #1: Equals{Environment.NewLine}Expected: 42{Environment.NewLine}Actual: 42{Environment.NewLine}Message: expected answer{Environment.NewLine}{Environment.NewLine}";
        output.ToString().IsEqualTo(expectedOutput, "passing output", new AssertionOptions { FailHard = true });
    }

    [TestMethod]
    [TestCategory(TestTrait.Positive)]
    public void PassingAssertionCanSuppressExpectedActualDetails()
    {
        var output = new StringWriter(new StringBuilder());
        var options = new AssertionOptions { LogDetailedPassingAssertions = false };
        using var scope = TestLogs.BeginScope(new TestContextLogWriter(TestContext, output), options);

        42.IsEqualTo(42, "expected answer");

        var expectedOutput = $"[PASS]{Environment.NewLine}Assertion #1: Equals{Environment.NewLine}Message: expected answer{Environment.NewLine}{Environment.NewLine}";
        var additionalInfo = scope.Log.LogEntries.Single().AdditionalInfo;
        output.ToString().IsEqualTo(expectedOutput, "detailed output is suppressed", new AssertionOptions { FailHard = true });
        additionalInfo.Contains("Expected: 42", StringComparison.Ordinal).IsTrue("structured details are retained", new AssertionOptions { FailHard = true });
    }

    [TestMethod]
    [TestCategory(TestTrait.Exploratory)]
    public void SuppressingPassingAssertionOutputPreservesCountsAndFailureNumbering()
    {
        var output = new StringWriter(new StringBuilder());
        var options = new AssertionOptions { LogPassingAssertions = false };
        using var scope = TestLogs.BeginScope(new TestContextLogWriter(TestContext, output), options);

        true.IsTrue("suppressed pass");
        false.IsTrue("visible failure");

        var text = output.ToString();
        var passCount = scope.Log.PassCount;
        var failureCount = scope.Log.AssertionFailCount;
        text.Contains("[PASS]", StringComparison.Ordinal).IsFalse("passing output is suppressed", new AssertionOptions { FailHard = true });
        text.Contains("Assertion #2: IsTrue", StringComparison.Ordinal).IsTrue("failure numbering includes suppressed pass", new AssertionOptions { FailHard = true });
        passCount.IsEqualTo(1, "pass count includes suppressed output", new AssertionOptions { FailHard = true });
        failureCount.IsEqualTo(1, "failure count", new AssertionOptions { FailHard = true });
    }

    [TestMethod]
    [TestCategory(TestTrait.Exploratory)]
    public void IndividualAssertionOptionsOverrideScopeDefaults()
    {
        var output = new StringWriter(new StringBuilder());
        var scopeOptions = new AssertionOptions { LogPassingAssertions = false };
        using var scope = TestLogs.BeginScope(new TestContextLogWriter(TestContext, output), scopeOptions);

        true.IsTrue("per-call extension", options: new AssertionOptions
        {
            LogPassingAssertions = true,
            LogDetailedPassingAssertions = false
        });
        true.IsTrue("scope suppression");
        42.IsEqualTo(42, "per-call extension", options: new AssertionOptions());

        var text = output.ToString();
        var passCount = scope.Log.PassCount;
        text.Split("[PASS]", StringSplitOptions.None).Length.IsEqualTo(3, "two pass blocks plus one split segment", new AssertionOptions { FailHard = true });
        text.Contains("Assertion #1: IsTrue", StringComparison.Ordinal).IsTrue("first per-call assertion is numbered", new AssertionOptions { FailHard = true });
        text.Contains("Expected: True", StringComparison.Ordinal).IsFalse("per-call detail suppression", new AssertionOptions { FailHard = true });
        text.Contains("Assertion #2", StringComparison.Ordinal).IsFalse("scope pass remains suppressed", new AssertionOptions { FailHard = true });
        text.Contains("Assertion #3: Equals", StringComparison.Ordinal).IsTrue("third assertion keeps its number", new AssertionOptions { FailHard = true });
        text.Contains("Expected: 42", StringComparison.Ordinal).IsTrue("per-call Verify details are enabled", new AssertionOptions { FailHard = true });
        passCount.IsEqualTo(3, "scope records all passing assertions", new AssertionOptions { FailHard = true });
    }

    [TestMethod]
    [TestCategory(TestTrait.Negative)]
    public void FailHardOptionAppliesByDefaultAndCanBeOverriddenPerAssertion()
    {
        var scopeOptions = new AssertionOptions { FailHard = true };
        using var scope = TestLogs.BeginScope(new TestContextLogWriter(TestContext), scopeOptions);

        ((Action)(() => false.IsTrue("scope fail-hard"))).ThrowsExactly<SoftlyException>("scope fail-hard assertion", new AssertionOptions { FailHard = true });
        false.IsTrue("per-assertion soft failure", options: new AssertionOptions { FailHard = false });
        scope.Log.AssertionFailCount.IsEqualTo(2, "both assertion failures are recorded", new AssertionOptions { FailHard = true });
    }

    [TestMethod]
    [TestCategory(TestTrait.Exploratory)]
    public void IgnoreCaseOptionProvidesStringDefaultsAndExplicitOverrides()
    {
        var scopeOptions = new AssertionOptions { IgnoreCase = true };
        using var scope = TestLogs.BeginScope(new TestContextLogWriter(TestContext), scopeOptions);

        "READY".IsEqualTo("ready", "scope ignores case");
        "READY".IsEqualTo("ready", "per-assertion case-sensitive", options: new AssertionOptions { IgnoreCase = false });
        "READY".IsEqualTo("ready", ignoreCase: false, message: "method case-sensitive override");
        "READY".IsEqualTo("ready", "per-assertion ignores case", options: new AssertionOptions { IgnoreCase = true });

        var passCount = scope.Log.PassCount;
        var failureCount = scope.Log.AssertionFailCount;
        passCount.IsEqualTo(2, "case-insensitive assertions pass", new AssertionOptions { FailHard = true });
        failureCount.IsEqualTo(2, "explicit case-sensitive overrides fail", new AssertionOptions { FailHard = true });
    }

    [TestMethod]
    [TestCategory(TestTrait.Negative)]
    public void FailureOutputIncludesAssertionMessageAndReason()
    {
        var output = new StringWriter(new StringBuilder());
        using var scope = TestLogs.BeginScope(new TestContextLogWriter(TestContext, output));

        true.IsTrue("prior assertion");
        false.IsTrue("expected true");

        var text = output.ToString();
        text.Contains("[FAIL]", StringComparison.Ordinal).IsTrue("failure marker is present", new AssertionOptions { FailHard = true });
        text.Contains("Softly", StringComparison.Ordinal).IsFalse("failure output omits redundant prefix", new AssertionOptions { FailHard = true });
        text.Contains("Assertion #2: IsTrue", StringComparison.Ordinal).IsTrue("failure is numbered", new AssertionOptions { FailHard = true });
        text.Contains("Expected: True", StringComparison.Ordinal).IsTrue("expected detail is present", new AssertionOptions { FailHard = true });
        text.Contains("Actual: False", StringComparison.Ordinal).IsTrue("actual detail is present", new AssertionOptions { FailHard = true });
        text.Contains("Details:", StringComparison.Ordinal).IsFalse("no redundant details heading", new AssertionOptions { FailHard = true });
        text.Contains("Expected value to be True", StringComparison.Ordinal).IsFalse("no redundant failure reason", new AssertionOptions { FailHard = true });
        var messageIndex = text.IndexOf("Message: expected true", StringComparison.Ordinal);
        (messageIndex > text.IndexOf("Actual: False", StringComparison.Ordinal)).IsTrue("message follows actual value", new AssertionOptions { FailHard = true });
        ((Action)scope.Log.ThrowIfFailed).ThrowsExactly<SoftlyException>("soft failure is observable", new AssertionOptions { FailHard = true });
    }

    [TestMethod]
    [TestCategory(TestTrait.Exploratory)]
    public void TakingSummaryWritesAggregateCountsToConsole()
    {
        var output = new StringWriter(new StringBuilder());
        using var scope = TestLogs.BeginScope(new TestContextLogWriter(TestContext, output));
        true.IsTrue("pass");
        false.IsTrue("fail");

        Assertions.TakeSummary();

        output.ToString().Contains("[SUMMARY] 1 passed, 1 failed (2 total).", StringComparison.Ordinal).IsTrue("summary output reports aggregate counts", new AssertionOptions { FailHard = true });
    }

    [TestMethod]
    [TestCategory(TestTrait.Exploratory)]
    public void NonAssertionLogEntriesDoNotAffectAssertionSummary()
    {
        using var scope = TestLogs.BeginScope(new TestContextLogWriter(TestContext));
        scope.Log.Info("diagnostic information");
        true.IsTrue("one assertion");

        var summary = Assertions.TakeSummary();

        summary.Total.IsEqualTo(1, "one assertion in summary", new AssertionOptions { FailHard = true });
        scope.Log.InfoCount.IsEqualTo(1, "informational entries do not affect summary", new AssertionOptions { FailHard = true });
    }

    [TestMethod]
    [TestCategory(TestTrait.Negative)]
    public void HardFailureIsCountedBeforeTheExceptionIsThrown()
    {
        using var scope = TestLogs.BeginScope(new TestContextLogWriter(TestContext));

        ((Action)(() => false.IsTrue("hard failure", options: new AssertionOptions { FailHard = true })))
            .ThrowsExactly<SoftlyException>("hard failure is thrown", new AssertionOptions { FailHard = true });

        var summary = Assertions.TakeSummary();
        summary.Failed.IsEqualTo(1, "hard failure is counted", new AssertionOptions { FailHard = true });
    }

    [TestMethod]
    [TestCategory(TestTrait.Exploratory)]
    public void PassingAndFailingExceptionsAssertionsAreCounted()
    {
        using var scope = TestLogs.BeginScope(new TestContextLogWriter(TestContext));
        ((Action)(() => throw new InvalidOperationException())).Throws<InvalidOperationException>("expected exception");
        ((Action)(() => { })).Throws<InvalidOperationException>("missing exception");

        var summary = Assertions.TakeSummary();

        summary.Passed.IsEqualTo(1, "expected exception passes", new AssertionOptions { FailHard = true });
        summary.Failed.IsEqualTo(1, "missing exception fails softly", new AssertionOptions { FailHard = true });
    }

    [TestMethod]
    [TestCategory(TestTrait.Exploratory)]
    public void ExplicitLoggerAssertionsAreIncludedInAmbientSummaryAndConsoleOutput()
    {
        var output = new StringWriter(new StringBuilder());
        using var scope = TestLogs.BeginScope(new TestContextLogWriter(TestContext, output));
        false.IsTrue("ambient extension failure");

        var summary = Assertions.TakeSummary();
        var text = output.ToString();

        summary.Failed.IsEqualTo(1, "ambient failure is summarized", new AssertionOptions { FailHard = true });
        text.Contains("[FAIL]", StringComparison.Ordinal).IsTrue("failure output is present", new AssertionOptions { FailHard = true });
        text.Contains("Assertion #1: IsTrue", StringComparison.Ordinal).IsTrue("failure is numbered", new AssertionOptions { FailHard = true });
        text.Contains("Message: ambient extension failure", StringComparison.Ordinal).IsTrue("extension message is present", new AssertionOptions { FailHard = true });
    }
}
