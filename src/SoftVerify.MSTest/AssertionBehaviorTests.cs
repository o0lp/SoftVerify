using SoftVerify.Exceptions;
using SoftVerify.Logging;
using SoftAssertions = SoftVerify.Assertions.Assertions;

namespace SoftVerify.MSTest;

[TestClass]
public sealed class AssertionBehaviorTests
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

    [TestMethod]
    public void EmptyNestedCollectionsAreEqual()
    {
        var log = new BaseLog(output: TextWriter.Null);
        SoftAssertions.Verify(new List<List<string>>(), log).Equals([], "both empty");

        log.ThrowIfFailed();
        Assert.AreEqual(0, log.FailCount);
    }

    [TestMethod]
    public void NestedCollectionDimensionMismatchFails()
    {
        var log = new BaseLog(output: TextWriter.Null);
        SoftAssertions.Verify(new List<List<string>> { new() { "same" } }, log)
            .Equals(new List<List<string>> { new() { "same", "extra" } }, "different cell count");

        Assert.AreEqual(1, log.FailCount);
        Assert.ThrowsExactly<SoftAssertionException>(log.ThrowIfFailed);
    }

    [TestMethod]
    public void ContainsChecksOnlyWhetherActualContainsExpected()
    {
        var passingLog = new BaseLog(output: TextWriter.Null);
        SoftAssertions.Verify("prefix actual suffix", passingLog).Contains("actual", "substring");
        passingLog.ThrowIfFailed();

        var failingLog = new BaseLog(output: TextWriter.Null);
        SoftAssertions.Verify("actual", failingLog).Contains("prefix actual suffix", "reverse substring");

        Assert.AreEqual(1, failingLog.FailCount);
    }

    [TestMethod]
    public void StringEqualityIsOrdinalAndDoesNotTrimWhitespace()
    {
        var caseInsensitiveLog = new BaseLog(output: TextWriter.Null);
        SoftAssertions.Verify("Value", caseInsensitiveLog).Equals("value", "ignore case", ignoreCase: true);
        caseInsensitiveLog.ThrowIfFailed();

        var whitespaceLog = new BaseLog(output: TextWriter.Null);
        SoftAssertions.Verify(" Value ", whitespaceLog).Equals("Value", "preserve whitespace");

        Assert.AreEqual(1, whitespaceLog.FailCount);

        var emptyCheckLog = new BaseLog(output: TextWriter.Null);
        SoftAssertions.Verify((string?)null, emptyCheckLog).IsNullOrEmpty("null is empty");
        SoftAssertions.Verify(string.Empty, emptyCheckLog).IsNullOrEmpty("empty is empty");
        SoftAssertions.Verify(" ", emptyCheckLog).IsNotNullOrEmpty("whitespace is not empty");
        emptyCheckLog.ThrowIfFailed();

        var nullFailureLog = new BaseLog(output: TextWriter.Null);
        SoftAssertions.Verify((string?)null, nullFailureLog).IsNotNullOrEmpty("null is not non-empty");
        Assert.AreEqual(1, nullFailureLog.FailCount);
    }

    [TestMethod]
    public void ListEqualityPreservesWhitespaceAndDuplicateCounts()
    {
        var log = new BaseLog(output: TextWriter.Null);
        SoftAssertions.Verify(new List<string> { " value " }, log)
            .Equals(new List<string> { "value" }, "preserve list whitespace");
        SoftAssertions.Verify(new List<string> { "same", "same" }, log)
            .Equals(new List<string> { "same" }, "preserve duplicate count");

        Assert.AreEqual(2, log.FailCount);
    }

    [TestMethod]
    public void ObjectEqualityIsStructuralAndCaseSensitiveForValues()
    {
        var equivalentLog = new BaseLog(output: TextWriter.Null);
        var actual = new Dictionary<string, object?> { ["name"] = "Value", ["count"] = 2 };
        var expected = new Dictionary<string, object?> { ["count"] = 2, ["name"] = "Value" };
        SoftAssertions.Verify(actual, equivalentLog).Equals(expected, "same properties in different order");
        equivalentLog.ThrowIfFailed();

        var differentLog = new BaseLog(output: TextWriter.Null);
        SoftAssertions.Verify(actual, differentLog).Equals(
            new Dictionary<string, object?> { ["name"] = "value", ["count"] = 2 },
            "different string casing");

        Assert.AreEqual(1, differentLog.FailCount);

        var nullLog = new BaseLog(output: TextWriter.Null);
        SoftAssertions.Verify((object?)null, nullLog).Equals(null, "null object values");
        nullLog.ThrowIfFailed();
    }

    [TestMethod]
    public void LogEntriesRemainConsistentDuringConcurrentWrites()
    {
        var log = new BaseLog(output: TextWriter.Null);

        Parallel.For(0, 500, index => log.Info(index.ToString()));

        Assert.AreEqual(500, log.Count);
    }
}
