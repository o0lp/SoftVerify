namespace Softly.MSTest.TestMethods;

[TestClass]
[TestCategory(TestTrait.Unit, TestTrait.Logging)]
public sealed class AssertionSummaryTests
{
    [TestMethod]
    [TestCategory(TestTrait.Positive)]
    public void TakeSummaryReturnsZeroCountsWhenNoAssertionsWereRecorded()
    {
        using var scope = TestLogs.BeginScope(TextWriter.Null);

        var summary = Assertions.TakeSummary();

        Assert.AreEqual(0, summary.Passed);
        Assert.AreEqual(0, summary.Failed);
        Assert.AreEqual(0, summary.Total);
    }

    [TestMethod]
    [TestCategory(TestTrait.Positive)]
    public void TakeSummaryCountsPassingAssertions()
    {
        using var scope = TestLogs.BeginScope(TextWriter.Null);
        Assertions.Verify(true).IsTrue("true assertion");
        Assertions.Verify(5).Equals(5, "equal numbers");

        var summary = Assertions.TakeSummary();

        Assert.AreEqual(2, summary.Passed);
        Assert.AreEqual(0, summary.Failed);
    }

    [TestMethod]
    [TestCategory(TestTrait.Negative)]
    public void TakeSummaryCountsFailedAssertions()
    {
        using var scope = TestLogs.BeginScope(TextWriter.Null);
        Assertions.Verify(false).IsTrue("false assertion");

        var summary = Assertions.TakeSummary();

        Assert.AreEqual(0, summary.Passed);
        Assert.AreEqual(1, summary.Failed);
    }

    [TestMethod]
    [TestCategory(TestTrait.Exploratory)]
    public void TakeSummaryCountsPassingAndFailingAssertionsTogether()
    {
        using var scope = TestLogs.BeginScope(TextWriter.Null);
        Assertions.Verify(true).IsTrue("pass");
        Assertions.Verify(false).IsTrue("fail");
        Assertions.Verify(2).Equals(2, "second pass");

        var summary = Assertions.TakeSummary();

        Assert.AreEqual(2, summary.Passed);
        Assert.AreEqual(1, summary.Failed);
        Assert.AreEqual(3, summary.Total);
    }

    [TestMethod]
    [TestCategory(TestTrait.Exploratory)]
    public void TakingSummaryResetsAssertionCounts()
    {
        using var scope = TestLogs.BeginScope(TextWriter.Null);
        Assertions.Verify(true).IsTrue("first scope assertion");

        var firstSummary = Assertions.TakeSummary();
        var secondSummary = Assertions.TakeSummary();

        Assert.AreEqual(1, firstSummary.Passed);
        Assert.AreEqual(0, secondSummary.Total);
    }

    [TestMethod]
    [TestCategory(TestTrait.Positive)]
    public void PassingAssertionWritesAssertionNumberAndExpectedActualDetails()
    {
        var output = new StringWriter(new StringBuilder());
        using var scope = TestLogs.BeginScope(output);

        Assertions.Verify(42).Equals(42, "expected answer");

        Assert.AreEqual(
            $"[PASS]{Environment.NewLine}Assertion #1: Equals{Environment.NewLine}Expected: 42{Environment.NewLine}Actual: 42{Environment.NewLine}Message: expected answer{Environment.NewLine}{Environment.NewLine}",
            output.ToString());
    }

    [TestMethod]
    [TestCategory(TestTrait.Positive)]
    public void PassingAssertionCanSuppressExpectedActualDetails()
    {
        var output = new StringWriter(new StringBuilder());
        var options = new AssertionOptions { LogDetailedPassingAssertions = false };
        using var scope = TestLogs.BeginScope(output, options);

        Assertions.Verify(42).Equals(42, "expected answer");

        Assert.AreEqual(
            $"[PASS]{Environment.NewLine}Assertion #1: Equals{Environment.NewLine}Message: expected answer{Environment.NewLine}{Environment.NewLine}",
            output.ToString());
        Assert.IsTrue(scope.Log.LogEntries.Single().AdditionalInfo.Contains("Expected: 42", StringComparison.Ordinal));
        Assert.AreEqual(1, scope.Log.PassCount);
    }

    [TestMethod]
    [TestCategory(TestTrait.Exploratory)]
    public void SuppressingPassingAssertionOutputPreservesCountsAndFailureNumbering()
    {
        var output = new StringWriter(new StringBuilder());
        var options = new AssertionOptions { LogPassingAssertions = false };
        using var scope = TestLogs.BeginScope(output, options);

        Assertions.Verify(true).IsTrue("suppressed pass");
        Assertions.Verify(false).IsTrue("visible failure");

        Assert.IsFalse(output.ToString().Contains("[PASS]", StringComparison.Ordinal));
        Assert.IsTrue(output.ToString().Contains("Assertion #2: IsTrue", StringComparison.Ordinal));
        Assert.AreEqual(1, scope.Log.PassCount);
        Assert.AreEqual(1, scope.Log.AssertionFailCount);
    }

    [TestMethod]
    [TestCategory(TestTrait.Exploratory)]
    public void IndividualAssertionOptionsOverrideScopeDefaults()
    {
        var output = new StringWriter(new StringBuilder());
        var scopeOptions = new AssertionOptions { LogPassingAssertions = false };
        using var scope = TestLogs.BeginScope(output, scopeOptions);

        true.IsTrue("per-call extension", options: new AssertionOptions
        {
            LogPassingAssertions = true,
            LogDetailedPassingAssertions = false
        });
        true.IsTrue("scope suppression");
        Assertions.Verify(42, options: new AssertionOptions()).Equals(42, "per-call Verify");

        var text = output.ToString();
        Assert.AreEqual(2, text.Split("[PASS]", StringSplitOptions.None).Length - 1);
        Assert.IsTrue(text.Contains("Assertion #1: IsTrue", StringComparison.Ordinal));
        Assert.IsFalse(text.Contains("Expected: True", StringComparison.Ordinal));
        Assert.IsFalse(text.Contains("Assertion #2", StringComparison.Ordinal));
        Assert.IsTrue(text.Contains("Assertion #3: Equals", StringComparison.Ordinal));
        Assert.IsTrue(text.Contains("Expected: 42", StringComparison.Ordinal));
        Assert.AreEqual(3, scope.Log.PassCount);
    }

    [TestMethod]
    [TestCategory(TestTrait.Negative)]
    public void FailHardOptionAppliesByDefaultAndCanBeOverriddenPerAssertion()
    {
        var scopeOptions = new AssertionOptions { FailHard = true };
        using var scope = TestLogs.BeginScope(TextWriter.Null, scopeOptions);

        Assert.ThrowsExactly<SoftAssertionException>(() => false.IsTrue("scope fail-hard"));
        false.IsTrue("per-assertion soft failure", options: new AssertionOptions { FailHard = false });

        Assert.AreEqual(2, scope.Log.AssertionFailCount);
    }

    [TestMethod]
    [TestCategory(TestTrait.Exploratory)]
    public void IgnoreCaseOptionProvidesStringDefaultsAndExplicitOverrides()
    {
        var scopeOptions = new AssertionOptions { IgnoreCase = true };
        using var scope = TestLogs.BeginScope(TextWriter.Null, scopeOptions);

        "READY".IsEqualTo("ready", "scope ignores case");
        "READY".IsEqualTo("ready", "per-assertion case-sensitive", options: new AssertionOptions { IgnoreCase = false });
        "READY".IsEqualTo("ready", ignoreCase: false, message: "method case-sensitive override");
        "READY".IsEqualTo("ready", "per-assertion ignores case", options: new AssertionOptions { IgnoreCase = true });

        Assert.AreEqual(2, scope.Log.PassCount);
        Assert.AreEqual(2, scope.Log.AssertionFailCount);
    }

    [TestMethod]
    [TestCategory(TestTrait.Negative)]
    public void FailureOutputIncludesAssertionMessageAndReason()
    {
        var output = new StringWriter(new StringBuilder());
        using var scope = TestLogs.BeginScope(output);

        Assertions.Verify(true).IsTrue("prior assertion");
        Assertions.Verify(false).IsTrue("expected true");

        var text = output.ToString();
        Assert.IsTrue(text.Contains("[FAIL]", StringComparison.Ordinal));
        Assert.IsFalse(text.Contains("Softly", StringComparison.Ordinal));
        Assert.IsTrue(text.Contains("Assertion #2: IsTrue", StringComparison.Ordinal));
        Assert.IsTrue(text.Contains("Expected: True", StringComparison.Ordinal));
        Assert.IsTrue(text.Contains("Actual: False", StringComparison.Ordinal));
        Assert.IsFalse(text.Contains("Details:", StringComparison.Ordinal));
        Assert.IsFalse(text.Contains("Expected value to be True", StringComparison.Ordinal));
        var messageIndex = text.IndexOf("Message: expected true", StringComparison.Ordinal);
        Assert.IsTrue(messageIndex > text.IndexOf("Actual: False", StringComparison.Ordinal));
    }

    [TestMethod]
    [TestCategory(TestTrait.Exploratory)]
    public void TakingSummaryWritesAggregateCountsToConsole()
    {
        var output = new StringWriter(new StringBuilder());
        using var scope = TestLogs.BeginScope(output);
        Assertions.Verify(true).IsTrue("pass");
        Assertions.Verify(false).IsTrue("fail");

        Assertions.TakeSummary();

        Assert.IsTrue(output.ToString().Contains("[SUMMARY] 1 passed, 1 failed (2 total).", StringComparison.Ordinal));
    }

    [TestMethod]
    [TestCategory(TestTrait.Exploratory)]
    public void NonAssertionLogEntriesDoNotAffectAssertionSummary()
    {
        using var scope = TestLogs.BeginScope(TextWriter.Null);
        scope.Log.Info("diagnostic information");
        Assertions.Verify(true).IsTrue("one assertion");

        var summary = Assertions.TakeSummary();

        Assert.AreEqual(1, summary.Total);
        Assert.AreEqual(1, scope.Log.InfoCount);
    }

    [TestMethod]
    [TestCategory(TestTrait.Negative)]
    public void HardFailureIsCountedBeforeTheExceptionIsThrown()
    {
        using var scope = TestLogs.BeginScope(TextWriter.Null);

        Assert.ThrowsExactly<SoftAssertionException>(() => Assertions.Verify(false, failHard: true).IsTrue("hard failure"));

        var summary = Assertions.TakeSummary();
        Assert.AreEqual(1, summary.Failed);
    }

    [TestMethod]
    [TestCategory(TestTrait.Exploratory)]
    public void PassingAndFailingExceptionsAssertionsAreCounted()
    {
        using var scope = TestLogs.BeginScope(TextWriter.Null);
        Assertions.Throws<InvalidOperationException>(() => throw new InvalidOperationException(), "expected exception");
        Assertions.Throws<InvalidOperationException>(() => { }, "missing exception");

        var summary = Assertions.TakeSummary();

        Assert.AreEqual(1, summary.Passed);
        Assert.AreEqual(1, summary.Failed);
    }

    [TestMethod]
    [TestCategory(TestTrait.Exploratory)]
    public void ExplicitLoggerAssertionsAreIncludedInAmbientSummaryAndConsoleOutput()
    {
        var output = new StringWriter(new StringBuilder());
        using var scope = TestLogs.BeginScope(output);
        var explicitLog = new BaseLog(output: TextWriter.Null);

        Assertions.Verify(false, explicitLog).IsTrue("explicit logger failure");

        var summary = Assertions.TakeSummary();
        var text = output.ToString();

        Assert.AreEqual(1, summary.Failed);
        Assert.IsTrue(text.Contains("[FAIL]", StringComparison.Ordinal));
        Assert.IsTrue(text.Contains("Assertion #1: IsTrue", StringComparison.Ordinal));
        Assert.IsTrue(text.Contains("Message: explicit logger failure", StringComparison.Ordinal));
    }
}