namespace Softly.MSTest.TestMethods;

[TestClass]
[TestCategory(TestTrait.Unit, TestTrait.DateTimes)]
public sealed class AssertionsDateTimesTests
{
    public TestContext TestContext { get; set; } = null!;

    [TestInitialize]
    public void InitializeSoftly() => Softly.Initialize(TestContext);

    [TestCleanup]
    public void CleanupSoftly() => Softly.Cleanup();

    [TestMethod]
    [TestCategory(TestTrait.Negative)]
    public void DateTimeAssertionsUseInclusiveToleranceAndUtcInstantSemantics()
    {
        var instant = new DateTimeOffset(2026, 12, 13, 12, 0, 0, TimeSpan.Zero);
        instant.IsWithin(instant.ToOffset(TimeSpan.FromHours(-5)), TimeSpan.Zero, "same instant different offset");
        new DateTime(2026, 12, 13, 12, 0, 0).IsBefore(new DateTime(2026, 12, 13, 12, 0, 1), "ordered times");
    }

    [TestMethod]
    [TestCategory(TestTrait.Positive)]
    public void DateTimeEqualityPassesForSameValue()
    {
        var value = new DateTime(2026, 12, 13, 12, 0, 0, DateTimeKind.Utc);
        value.IsEqualTo(value, "same timestamp");
    }

    [TestMethod]
    [TestCategory(TestTrait.Negative)]
    public void DateTimeEqualityFailsForDifferentTicks()
    {
        var actual = new DateTime(2026, 12, 13, 12, 0, 0);
        using var scope = TestLogs.BeginScope(TextWriter.Null);
        actual.IsEqualTo(actual.AddTicks(1), "one tick difference");
        ((Action)scope.Log.ThrowIfFailed).ThrowsExactly<SoftAssertionException>("different ticks fail equality", new AssertionOptions { FailHard = true });
    }

    [TestMethod]
    [TestCategory(TestTrait.Positive)]
    public void IsBeforePassesForEarlierValue()
    {
        new DateTime(2026, 1, 1).IsBefore(new DateTime(2026, 1, 2), "earlier date");
    }

    [TestMethod]
    [TestCategory(TestTrait.Negative)]
    public void IsBeforeFailsForEqualValues()
    {
        var value = new DateTime(2026, 1, 1);
        using var scope = TestLogs.BeginScope(TextWriter.Null);
        value.IsBefore(value, "equal is not before");
        ((Action)scope.Log.ThrowIfFailed).ThrowsExactly<SoftAssertionException>("equal is not before", new AssertionOptions { FailHard = true });
    }

    [TestMethod]
    [TestCategory(TestTrait.Positive)]
    public void IsAfterPassesForLaterValue()
    {
        new DateTime(2026, 1, 2).IsAfter(new DateTime(2026, 1, 1), "later date");
    }

    [TestMethod]
    [TestCategory(TestTrait.Negative)]
    public void IsAfterFailsForEqualValues()
    {
        var value = new DateTime(2026, 1, 1);
        using var scope = TestLogs.BeginScope(TextWriter.Null);
        value.IsAfter(value, "equal is not after");
        ((Action)scope.Log.ThrowIfFailed).ThrowsExactly<SoftAssertionException>("equal is not after", new AssertionOptions { FailHard = true });
    }

    [TestMethod]
    [TestCategory(TestTrait.Positive)]
    public void IsWithinAcceptsExactToleranceBoundary()
    {
        var expected = new DateTime(2026, 1, 1);
        expected.AddSeconds(5).IsWithin(expected, TimeSpan.FromSeconds(5), "inclusive tolerance boundary");
    }

    [TestMethod]
    [TestCategory(TestTrait.Negative)]
    public void IsWithinFailsBeyondTolerance()
    {
        var expected = new DateTime(2026, 1, 1);
        using var scope = TestLogs.BeginScope(TextWriter.Null);
        expected.AddTicks(2).IsWithin(expected, TimeSpan.FromTicks(1), "outside tolerance");
        ((Action)scope.Log.ThrowIfFailed).ThrowsExactly<SoftAssertionException>("outside tolerance fails", new AssertionOptions { FailHard = true });
    }

    [TestMethod]
    [TestCategory(TestTrait.Negative)]
    public void IsWithinRejectsNegativeTolerance()
    {
        var value = new DateTime(2026, 1, 1);
        ((Action)(() => value.IsWithin(value, TimeSpan.FromTicks(-1), "negative tolerance")))
            .ThrowsExactly<ArgumentOutOfRangeException>("negative tolerance", new AssertionOptions { FailHard = true });
    }

    [TestMethod]
    [TestCategory(TestTrait.Negative)]
    public void DateTimeOffsetWithinComparesDifferentInstants()
    {
        var actual = new DateTimeOffset(2026, 1, 1, 12, 0, 0, TimeSpan.Zero);
        var expected = new DateTimeOffset(2026, 1, 1, 12, 1, 0, TimeSpan.Zero);
        using var scope = TestLogs.BeginScope(TextWriter.Null);
        actual.IsWithin(expected, TimeSpan.Zero, "different instants");
        ((Action)scope.Log.ThrowIfFailed).ThrowsExactly<SoftAssertionException>("different instants are outside tolerance", new AssertionOptions { FailHard = true });
    }
}