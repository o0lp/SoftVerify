namespace SoftVerify.MSTest;

[TestClass]
[TestCategory("Assertions.Numbers")]
public sealed class AssertionsNumbersTests
{
    [TestMethod]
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
}