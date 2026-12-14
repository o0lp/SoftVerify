namespace SoftVerify.MSTest.TestMethods;

[TestClass]
[TestCategory(TestTrait.Unit, TestTrait.Enums)]
public sealed class AssertionsEnumsTests : BaseTest
{
    [TestMethod]
    [TestCategory(TestTrait.Negative)]
    public void EnumAssertionsDetectUndefinedUnderlyingValues()
    {
        var log = new BaseLog(output: TextWriter.Null);
        Assertions.VerifyEnums(DayOfWeek.Monday, log).IsDefined("defined enum value");
        Assertions.VerifyEnums((DayOfWeek)99, log).IsNotDefined("undefined enum value");
        Assertions.VerifyEnums((DayOfWeek)99, log).IsDefined("undefined enum fails");

        Assert.AreEqual(1, log.FailCount);
    }

    [TestMethod]
    [TestCategory(TestTrait.Positive)]
    public void EnumEqualityPassesForSameValue()
    {
        var log = new BaseLog(output: TextWriter.Null);

        Assertions.Verify(DayOfWeek.Friday, log).Equals(DayOfWeek.Friday, "same enum value");

        Assert.AreEqual(0, log.FailCount);
    }

    [TestMethod]
    [TestCategory(TestTrait.Negative)]
    public void EnumEqualityFailsForDifferentValues()
    {
        var log = new BaseLog(output: TextWriter.Null);

        Assertions.Verify(DayOfWeek.Monday, log).Equals(DayOfWeek.Tuesday, "different enum values");

        Assert.AreEqual(1, log.FailCount);
    }

    [TestMethod]
    [TestCategory(TestTrait.Positive)]
    public void EnumNotDefinedPassesForUndefinedValue()
    {
        var log = new BaseLog(output: TextWriter.Null);

        Assertions.VerifyEnums((DayOfWeek)99, log).IsNotDefined("unnamed enum value");

        Assert.AreEqual(0, log.FailCount);
    }

    [TestMethod]
    [TestCategory(TestTrait.Negative)]
    public void EnumNotDefinedFailsForNamedValue()
    {
        var log = new BaseLog(output: TextWriter.Null);

        Assertions.VerifyEnums(DayOfWeek.Sunday, log).IsNotDefined("named enum value");

        Assert.AreEqual(1, log.FailCount);
    }

    [TestMethod]
    [TestCategory(TestTrait.Negative)]
    public void EnumDefinedFailsForUnnamedValue()
    {
        var log = new BaseLog(output: TextWriter.Null);

        Assertions.VerifyEnums((DayOfWeek)(-1), log).IsDefined("negative unnamed value");

        Assert.AreEqual(1, log.FailCount);
    }

    [TestMethod]
    [TestCategory(TestTrait.Positive)]
    public void EnumDefinedAcceptsZeroWhenZeroIsNamed()
    {
        var log = new BaseLog(output: TextWriter.Null);

        Assertions.VerifyEnums(Access.None, log).IsDefined("named zero value");

        Assert.AreEqual(0, log.FailCount);
    }

    [TestMethod]
    [TestCategory(TestTrait.Negative)]
    public void FlagsCombinationIsNotDefinedUnlessCombinationIsNamed()
    {
        var log = new BaseLog(output: TextWriter.Null);

        Assertions.VerifyEnums(Access.Read | Access.Write, log).IsNotDefined("unnamed flag combination");

        Assert.AreEqual(0, log.FailCount);
    }

    [TestMethod]
    [TestCategory(TestTrait.Positive)]
    public void SignedUnderlyingEnumAcceptsMinimumNamedValue()
    {
        var log = new BaseLog(output: TextWriter.Null);

        Assertions.VerifyEnums(SignedCode.Minimum, log).IsDefined("minimum signed value");

        Assert.AreEqual(0, log.FailCount);
    }

    [TestMethod]
    [TestCategory(TestTrait.Negative)]
    public void SignedUnderlyingEnumRejectsUnlistedIntermediateValue()
    {
        var log = new BaseLog(output: TextWriter.Null);

        Assertions.VerifyEnums((SignedCode)0, log).IsNotDefined("unlisted intermediate value");

        Assert.AreEqual(0, log.FailCount);
    }

    [Flags]
    private enum Access
    {
        None = 0,
        Read = 1,
        Write = 2,
    }

    private enum SignedCode : sbyte
    {
        Minimum = sbyte.MinValue,
        Maximum = sbyte.MaxValue,
    }
}