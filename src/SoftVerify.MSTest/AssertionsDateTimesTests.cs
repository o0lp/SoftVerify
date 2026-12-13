using SoftVerify.Logging;
using SoftAssertions = SoftVerify.Assertions.Assertions;

namespace SoftVerify.MSTest;

[TestClass]
[TestCategory("Assertions.DateTime")]
public sealed class AssertionsDateTimesTests
{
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
}