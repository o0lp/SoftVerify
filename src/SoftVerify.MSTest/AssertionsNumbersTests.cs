using SoftVerify.Logging;
using SoftAssertions = SoftVerify.Assertions.Assertions;

namespace SoftVerify.MSTest;

[TestClass]
[TestCategory("Assertions.Numbers")]
public sealed class AssertionsNumbersTests
{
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
}