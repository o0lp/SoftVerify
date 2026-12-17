namespace Softly.Tests.TestMethods;

[TestClass]
[TestCategory(TestTrait.Unit, TestTrait.Numbers)]
public sealed class AssertionsNumbersTests
{
    public TestContext TestContext { get; set; } = null!;

    [TestInitialize]
    public void InitializeSoftly() => SoftlyMSTestLifecycle.Initialize(TestContext);

    [TestCleanup]
    public void CleanupSoftly() => SoftlyMSTestLifecycle.Cleanup();

    [TestMethod]
    [TestCategory(TestTrait.Exploratory)]
    public void NumericAssertionsSupportBoundsAndTolerance()
    {
        5.IsGreaterThanOrEqualTo(5, "inclusive lower bound");
        5.IsInRange(5, 5, "single-value range");
        12.5m.IsCloseTo(12.4m, 0.1m, "decimal tolerance");
        3L.IsLessThan(4L, "long comparison");

        using var failures = TestLogs.BeginScope(new TestContextLogWriter(TestContext));
        1.0.IsCloseTo(1.1, 0.01, "outside floating tolerance");
        int.MinValue.IsCloseTo(int.MaxValue, 1, "integer difference does not overflow");
        double.PositiveInfinity.IsCloseTo(double.NegativeInfinity, double.PositiveInfinity, "opposite infinities are not close");
        ((Action)failures.Log.ThrowIfFailed).ThrowsExactly<SoftlyException>("three failures are aggregated", new AssertionOptions { FailHard = true });
    }

    [TestMethod]
    [TestCategory(TestTrait.Positive)]
    public void IntegerEqualityAndInequalityUseExpectedValue()
    {
        7.IsEqualTo(7, "equal integers");
        7.IsNotEqualTo(8, "different integers");
    }

    [TestMethod]
    [TestCategory(TestTrait.Positive)]
    public void IntegerComparisonsSupportStrictBounds()
    {
        8.IsGreaterThan(7, "greater than");
        7.IsLessThan(8, "less than");
        7.IsLessThanOrEqualTo(7, "less than or equal to");
    }

    [TestMethod]
    [TestCategory(TestTrait.Exploratory)]
    public void GenericNumericAssertionsCoverComparisonsAndNumericTypes()
    {
        5.5m.IsEqualTo(5.5m, "decimal equality");
        5.5m.IsNotEqualTo(5m, "decimal inequality");
        5.5m.IsGreaterThan(5m, "decimal greater than");
        5.5m.IsGreaterThanOrEqualTo(5.5m, "decimal inclusive greater than");
        5.5m.IsLessThan(6m, "decimal less than");
        5.5m.IsLessThanOrEqualTo(5.5m, "decimal inclusive less than");
        5.5m.IsInRange(5m, 6m, "decimal range");
        1.0f.IsCloseTo(1.05f, 0.1f, "float tolerance");
#if !SOFTLY_NETSTANDARD
        ((Half)1.0).IsCloseTo((Half)1.05, (Half)0.1, "half tolerance");
#endif
    }

    [TestMethod]
    public void FloatToleranceUsesFloatArithmeticAtBoundary()
    {
        1f.IsCloseTo(0.1f, 0.9f, "rounded float difference");
        float.PositiveInfinity.IsCloseTo(float.PositiveInfinity, 0f, "same infinity");
        using var failures = TestLogs.BeginScope(new TestContextLogWriter(TestContext));
        1f.IsCloseTo(0.1f, 0.89f, "outside float tolerance");
        float.NaN.IsCloseTo(0f, 1f, "NaN is not close");
        float.PositiveInfinity.IsCloseTo(float.NegativeInfinity, float.PositiveInfinity, "opposite infinities are not close");
        Assert.AreEqual(3, failures.Log.AssertionFailCount);
        Assert.ThrowsExactly<SoftlyException>(failures.Log.ThrowIfFailed);
    }

    [TestMethod]
    [TestCategory(TestTrait.Negative)]
    public void GenericNumericAssertionsRejectInvalidRangesAndHandleOverflow()
    {
        ((Action)(() => 1m.IsInRange(2m, 1m, "reversed decimal range")))
            .ThrowsExactly<ArgumentException>("reversed decimal range", new AssertionOptions { FailHard = true });
        ((Action)(() => 1m.IsCloseTo(1m, -1m, "negative decimal tolerance")))
            .ThrowsExactly<ArgumentOutOfRangeException>("negative decimal tolerance", new AssertionOptions { FailHard = true });

        using var failures = TestLogs.BeginScope(new TestContextLogWriter(TestContext));
        decimal.MaxValue.IsCloseTo(decimal.MinValue, 0m, "decimal subtraction overflow");
        ((Action)failures.Log.ThrowIfFailed).ThrowsExactly<SoftlyException>("overflow difference fails tolerance", new AssertionOptions { FailHard = true });
    }

    [TestMethod]
    [TestCategory(TestTrait.Negative)]
    public void IntegerEqualityFailsForDifferentValues()
    {
        using var failures = TestLogs.BeginScope(new TestContextLogWriter(TestContext));
        7.IsEqualTo(8, "unequal integers");
        ((Action)failures.Log.ThrowIfFailed).ThrowsExactly<SoftlyException>("unequal integers fail", new AssertionOptions { FailHard = true });
    }

    [TestMethod]
    [TestCategory(TestTrait.Negative)]
    public void IntegerInequalityFailsForEqualValues()
    {
        using var failures = TestLogs.BeginScope(new TestContextLogWriter(TestContext));
        7.IsNotEqualTo(7, "equal integers");
        ((Action)failures.Log.ThrowIfFailed).ThrowsExactly<SoftlyException>("equal integers fail inequality", new AssertionOptions { FailHard = true });
    }

    [TestMethod]
    [TestCategory(TestTrait.Negative)]
    public void IntegerComparisonFailsAtStrictBoundary()
    {
        using var failures = TestLogs.BeginScope(new TestContextLogWriter(TestContext));
        5.IsGreaterThan(5, "not strictly greater");
        5.IsLessThan(5, "not strictly less");
        ((Action)failures.Log.ThrowIfFailed).ThrowsExactly<SoftlyException>("strict boundary failures are aggregated", new AssertionOptions { FailHard = true });
    }

    [TestMethod]
    [TestCategory(TestTrait.Positive)]
    public void IntegerInclusiveRangeAcceptsBothEndpoints()
    {
        1.IsInRange(1, 3, "minimum endpoint");
        3.IsInRange(1, 3, "maximum endpoint");
    }

    [TestMethod]
    [TestCategory(TestTrait.Exploratory)]
    public void IntegerRangeRejectsReversedBounds()
    {
        ((Action)(() => 2.IsInRange(3, 1, "reversed range")))
            .ThrowsExactly<ArgumentException>("reversed range", new AssertionOptions { FailHard = true });
    }

    [TestMethod]
    [TestCategory(TestTrait.Negative)]
    public void IntegerToleranceRejectsNegativeTolerance()
    {
        ((Action)(() => 2.IsCloseTo(2, -1, "negative tolerance")))
            .ThrowsExactly<ArgumentOutOfRangeException>("negative tolerance", new AssertionOptions { FailHard = true });
    }

    [TestMethod]
    [TestCategory(TestTrait.Exploratory)]
    public void IntegerToleranceHandlesExtremeDifferenceWithoutOverflow()
    {
        using var failures = TestLogs.BeginScope(new TestContextLogWriter(TestContext));
        int.MinValue.IsCloseTo(int.MaxValue, int.MaxValue, "difference exceeds signed int range");
        ((Action)failures.Log.ThrowIfFailed).ThrowsExactly<SoftlyException>("large difference is not within tolerance", new AssertionOptions { FailHard = true });
    }
}
