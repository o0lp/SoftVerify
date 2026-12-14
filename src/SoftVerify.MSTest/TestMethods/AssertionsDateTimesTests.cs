namespace SoftVerify.MSTest.TestMethods;

[TestClass]
[TestCategory(TestTrait.Unit, TestTrait.DateTimes)]
public sealed class AssertionsDateTimesTests : BaseTest
{
    [TestMethod]
    [TestCategory(TestTrait.Negative)]
    public void DateTimeAssertionsUseInclusiveToleranceAndUtcInstantSemantics()
    {
        var log = new BaseLog(output: TextWriter.Null);
        var instant = new DateTimeOffset(2026, 12, 13, 12, 0, 0, TimeSpan.Zero);
        Assertions.Verify(instant, log).IsWithin(instant.ToOffset(TimeSpan.FromHours(-5)), TimeSpan.Zero, "same instant different offset");
        Assertions.Verify(new DateTime(2026, 12, 13, 12, 0, 0), log)
            .IsBefore(new DateTime(2026, 12, 13, 12, 0, 1), "ordered times");

        Assert.AreEqual(0, log.FailCount);
    }

    [TestMethod]
    [TestCategory(TestTrait.Positive)]
    public void DateTimeEqualityPassesForSameValue()
    {
        var value = new DateTime(2026, 12, 13, 12, 0, 0, DateTimeKind.Utc);
        var log = new BaseLog(output: TextWriter.Null);

        Assertions.Verify(value, log).Equals(value, "same timestamp");

        Assert.AreEqual(0, log.FailCount);
    }

    [TestMethod]
    [TestCategory(TestTrait.Negative)]
    public void DateTimeEqualityFailsForDifferentTicks()
    {
        var actual = new DateTime(2026, 12, 13, 12, 0, 0);
        var log = new BaseLog(output: TextWriter.Null);

        Assertions.Verify(actual, log).Equals(actual.AddTicks(1), "one tick difference");

        Assert.AreEqual(1, log.FailCount);
    }

    [TestMethod]
    [TestCategory(TestTrait.Positive)]
    public void IsBeforePassesForEarlierValue()
    {
        var log = new BaseLog(output: TextWriter.Null);

        Assertions.Verify(new DateTime(2026, 1, 1), log).IsBefore(new DateTime(2026, 1, 2), "earlier date");

        Assert.AreEqual(0, log.FailCount);
    }

    [TestMethod]
    [TestCategory(TestTrait.Negative)]
    public void IsBeforeFailsForEqualValues()
    {
        var value = new DateTime(2026, 1, 1);
        var log = new BaseLog(output: TextWriter.Null);

        Assertions.Verify(value, log).IsBefore(value, "equal is not before");

        Assert.AreEqual(1, log.FailCount);
    }

    [TestMethod]
    [TestCategory(TestTrait.Positive)]
    public void IsAfterPassesForLaterValue()
    {
        var log = new BaseLog(output: TextWriter.Null);

        Assertions.Verify(new DateTime(2026, 1, 2), log).IsAfter(new DateTime(2026, 1, 1), "later date");

        Assert.AreEqual(0, log.FailCount);
    }

    [TestMethod]
    [TestCategory(TestTrait.Negative)]
    public void IsAfterFailsForEqualValues()
    {
        var value = new DateTime(2026, 1, 1);
        var log = new BaseLog(output: TextWriter.Null);

        Assertions.Verify(value, log).IsAfter(value, "equal is not after");

        Assert.AreEqual(1, log.FailCount);
    }

    [TestMethod]
    [TestCategory(TestTrait.Positive)]
    public void IsWithinAcceptsExactToleranceBoundary()
    {
        var expected = new DateTime(2026, 1, 1);
        var log = new BaseLog(output: TextWriter.Null);

        Assertions.Verify(expected.AddSeconds(5), log).IsWithin(expected, TimeSpan.FromSeconds(5), "inclusive tolerance boundary");

        Assert.AreEqual(0, log.FailCount);
    }

    [TestMethod]
    [TestCategory(TestTrait.Negative)]
    public void IsWithinFailsBeyondTolerance()
    {
        var expected = new DateTime(2026, 1, 1);
        var log = new BaseLog(output: TextWriter.Null);

        Assertions.Verify(expected.AddTicks(2), log).IsWithin(expected, TimeSpan.FromTicks(1), "outside tolerance");

        Assert.AreEqual(1, log.FailCount);
    }

    [TestMethod]
    [TestCategory(TestTrait.Negative)]
    public void IsWithinRejectsNegativeTolerance()
    {
        var value = new DateTime(2026, 1, 1);
        var assertion = Assertions.Verify(value, new BaseLog(output: TextWriter.Null));

        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => assertion.IsWithin(value, TimeSpan.FromTicks(-1), "negative tolerance"));
    }

    [TestMethod]
    [TestCategory(TestTrait.Negative)]
    public void DateTimeOffsetWithinComparesDifferentInstants()
    {
        var actual = new DateTimeOffset(2026, 1, 1, 12, 0, 0, TimeSpan.Zero);
        var expected = new DateTimeOffset(2026, 1, 1, 12, 1, 0, TimeSpan.Zero);
        var log = new BaseLog(output: TextWriter.Null);

        Assertions.Verify(actual, log).IsWithin(expected, TimeSpan.Zero, "different instants");

        Assert.AreEqual(1, log.FailCount);
    }
}