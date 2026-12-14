namespace SoftVerify.MSTest.TestMethods;

[TestClass]
[TestCategory(TestTrait.Unit, TestTrait.Numbers)]
public sealed class AssertionsNumbersTests : BaseTest
{
    [TestMethod]
    [TestCategory(TestTrait.Exploratory)]
    public void NumericAssertionsSupportBoundsAndTolerance()
    {
        var log = new BaseLog(output: TextWriter.Null);
        Assertions.Verify(5, log).IsGreaterThanOrEqualTo(5, "inclusive lower bound");
        Assertions.Verify(5, log).IsInRange(5, 5, "single-value range");
        Assertions.Verify(12.5m, log).IsCloseTo(12.4m, 0.1m, "decimal tolerance");
        Assertions.Verify(3L, log).IsLessThan(4L, "long comparison");

        Assertions.Verify(1.0, log).IsCloseTo(1.1, 0.01, "outside floating tolerance");
        Assertions.Verify(int.MinValue, log).IsCloseTo(int.MaxValue, 1, "integer difference does not overflow");
        Assertions.Verify(double.PositiveInfinity, log).IsCloseTo(double.NegativeInfinity, double.PositiveInfinity, "opposite infinities are not close");

        Assert.AreEqual(3, log.FailCount);
    }

    [TestMethod]
    [TestCategory(TestTrait.Positive)]
    public void IntegerEqualityAndInequalityUseExpectedValue()
    {
        var log = new BaseLog(output: TextWriter.Null);

        Assertions.Verify(7, log).Equals(7, "equal integers");
        Assertions.Verify(7, log).DoesNotEqual(8, "different integers");

        Assert.AreEqual(0, log.FailCount);
    }

    [TestMethod]
    [TestCategory(TestTrait.Positive)]
    public void IntegerComparisonsSupportStrictBounds()
    {
        var log = new BaseLog(output: TextWriter.Null);

        Assertions.Verify(8, log).IsGreaterThan(7, "greater than");
        Assertions.Verify(7, log).IsLessThan(8, "less than");
        Assertions.Verify(7, log).IsLessThanOrEqualTo(7, "less than or equal to");

        Assert.AreEqual(0, log.FailCount);
    }

    [TestMethod]
    [TestCategory(TestTrait.Exploratory)]
    public void GenericNumericAssertionsCoverComparisonsAndNumericTypes()
    {
        var log = new BaseLog(output: TextWriter.Null);
        var assertions = Assertions.Verify(5.5m, log);
        assertions.Equals(5.5m, "decimal equality");
        assertions.DoesNotEqual(5m, "decimal inequality");
        assertions.IsGreaterThan(5m, "decimal greater than");
        assertions.IsGreaterThanOrEqualTo(5.5m, "decimal inclusive greater than");
        assertions.IsLessThan(6m, "decimal less than");
        assertions.IsLessThanOrEqualTo(5.5m, "decimal inclusive less than");
        assertions.IsInRange(5m, 6m, "decimal range");
        Assertions.Verify(1.0f, log).IsCloseTo(1.05f, 0.1f, "float tolerance");
        Assertions.Verify((Half)1.0, log).IsCloseTo((Half)1.05, (Half)0.1, "half tolerance");

        Assert.AreEqual(0, log.FailCount);
    }

    [TestMethod]
    [TestCategory(TestTrait.Negative)]
    public void GenericNumericAssertionsRejectInvalidRangesAndHandleOverflow()
    {
        var log = new BaseLog(output: TextWriter.Null);
        var assertion = Assertions.Verify(1m, log);

        Assert.ThrowsExactly<ArgumentException>(() => assertion.IsInRange(2m, 1m, "reversed decimal range"));
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => assertion.IsCloseTo(1m, -1m, "negative decimal tolerance"));

        Assertions.Verify(decimal.MaxValue, log).IsCloseTo(decimal.MinValue, 0m, "decimal subtraction overflow");

        Assert.AreEqual(1, log.FailCount);
    }

    [TestMethod]
    [TestCategory(TestTrait.Negative)]
    public void IntegerEqualityFailsForDifferentValues()
    {
        var log = new BaseLog(output: TextWriter.Null);

        Assertions.Verify(7, log).Equals(8, "unequal integers");

        Assert.AreEqual(1, log.FailCount);
    }

    [TestMethod]
    [TestCategory(TestTrait.Negative)]
    public void IntegerInequalityFailsForEqualValues()
    {
        var log = new BaseLog(output: TextWriter.Null);

        Assertions.Verify(7, log).DoesNotEqual(7, "equal integers");

        Assert.AreEqual(1, log.FailCount);
    }

    [TestMethod]
    [TestCategory(TestTrait.Negative)]
    public void IntegerComparisonFailsAtStrictBoundary()
    {
        var log = new BaseLog(output: TextWriter.Null);

        Assertions.Verify(5, log).IsGreaterThan(5, "not strictly greater");
        Assertions.Verify(5, log).IsLessThan(5, "not strictly less");

        Assert.AreEqual(2, log.FailCount);
    }

    [TestMethod]
    [TestCategory(TestTrait.Positive)]
    public void IntegerInclusiveRangeAcceptsBothEndpoints()
    {
        var log = new BaseLog(output: TextWriter.Null);

        Assertions.Verify(1, log).IsInRange(1, 3, "minimum endpoint");
        Assertions.Verify(3, log).IsInRange(1, 3, "maximum endpoint");

        Assert.AreEqual(0, log.FailCount);
    }

    [TestMethod]
    [TestCategory(TestTrait.Exploratory)]
    public void IntegerRangeRejectsReversedBounds()
    {
        var assertion = Assertions.Verify(2, new BaseLog(output: TextWriter.Null));

        Assert.ThrowsExactly<ArgumentException>(() => assertion.IsInRange(3, 1, "reversed range"));
    }

    [TestMethod]
    [TestCategory(TestTrait.Negative)]
    public void IntegerToleranceRejectsNegativeTolerance()
    {
        var assertion = Assertions.Verify(2, new BaseLog(output: TextWriter.Null));

        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => assertion.IsCloseTo(2, -1, "negative tolerance"));
    }

    [TestMethod]
    [TestCategory(TestTrait.Exploratory)]
    public void IntegerToleranceHandlesExtremeDifferenceWithoutOverflow()
    {
        var log = new BaseLog(output: TextWriter.Null);

        Assertions.Verify(int.MinValue, log).IsCloseTo(int.MaxValue, int.MaxValue, "difference exceeds signed int range");

        Assert.AreEqual(1, log.FailCount);
    }
}