using SoftVerify.MSTest.Setup;

namespace SoftVerify.MSTest.TestMethods;

[TestClass]
[TestCategory(TestTrait.Unit, TestTrait.Numbers)]
public sealed class AssertionsNumbersTests
{
    [TestMethod]
    [TestCategory(TestTrait.Exploratory)]
    public void NumericAssertionsSupportBoundsAndTolerance()
    {
        var log = new BaseLog(output: TextWriter.Null);
        Verify(5, log).IsGreaterThanOrEqualTo(5, "inclusive lower bound");
        Verify(5, log).IsInRange(5, 5, "single-value range");
        VerifyNumber(12.5m, log).IsCloseTo(12.4m, 0.1m, "decimal tolerance");
        VerifyNumber(3L, log).IsLessThan(4L, "long comparison");

        VerifyNumber(1.0, log).IsCloseTo(1.1, 0.01, "outside floating tolerance");
        VerifyNumber(int.MinValue, log).IsCloseTo(int.MaxValue, 1, "integer difference does not overflow");
        VerifyNumber(double.PositiveInfinity, log).IsCloseTo(double.NegativeInfinity, double.PositiveInfinity, "opposite infinities are not close");

        Assert.AreEqual(3, log.FailCount);
    }

    [TestMethod]
    [TestCategory(TestTrait.Positive)]
    public void IntegerEqualityAndInequalityUseExpectedValue()
    {
        var log = new BaseLog(output: TextWriter.Null);

        Verify(7, log).Equals(7, "equal integers");
        Verify(7, log).DoesNotEqual(8, "different integers");

        Assert.AreEqual(0, log.FailCount);
    }

    [TestMethod]
    [TestCategory(TestTrait.Positive)]
    public void IntegerComparisonsSupportStrictBounds()
    {
        var log = new BaseLog(output: TextWriter.Null);

        Verify(8, log).IsGreaterThan(7, "greater than");
        Verify(7, log).IsLessThan(8, "less than");

        Assert.AreEqual(0, log.FailCount);
    }

    [TestMethod]
    [TestCategory(TestTrait.Negative)]
    public void IntegerEqualityFailsForDifferentValues()
    {
        var log = new BaseLog(output: TextWriter.Null);

        Verify(7, log).Equals(8, "unequal integers");

        Assert.AreEqual(1, log.FailCount);
    }

    [TestMethod]
    [TestCategory(TestTrait.Negative)]
    public void IntegerInequalityFailsForEqualValues()
    {
        var log = new BaseLog(output: TextWriter.Null);

        Verify(7, log).DoesNotEqual(7, "equal integers");

        Assert.AreEqual(1, log.FailCount);
    }

    [TestMethod]
    [TestCategory(TestTrait.Negative)]
    public void IntegerComparisonFailsAtStrictBoundary()
    {
        var log = new BaseLog(output: TextWriter.Null);

        Verify(5, log).IsGreaterThan(5, "not strictly greater");
        Verify(5, log).IsLessThan(5, "not strictly less");

        Assert.AreEqual(2, log.FailCount);
    }

    [TestMethod]
    [TestCategory(TestTrait.Positive)]
    public void IntegerInclusiveRangeAcceptsBothEndpoints()
    {
        var log = new BaseLog(output: TextWriter.Null);

        Verify(1, log).IsInRange(1, 3, "minimum endpoint");
        Verify(3, log).IsInRange(1, 3, "maximum endpoint");

        Assert.AreEqual(0, log.FailCount);
    }

    [TestMethod]
    [TestCategory(TestTrait.Exploratory)]
    public void IntegerRangeRejectsReversedBounds()
    {
        var assertion = Verify(2, new BaseLog(output: TextWriter.Null));

        Assert.ThrowsExactly<ArgumentException>(() => assertion.IsInRange(3, 1, "reversed range"));
    }

    [TestMethod]
    [TestCategory(TestTrait.Negative)]
    public void IntegerToleranceRejectsNegativeTolerance()
    {
        var assertion = Verify(2, new BaseLog(output: TextWriter.Null));

        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => assertion.IsCloseTo(2, -1, "negative tolerance"));
    }

    [TestMethod]
    [TestCategory(TestTrait.Exploratory)]
    public void IntegerToleranceHandlesExtremeDifferenceWithoutOverflow()
    {
        var log = new BaseLog(output: TextWriter.Null);

        Verify(int.MinValue, log).IsCloseTo(int.MaxValue, int.MaxValue, "difference exceeds signed int range");

        Assert.AreEqual(1, log.FailCount);
    }
}