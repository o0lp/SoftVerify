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

    [TestMethod]
    public void GenericCollectionAssertionsHandleNullOrderingDuplicatesAndPredicates()
    {
        var log = new BaseLog(output: TextWriter.Null);
        var sequence = SoftAssertions.Verify(new[] { 1, 2, 2 }, log);
        sequence.HasCount(3, "count");
        sequence.Contains(2, "contains value");
        sequence.DoesNotContain(3, "missing value");
        sequence.Equals(new[] { 2, 1, 2 }, "same multiset", ignoreOrder: true);
        sequence.AllSatisfy(value => value > 0, "all positive");
        sequence.AnySatisfy(value => value == 1, "contains one");
        sequence.IsNotEmpty("non-empty");
        SoftAssertions.Verify(Array.Empty<int>(), log).AllSatisfy(value => value > 0, "all elements of an empty sequence satisfy the predicate");

        var nullLog = new BaseLog(output: TextWriter.Null);
        SoftAssertions.Verify<int>(null, nullLog).IsEmpty("null is not treated as empty");

        Assert.AreEqual(0, log.FailCount);
        Assert.AreEqual(1, nullLog.FailCount);
    }

    [TestMethod]
    public void NumericAssertionsSupportBoundsAndTolerance()
    {
        var log = new BaseLog(output: TextWriter.Null);
        SoftAssertions.Verify(5, log).IsGreaterThanOrEqualTo(5, "inclusive lower bound");
        SoftAssertions.Verify(5, log).IsInRange(5, 5, "single-value range");
        SoftAssertions.VerifyNumber(12.5m, log).IsCloseTo(12.4m, 0.1m, "decimal tolerance");
        SoftAssertions.VerifyNumber(3L, log).IsLessThan(4L, "long comparison");

        SoftAssertions.VerifyNumber(1.0, log).IsCloseTo(1.1, 0.01, "outside floating tolerance");
        SoftAssertions.VerifyNumber(int.MinValue, log).IsCloseTo(int.MaxValue, 1, "integer difference does not overflow");
        SoftAssertions.VerifyNumber(double.PositiveInfinity, log).IsCloseTo(double.NegativeInfinity, double.PositiveInfinity, "opposite infinities are not close");

        Assert.AreEqual(3, log.FailCount);
    }

    [TestMethod]
    public void StringAssertionsCoverPrefixesSuffixesRegexAndWhitespace()
    {
        var log = new BaseLog(output: TextWriter.Null);
        var assertion = SoftAssertions.Verify("Order-123.json", log);
        assertion.StartsWith("order-", "prefix ignoring case", ignoreCase: true);
        assertion.EndsWith(".json", "suffix");
        assertion.Matches(@"^Order-\d+\.json$", "pattern");
        assertion.IsNotNullOrWhiteSpace("has content");
        assertion.DoesNotContain("secret", "does not expose secret");

        SoftAssertions.Verify(" \t", log).IsNullOrWhiteSpace("whitespace only");

        Assert.AreEqual(0, log.FailCount);
    }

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

    [TestMethod]
    public void DateTimeAssertionsUseInclusiveToleranceAndUtcInstantSemantics()
    {
        var log = new BaseLog(output: TextWriter.Null);
        var instant = new DateTimeOffset(2026, 12, 13, 12, 0, 0, TimeSpan.Zero);
        SoftAssertions.Verify(instant, log).IsWithin(instant.ToOffset(TimeSpan.FromHours(-5)), TimeSpan.Zero, "same instant different offset");
        SoftAssertions.Verify(new DateTime(2026, 12, 13, 12, 0, 0), log)
            .IsBefore(new DateTime(2026, 12, 13, 12, 0, 1), "ordered times");

        Assert.AreEqual(0, log.FailCount);
    }

    [TestMethod]
    public void EnumAssertionsDetectUndefinedUnderlyingValues()
    {
        var log = new BaseLog(output: TextWriter.Null);
        SoftAssertions.VerifyEnum(DayOfWeek.Monday, log).IsDefined("defined enum value");
        SoftAssertions.VerifyEnum((DayOfWeek)99, log).IsNotDefined("undefined enum value");
        SoftAssertions.VerifyEnum((DayOfWeek)99, log).IsDefined("undefined enum fails");

        Assert.AreEqual(1, log.FailCount);
    }

    [TestMethod]
    public void ObjectAssertionsCoverTypeNullAndReferenceIdentity()
    {
        var instance = new List<int> { 1 };
        var log = new BaseLog(output: TextWriter.Null);
        var assertions = SoftAssertions.Verify((object)instance, log);
        assertions.IsNotNull("not null");
        assertions.IsInstanceOf<IReadOnlyList<int>>("implements read-only list");
        assertions.AreSame(instance, "same reference");
        assertions.AreNotSame(new List<int> { 1 }, "distinct reference");

        SoftAssertions.Verify((object?)null, log).IsNotInstanceOf<string>("null is not an instance");

        Assert.AreEqual(0, log.FailCount);
    }

    [TestMethod]
    public void HttpStatusAssertionsCoverStatusClassesAndInclusiveRanges()
    {
        var log = new BaseLog(output: TextWriter.Null);
        SoftAssertions.Verify(System.Net.HttpStatusCode.Created, log).IsSuccess("created is success");
        SoftAssertions.Verify(System.Net.HttpStatusCode.MovedPermanently, log).IsRedirection("moved is redirect");
        SoftAssertions.Verify(System.Net.HttpStatusCode.BadRequest, log).IsClientError("bad request is client error");
        SoftAssertions.Verify(System.Net.HttpStatusCode.InternalServerError, log).IsServerError("500 is server error");
        SoftAssertions.Verify(System.Net.HttpStatusCode.Accepted, log).IsInRange(
            System.Net.HttpStatusCode.OK, System.Net.HttpStatusCode.NoContent, "inclusive status range");

        Assert.AreEqual(0, log.FailCount);
    }
}
