using System.Numerics;

namespace Softly.Tests.TestMethods;

[TestClass]
[TestCategory(TestTrait.Unit)]
public sealed class GenericEqualityTests
{
    private readonly record struct Point(int X, int Y);

    private sealed class CircularValue
    {
        public CircularValue? Next { get; set; }
        public override string ToString() => "circular";
    }

    private sealed class SingleReadValue
    {
        private int _reads;
        public int Value => ++_reads == 1 ? 42 : throw new InvalidOperationException();
    }

    private sealed class UnformattableValue
    {
        public double Value => double.NaN;
        public override string ToString() => throw new InvalidOperationException();
    }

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

    [TestMethod]
    public void StructuralComparisonUsesNumericEnumValues()
    {
        new { Score = DayOfWeek.Monday }.IsEquivalentTo(new { Score = 1 }, "enum and underlying value");
        var log = new BaseLog();
        Assertions.Verify((object)new { Score = DayOfWeek.Monday }, log).IsEquivalentTo(new { Score = "Monday" }, "ignored enum", ignoreMembers: ["Score"]);
        log.ThrowIfFailed();

        using var scope = TestLogs.BeginScope(new TestContextLogWriter(TestContext));
        new { Score = DayOfWeek.Monday, Tick = 1 }.IsEquivalentTo(new { Score = "Monday", Tick = 2 }, "different types");
        var exception = Assert.ThrowsExactly<SoftlyException>(scope.Log.ThrowIfFailed);
        StringAssert.Contains(exception.Message, "$.Score: expected \"Monday\", actual 1");
        StringAssert.Contains(exception.Message, "$.Tick: expected 2, actual 1");
    }

    [TestMethod]
    public void BigIntegerFailuresShowNumericValues()
    {
        using var scope = TestLogs.BeginScope(new TestContextLogWriter(TestContext));
        new BigInteger(2).IsEqualTo(new BigInteger(4), "big integers");
        var exception = Assert.ThrowsExactly<SoftlyException>(scope.Log.ThrowIfFailed);
        StringAssert.Contains(exception.Message, "Expected: 4");
        StringAssert.Contains(exception.Message, "Actual: 2");
    }

    [TestMethod]
    public void CircularValuesDoNotInterruptSoftEqualityAssertions()
    {
        var value = new CircularValue();
        value.Next = value;
        using var scope = TestLogs.BeginScope(new TestContextLogWriter(TestContext));
        value.IsEqualTo(value, "same circular object");
        value.IsEqualTo(new CircularValue(), "different circular object");
        1.IsEqualTo(2, "subsequent assertion");
        Assert.AreEqual(2, scope.Log.AssertionFailCount);
        var exception = Assert.ThrowsExactly<SoftlyException>(scope.Log.ThrowIfFailed);
        StringAssert.Contains(exception.Message, "Actual: circular");
        StringAssert.Contains(exception.Message, "subsequent assertion");
    }

    [TestMethod]
    public void EqualityFormatsEachOperandOnce()
    {
        using var scope = TestLogs.BeginScope(new TestContextLogWriter(TestContext));
        new SingleReadValue().IsEqualTo(new SingleReadValue(), "single read");
        var exception = Assert.ThrowsExactly<SoftlyException>(scope.Log.ThrowIfFailed);
        StringAssert.Contains(exception.Message, "Expected: {\"Value\":42}");
        StringAssert.Contains(exception.Message, "Actual: {\"Value\":42}");
    }

    [TestMethod]
    public void UnformattableValuesDoNotInterruptSoftAssertions()
    {
        using var scope = TestLogs.BeginScope(new TestContextLogWriter(TestContext));
        var value = new UnformattableValue();
        value.IsEqualTo(value, "same value");
        value.IsNotEqualTo(value, "same value differs");
        1.IsEqualTo(2, "subsequent assertion");
        Assert.AreEqual(2, scope.Log.AssertionFailCount);
        var exception = Assert.ThrowsExactly<SoftlyException>(scope.Log.ThrowIfFailed);
        StringAssert.Contains(exception.Message, "<unavailable>");
        StringAssert.Contains(exception.Message, "subsequent assertion");
    }
}
