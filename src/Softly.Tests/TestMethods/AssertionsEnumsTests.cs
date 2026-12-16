namespace Softly.Tests.TestMethods;

[TestClass]
[TestCategory(TestTrait.Unit, TestTrait.Enums)]
public sealed class AssertionsEnumsTests
{
    public TestContext TestContext { get; set; } = null!;

    [TestInitialize]
    public void InitializeSoftly() => SoftlyMSTestLifecycle.Initialize(TestContext);

    [TestCleanup]
    public void CleanupSoftly() => SoftlyMSTestLifecycle.Cleanup();

    [TestMethod]
    [TestCategory(TestTrait.Negative)]
    public void EnumAssertionsDetectUndefinedUnderlyingValues()
    {
        DayOfWeek.Monday.IsDefinedValue("defined enum value");
        ((DayOfWeek)99).IsNotDefinedValue("undefined enum value");
        using var failures = TestLogs.BeginScope(new TestContextLogWriter(TestContext));
        ((DayOfWeek)99).IsDefinedValue("undefined enum fails");
        ((Action)failures.Log.ThrowIfFailed).ThrowsExactly<SoftlyException>("undefined enum is rejected", new AssertionOptions { FailHard = true });
    }

    [TestMethod]
    [TestCategory(TestTrait.Positive)]
    public void EnumEqualityPassesForSameValue()
    {
        DayOfWeek.Friday.IsEnumValue(DayOfWeek.Friday, "same enum value");
    }

    [TestMethod]
    [TestCategory(TestTrait.Negative)]
    public void EnumEqualityFailsForDifferentValues()
    {
        using var scope = TestLogs.BeginScope(new TestContextLogWriter(TestContext));
        DayOfWeek.Monday.IsEnumValue(DayOfWeek.Tuesday, "different enum values");
        ((Action)scope.Log.ThrowIfFailed).ThrowsExactly<SoftlyException>("different enum values fail", new AssertionOptions { FailHard = true });
    }

    [TestMethod]
    [TestCategory(TestTrait.Positive)]
    public void EnumNotDefinedPassesForUndefinedValue()
    {
        ((DayOfWeek)99).IsNotDefinedValue("unnamed enum value");
    }

    [TestMethod]
    [TestCategory(TestTrait.Negative)]
    public void EnumNotDefinedFailsForNamedValue()
    {
        using var scope = TestLogs.BeginScope(new TestContextLogWriter(TestContext));
        DayOfWeek.Sunday.IsNotDefinedValue("named enum value");
        ((Action)scope.Log.ThrowIfFailed).ThrowsExactly<SoftlyException>("named value is defined", new AssertionOptions { FailHard = true });
    }

    [TestMethod]
    [TestCategory(TestTrait.Negative)]
    public void EnumDefinedFailsForUnnamedValue()
    {
        using var scope = TestLogs.BeginScope(new TestContextLogWriter(TestContext));
        ((DayOfWeek)(-1)).IsDefinedValue("negative unnamed value");
        ((Action)scope.Log.ThrowIfFailed).ThrowsExactly<SoftlyException>("unnamed value is not defined", new AssertionOptions { FailHard = true });
    }

    [TestMethod]
    [TestCategory(TestTrait.Positive)]
    public void EnumDefinedAcceptsZeroWhenZeroIsNamed()
    {
        Access.None.IsDefinedValue("named zero value");
    }

    [TestMethod]
    [TestCategory(TestTrait.Negative)]
    public void FlagsCombinationIsNotDefinedUnlessCombinationIsNamed()
    {
        (Access.Read | Access.Write).IsNotDefinedValue("unnamed flag combination");
    }

    [TestMethod]
    [TestCategory(TestTrait.Positive)]
    public void SignedUnderlyingEnumAcceptsMinimumNamedValue()
    {
        SignedCode.Minimum.IsDefinedValue("minimum signed value");
    }

    [TestMethod]
    [TestCategory(TestTrait.Negative)]
    public void SignedUnderlyingEnumRejectsUnlistedIntermediateValue()
    {
        ((SignedCode)0).IsNotDefinedValue("unlisted intermediate value");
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
