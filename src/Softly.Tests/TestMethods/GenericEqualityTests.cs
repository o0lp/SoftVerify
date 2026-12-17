namespace Softly.Tests.TestMethods;

[TestClass]
[TestCategory(TestTrait.Unit)]
public sealed class GenericEqualityTests
{
    private readonly record struct Point(int X, int Y);

    public TestContext TestContext { get; set; } = null!;

    [TestInitialize]
    public void InitializeSoftly() => SoftlyMSTestLifecycle.Initialize(TestContext);

    [TestCleanup]
    public void CleanupSoftly() => SoftlyMSTestLifecycle.Cleanup();

    [TestMethod]
    [TestCategory(TestTrait.Positive)]
    public void IsEqualToSupportsBooleansEnumsStructsAndNumbers()
    {
        true.IsEqualTo(true, "bool");
        DayOfWeek.Friday.IsEqualTo(DayOfWeek.Friday, "enum");
        new Point(1, 2).IsEqualTo(new Point(1, 2), "struct");
        2.5.IsEqualTo(2.5, "double");
        3L.IsEqualTo(3L, "long");
        false.IsNotEqualTo(true, "bool differs");
        DayOfWeek.Monday.IsNotEqualTo(DayOfWeek.Tuesday, "enum differs");
        new Point(1, 2).IsNotEqualTo(new Point(2, 1), "struct differs");
    }

    [TestMethod]
    [TestCategory(TestTrait.Negative)]
    public void FloatingPointNaNIsNeverEqual()
    {
        using var scope = TestLogs.BeginScope(new TestContextLogWriter(TestContext));
        double.NaN.IsEqualTo(double.NaN, "nan");
        var exception = Assert.ThrowsExactly<SoftlyException>(scope.Log.ThrowIfFailed);
        StringAssert.Contains(exception.Message, "Expected: NaN");
    }

    [TestMethod]
    [TestCategory(TestTrait.Negative)]
    public void EnumFailuresShowNamesNotNumbers()
    {
        using var scope = TestLogs.BeginScope(new TestContextLogWriter(TestContext));
        DayOfWeek.Monday.IsEqualTo(DayOfWeek.Tuesday, "day");
        var exception = Assert.ThrowsExactly<SoftlyException>(scope.Log.ThrowIfFailed);
        StringAssert.Contains(exception.Message, "Expected: Tuesday");
    }

    [TestMethod]
    [TestCategory(TestTrait.Negative)]
    public void StructFailuresShowTheFullValues()
    {
        using var scope = TestLogs.BeginScope(new TestContextLogWriter(TestContext));
        new Point(1, 2).IsEqualTo(new Point(3, 4), "point");
        var exception = Assert.ThrowsExactly<SoftlyException>(scope.Log.ThrowIfFailed);
        StringAssert.Contains(exception.Message, "Expected: {\"X\":3,\"Y\":4}");
    }

    [TestMethod]
    [TestCategory(TestTrait.Negative)]
    public void EquivalentFailuresShowEnumNamesAndFullValues()
    {
        using var scope = TestLogs.BeginScope(new TestContextLogWriter(TestContext));
        new { Score = DayOfWeek.Monday, Tick = 1 }.IsEquivalentTo(new { Score = DayOfWeek.Tuesday, Tick = 2 }, "snapshot");
        var exception = Assert.ThrowsExactly<SoftlyException>(scope.Log.ThrowIfFailed);
        StringAssert.Contains(exception.Message, "$.Score: expected \"Tuesday\", actual \"Monday\"");
        StringAssert.Contains(exception.Message, "$.Tick: expected 2, actual 1");
    }
}
