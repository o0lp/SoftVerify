namespace SoftVerify.MSTest.TestMethods;

[TestClass]
[TestCategory(TestTrait.Unit, TestTrait.Verify)]
public sealed class AssertionsConvenienceTests : BaseTest
{
    [TestMethod]
    [TestCategory(TestTrait.Positive)]
    public void VerifyConvenienceMethodUsesAmbientLog()
    {
        using var scope = TestLogs.BeginScope(TextWriter.Null);
        Assertions.Verify(true).IsTrue("ambient convenience");
        Assert.AreEqual(0, scope.Log.FailCount);
    }

    [TestMethod]
    [TestCategory(TestTrait.Positive)]
    public void VerifyUsesTheCurrentTestLogWithoutAnExplicitLogger()
    {
        using var scope = TestLogs.BeginScope(TextWriter.Null);

        Assertions.Verify("actual").Equals("actual", "string assertion");
        Assertions.Verify(42).Equals(42, "integer assertion");
        Assertions.Verify([1, 2, 3]).HasCount(3, "sequence assertion");

        Assert.AreEqual(0, scope.Log.FailCount);
    }

    [TestMethod]
    [TestCategory(TestTrait.Positive)]
    public async Task ExceptionAssertionsUseTheCurrentTestLogWithoutAnExplicitLogger()
    {
        using var scope = TestLogs.BeginScope(TextWriter.Null);

        var exception = await Assertions.ThrowsAsync<InvalidOperationException>(
            () => Task.FromException(new InvalidOperationException("expected")),
            "expected async exception");

        Assert.AreEqual("expected", exception?.Message);
        Assert.AreEqual(0, scope.Log.FailCount);
    }

    [TestMethod]
    [TestCategory(TestTrait.Positive)]
    public void BooleanFactoryUsesAmbientLog()
    {
        using var scope = TestLogs.BeginScope(TextWriter.Null);

        Assertions.Verify(true).IsTrue("ambient boolean");

        Assert.AreEqual(0, scope.Log.FailCount);
    }

    [TestMethod]
    [TestCategory(TestTrait.Positive)]
    public void GenericNumericFactoryUsesAmbientLog()
    {
        using var scope = TestLogs.BeginScope(TextWriter.Null);

        Assertions.Verify(2.5m).IsCloseTo(2.4m, 0.1m, "ambient decimal");

        Assert.AreEqual(0, scope.Log.FailCount);
    }

    [TestMethod]
    [TestCategory(TestTrait.Positive)]
    public void EnumFactoryUsesAmbientLog()
    {
        using var scope = TestLogs.BeginScope(TextWriter.Null);

        Assertions.VerifyEnums(DayOfWeek.Monday).IsDefined("ambient enum");

        Assert.AreEqual(0, scope.Log.FailCount);
    }

    [TestMethod]
    [TestCategory(TestTrait.Positive)]
    public void StatusCodeFactoryUsesAmbientLog()
    {
        using var scope = TestLogs.BeginScope(TextWriter.Null);

        Assertions.Verify(System.Net.HttpStatusCode.Accepted).IsSuccess("ambient status code");

        Assert.AreEqual(0, scope.Log.FailCount);
    }

    [TestMethod]
    [TestCategory(TestTrait.Positive)]
    public void SyncExceptionFactoryUsesAmbientLog()
    {
        using var scope = TestLogs.BeginScope(TextWriter.Null);

        var exception = Assertions.Throws<InvalidOperationException>(
            () => throw new InvalidOperationException("expected"), "ambient sync exception");

        Assert.AreEqual("expected", exception?.Message);
        Assert.AreEqual(0, scope.Log.FailCount);
    }

    [TestMethod]
    [TestCategory(TestTrait.Negative)]
    public void AmbientVerifyRecordsFailureInCurrentScope()
    {
        using var scope = TestLogs.BeginScope(TextWriter.Null);

        Assertions.Verify(false).IsTrue("ambient failure");

        Assert.AreEqual(1, scope.Log.FailCount);
    }

    [TestMethod]
    [TestCategory(TestTrait.Negative)]
    public void ExplicitLoggerOverridesAmbientScope()
    {
        using var scope = TestLogs.BeginScope(TextWriter.Null);
        var explicitLog = new BaseLog(output: TextWriter.Null);

        Assertions.Verify(false, explicitLog).IsTrue("explicit logger failure");

        Assert.AreEqual(1, scope.Log.FailCount);
        Assert.AreEqual(1, explicitLog.FailCount);
    }

    [TestMethod]
    [TestCategory(TestTrait.Negative)]
    public void NestedScopesRestoreThePreviousLogger()
    {
        using var outerScope = TestLogs.BeginScope(TextWriter.Null);
        var outerLog = TestLogs.Log;
        using (TestLogs.BeginScope(TextWriter.Null))
        {
            Assert.AreNotSame(outerLog, TestLogs.Log);
        }

        Assert.AreSame(outerLog, TestLogs.Log);
    }
}