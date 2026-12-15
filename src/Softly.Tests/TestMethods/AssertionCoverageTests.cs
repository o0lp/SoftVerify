namespace Softly.Tests.TestMethods;

[TestClass]
[TestCategory(TestTrait.Unit, TestTrait.Logging)]
public sealed class AssertionCoverageTests
{
    [TestMethod]
    [TestCategory(TestTrait.Positive)]
    public void ListEqualityPassesWithSortingAndReportsIndexedDifferences()
    {
        using var scope = TestLogs.BeginScope(TextWriter.Null);

        Assertions.Verify(["b", "a"], scope.Log).Equals(["a", "b"], "sorted lists match", sortLists: true);
        Assertions.Verify(["a", "x"], scope.Log).Equals(["a", "b", "c"], "lists differ");

        Assert.AreEqual(1, scope.Log.PassCount);
        Assert.AreEqual(1, scope.Log.AssertionFailCount);
        var details = scope.Log.LogEntries.Single(entry => entry.LogLevel == LogLevel.Fail).AdditionalInfo;
        StringAssert.Contains(details, "[1]: expected 'b', actual 'x'");
        StringAssert.Contains(details, "[2]: expected 'c', actual <missing>");
        var verify = Assertions.Verify(["a"], scope.Log);
        Assert.AreEqual(1, verify.Actual.Count);
        Assert.AreEqual(0, verify.Expected.Count);
    }

    [TestMethod]
    [TestCategory(TestTrait.Positive)]
    public void IntegerAssertionsPassWhenRequirementsAreMet()
    {
        using var scope = TestLogs.BeginScope(TextWriter.Null);
        var verify = Assertions.Verify(5, scope.Log);

        verify.Equals(5, "equal");
        verify.DoesNotEqual(6, "not equal");
        verify.IsGreaterThan(4, "greater");
        verify.IsGreaterThanOrEqualTo(5, "greater or equal");
        verify.IsLessThan(6, "less");
        verify.IsLessThanOrEqualTo(5, "less or equal");
        verify.IsInRange(1, 5, "in range");
        verify.IsCloseTo(7, 2, "close");

        Assert.AreEqual(8, scope.Log.PassCount);
        Assert.AreEqual(0, scope.Log.FailCount);
        Assert.AreEqual(5, verify.Actual);
        Assert.AreEqual(7, verify.Expected);
    }

    [TestMethod]
    [TestCategory(TestTrait.Negative)]
    public void IntegerAssertionsRecordFailuresAndValidateArguments()
    {
        using var scope = TestLogs.BeginScope(TextWriter.Null);
        var verify = Assertions.Verify(5, scope.Log);

        verify.Equals(6, "equal");
        verify.DoesNotEqual(5, "not equal");
        verify.IsGreaterThan(5, "greater");
        verify.IsGreaterThanOrEqualTo(6, "greater or equal");
        verify.IsLessThan(5, "less");
        verify.IsLessThanOrEqualTo(4, "less or equal");
        verify.IsInRange(6, 9, "in range");
        verify.IsCloseTo(9, 1, "close");

        Assert.AreEqual(8, scope.Log.AssertionFailCount);
        Assert.ThrowsExactly<ArgumentException>(() => verify.IsInRange(9, 1, "bad range"));
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => verify.IsCloseTo(1, -1, "bad tolerance"));
        Assert.ThrowsExactly<SoftlyException>(scope.Log.ThrowIfFailed);
    }

    [TestMethod]
    [TestCategory(TestTrait.Negative)]
    public void ObjectEqualityReportsNestedObjectAndArrayDifferences()
    {
        using var scope = TestLogs.BeginScope(TextWriter.Null);
        var expected = new { Name = "a", Items = new[] { 1, 2, 3 }, Extra = true };
        var actual = new { Name = "a", Items = new[] { 1, 9 }, Missing = 1 };

        Assertions.Verify(actual, scope.Log).Equals(expected, "nested differences");

        var details = scope.Log.LogEntries.Single(entry => entry.LogLevel == LogLevel.Fail).AdditionalInfo;
        StringAssert.Contains(details, "Items[1]");
        StringAssert.Contains(details, "Items[2]");
    }

    [TestMethod]
    [TestCategory(TestTrait.Positive)]
    public void ExtensionMessageDefaultsToTheActualExpression()
    {
        using var scope = TestLogs.BeginScope(TextWriter.Null);
        var statusText = "ready";

        statusText.IsEqualTo("ready");
        statusText.IsEqualTo("READY", ignoreCase: true);

        Assert.AreEqual(2, scope.Log.PassCount);
        Assert.IsTrue(scope.Log.LogEntries.All(entry => entry.Message == "statusText"));
    }
}
