using System.Text;

namespace SoftVerify.MSTest.TestMethods;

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
        Verify(true).IsTrue("true assertion");
        Verify(5).Equals(5, "equal numbers");

        var summary = Assertions.TakeSummary();

        Assert.AreEqual(2, summary.Passed);
        Assert.AreEqual(0, summary.Failed);
    }

    [TestMethod]
    [TestCategory(TestTrait.Negative)]
    public void TakeSummaryCountsFailedAssertions()
    {
        using var scope = TestLogs.BeginScope(TextWriter.Null);
        Verify(false).IsTrue("false assertion");

        var summary = Assertions.TakeSummary();

        Assert.AreEqual(0, summary.Passed);
        Assert.AreEqual(1, summary.Failed);
    }

    [TestMethod]
    [TestCategory(TestTrait.Exploratory)]
    public void TakeSummaryCountsPassingAndFailingAssertionsTogether()
    {
        using var scope = TestLogs.BeginScope(TextWriter.Null);
        Verify(true).IsTrue("pass");
        Verify(false).IsTrue("fail");
        Verify(2).Equals(2, "second pass");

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
        Verify(true).IsTrue("first scope assertion");

        var firstSummary = Assertions.TakeSummary();
        var secondSummary = Assertions.TakeSummary();

        Assert.AreEqual(1, firstSummary.Passed);
        Assert.AreEqual(0, secondSummary.Total);
    }

    [TestMethod]
    [TestCategory(TestTrait.Positive)]
    public void AssertionDetailsAreWrittenToConfiguredConsoleWriter()
    {
        var output = new StringWriter(new StringBuilder());
        using var scope = TestLogs.BeginScope(output);

        Verify(42).Equals(42, "expected answer");

        Assert.IsTrue(output.ToString().Contains("[SoftVerify PASS]", StringComparison.Ordinal));
        Assert.IsTrue(output.ToString().Contains("expected answer", StringComparison.Ordinal));
    }

    [TestMethod]
    [TestCategory(TestTrait.Negative)]
    public void FailureOutputIncludesAssertionMessageAndReason()
    {
        var output = new StringWriter(new StringBuilder());
        using var scope = TestLogs.BeginScope(output);

        Verify(false).IsTrue("expected true");

        var text = output.ToString();
        Assert.IsTrue(text.Contains("[SoftVerify FAIL]", StringComparison.Ordinal));
        Assert.IsTrue(text.Contains("expected true", StringComparison.Ordinal));
        Assert.IsTrue(text.Contains("Expected value to be True", StringComparison.Ordinal));
    }

    [TestMethod]
    [TestCategory(TestTrait.Exploratory)]
    public void TakingSummaryWritesAggregateCountsToConsole()
    {
        var output = new StringWriter(new StringBuilder());
        using var scope = TestLogs.BeginScope(output);
        Verify(true).IsTrue("pass");
        Verify(false).IsTrue("fail");

        Assertions.TakeSummary();

        Assert.IsTrue(output.ToString().Contains("[SoftVerify SUMMARY] 1 passed, 1 failed (2 total).", StringComparison.Ordinal));
    }

    [TestMethod]
    [TestCategory(TestTrait.Exploratory)]
    public void NonAssertionLogEntriesDoNotAffectAssertionSummary()
    {
        using var scope = TestLogs.BeginScope(TextWriter.Null);
        scope.Log.Info("diagnostic information");
        Verify(true).IsTrue("one assertion");

        var summary = Assertions.TakeSummary();

        Assert.AreEqual(1, summary.Total);
        Assert.AreEqual(1, scope.Log.InfoCount);
    }

    [TestMethod]
    [TestCategory(TestTrait.Negative)]
    public void HardFailureIsCountedBeforeTheExceptionIsThrown()
    {
        using var scope = TestLogs.BeginScope(TextWriter.Null);

        Assert.ThrowsExactly<SoftAssertionException>(() => Verify(false, failHard: true).IsTrue("hard failure"));

        var summary = Assertions.TakeSummary();
        Assert.AreEqual(1, summary.Failed);
    }

    [TestMethod]
    [TestCategory(TestTrait.Exploratory)]
    public void PassingAndFailingExceptionsAssertionsAreCounted()
    {
        using var scope = TestLogs.BeginScope(TextWriter.Null);
        Throws<InvalidOperationException>(() => throw new InvalidOperationException(), "expected exception");
        Throws<InvalidOperationException>(() => { }, "missing exception");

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

        Verify(false, explicitLog).IsTrue("explicit logger failure");

        var summary = Assertions.TakeSummary();

        Assert.AreEqual(1, summary.Failed);
        Assert.IsTrue(output.ToString().Contains("[SoftVerify FAIL] explicit logger failure", StringComparison.Ordinal));
    }
}