namespace SoftVerify.MSTest;

[TestClass]
[TestCategory("Assertions.Enums")]
public sealed class AssertionsEnumsTests
{
    [TestMethod]
    public void EnumAssertionsDetectUndefinedUnderlyingValues()
    {
        var log = new BaseLog(output: TextWriter.Null);
        VerifyEnum(DayOfWeek.Monday, log).IsDefined("defined enum value");
        VerifyEnum((DayOfWeek)99, log).IsNotDefined("undefined enum value");
        VerifyEnum((DayOfWeek)99, log).IsDefined("undefined enum fails");

        Assert.AreEqual(1, log.FailCount);
    }
}