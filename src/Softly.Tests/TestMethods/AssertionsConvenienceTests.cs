namespace Softly.Tests.TestMethods;

[TestClass]
[TestCategory(TestTrait.Unit, TestTrait.Verify)]
public sealed class AssertionsConvenienceTests
{
    public TestContext TestContext { get; set; } = null!;

    [TestInitialize]
    public void InitializeSoftly() => SoftlyMSTestLifecycle.Initialize(TestContext);

    [TestCleanup]
    public void CleanupSoftly() => SoftlyMSTestLifecycle.Cleanup();

    [TestMethod]
    [TestCategory(TestTrait.Positive)]
    public void VerifyConvenienceMethodUsesAmbientLog()
    {
        true.IsTrue("ambient convenience");
    }

    [TestMethod]
    [TestCategory(TestTrait.Positive)]
    public void VerifyUsesTheCurrentTestLogWithoutAnExplicitLogger()
    {
        "actual".IsEqualTo("actual", "string assertion");
        42.IsEqualTo(42, "integer assertion");
        new[] { 1, 2, 3 }.HasCount(3, "sequence assertion");
    }

    [TestMethod]
    [TestCategory(TestTrait.Positive)]
    public async Task ExceptionAssertionsUseTheCurrentTestLogWithoutAnExplicitLogger()
    {
        var exception = await ((Func<Task>)(() => Task.FromException(new InvalidOperationException("expected"))))
            .ThrowsExactlyAsync<InvalidOperationException>("expected async exception");
        exception?.Message.IsEqualTo("expected", "exception message");
    }

    [TestMethod]
    [TestCategory(TestTrait.Positive)]
    public void BooleanFactoryUsesAmbientLog()
    {
        true.IsTrue("ambient boolean");
    }

    [TestMethod]
    [TestCategory(TestTrait.Positive)]
    public void GenericNumericFactoryUsesAmbientLog()
    {
        2.5m.IsCloseTo(2.4m, 0.1m, "ambient decimal");
    }

    [TestMethod]
    [TestCategory(TestTrait.Positive)]
    public void EnumFactoryUsesAmbientLog()
    {
        DayOfWeek.Monday.IsDefinedValue("ambient enum");
    }

    [TestMethod]
    [TestCategory(TestTrait.Positive)]
    public void StatusCodeFactoryUsesAmbientLog()
    {
        HttpStatusCode.Accepted.IsSuccessStatus("ambient status code");
    }

    [TestMethod]
    [TestCategory(TestTrait.Positive)]
    public void SyncExceptionFactoryUsesAmbientLog()
    {
        var exception = ((Action)(() => throw new InvalidOperationException("expected")))
            .ThrowsExactly<InvalidOperationException>("ambient sync exception");
        exception?.Message.IsEqualTo("expected", "exception message");
    }

    [TestMethod]
    [TestCategory(TestTrait.Negative)]
    public void AmbientVerifyRecordsFailureInCurrentScope()
    {
        using var scope = TestLogs.BeginScope(new TestContextLogWriter(TestContext));
        false.IsTrue("ambient failure");
        ((Action)scope.Log.ThrowIfFailed).ThrowsExactly<SoftlyException>("ambient failure is recorded", new AssertionOptions { FailHard = true });
    }

    [TestMethod]
    [TestCategory(TestTrait.Negative)]
    public void NestedScopesRestoreThePreviousLogger()
    {
        using var outerScope = TestLogs.BeginScope(new TestContextLogWriter(TestContext));
        var outerLog = TestLogs.Log;
        using (TestLogs.BeginScope(new TestContextLogWriter(TestContext)))
        {
            TestLogs.Log.IsNotSameAs(outerLog, "nested scope uses a different log");
        }

        TestLogs.Log.IsSameAs(outerLog, "outer scope is restored");
    }
}
