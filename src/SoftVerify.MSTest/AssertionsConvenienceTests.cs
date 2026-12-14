namespace SoftVerify.MSTest;

[TestClass]
[TestCategory("Verify")]
public sealed class AssertionsConvenienceTests
{
    [TestMethod]
    [TestCategory("Positive")]
    public void VerifyUsesTheCurrentTestLogWithoutAnExplicitLogger()
    {
        using var scope = TestLogs.BeginScope(TextWriter.Null);

        Verify("actual").Equals("actual", "string assertion");
        Verify(42).Equals(42, "integer assertion");
        Verify([1, 2, 3]).HasCount(3, "sequence assertion");

        Assert.AreEqual(0, scope.Log.FailCount);
    }

    [TestMethod]
    [TestCategory("Positive")]
    public async Task ExceptionAssertionsUseTheCurrentTestLogWithoutAnExplicitLogger()
    {
        using var scope = TestLogs.BeginScope(TextWriter.Null);

        var exception = await ThrowsAsync<InvalidOperationException>(
            () => Task.FromException(new InvalidOperationException("expected")),
            "expected async exception");

        Assert.AreEqual("expected", exception?.Message);
        Assert.AreEqual(0, scope.Log.FailCount);
    }

    [TestMethod]
    [TestCategory("Positive")]
    public void BooleanFactoryUsesAmbientLog()
    {
        using var scope = TestLogs.BeginScope(TextWriter.Null);

        Verify(true).IsTrue("ambient boolean");

        Assert.AreEqual(0, scope.Log.FailCount);
    }

    [TestMethod]
    [TestCategory("Positive")]
    public void GenericNumericFactoryUsesAmbientLog()
    {
        using var scope = TestLogs.BeginScope(TextWriter.Null);

        VerifyNumber(2.5m).IsCloseTo(2.4m, 0.1m, "ambient decimal");

        Assert.AreEqual(0, scope.Log.FailCount);
    }

    [TestMethod]
    [TestCategory("Positive")]
    public void EnumFactoryUsesAmbientLog()
    {
        using var scope = TestLogs.BeginScope(TextWriter.Null);

        VerifyEnum(DayOfWeek.Monday).IsDefined("ambient enum");

        Assert.AreEqual(0, scope.Log.FailCount);
    }

    [TestMethod]
    [TestCategory("Positive")]
    public void StatusCodeFactoryUsesAmbientLog()
    {
        using var scope = TestLogs.BeginScope(TextWriter.Null);

        Verify(System.Net.HttpStatusCode.Accepted).IsSuccess("ambient status code");

        Assert.AreEqual(0, scope.Log.FailCount);
    }

    [TestMethod]
    [TestCategory("Positive")]
    public void SyncExceptionFactoryUsesAmbientLog()
    {
        using var scope = TestLogs.BeginScope(TextWriter.Null);

        var exception = Throws<InvalidOperationException>(
            () => throw new InvalidOperationException("expected"), "ambient sync exception");

        Assert.AreEqual("expected", exception?.Message);
        Assert.AreEqual(0, scope.Log.FailCount);
    }

    [TestMethod]
    [TestCategory("Negative")]
    public void AmbientVerifyRecordsFailureInCurrentScope()
    {
        using var scope = TestLogs.BeginScope(TextWriter.Null);

        Verify(false).IsTrue("ambient failure");

        Assert.AreEqual(1, scope.Log.FailCount);
    }

    [TestMethod]
    [TestCategory("Exploratory")]
    public void ExplicitLoggerOverridesAmbientScope()
    {
        using var scope = TestLogs.BeginScope(TextWriter.Null);
        var explicitLog = new BaseLog(output: TextWriter.Null);

        Verify(false, explicitLog).IsTrue("explicit logger failure");

        Assert.AreEqual(0, scope.Log.FailCount);
        Assert.AreEqual(1, explicitLog.FailCount);
    }

    [TestMethod]
    [TestCategory("Exploratory")]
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