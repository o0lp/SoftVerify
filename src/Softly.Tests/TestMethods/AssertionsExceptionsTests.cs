namespace Softly.Tests.TestMethods;

[TestClass]
[TestCategory(TestTrait.Unit, TestTrait.Exceptions)]
public sealed class AssertionsExceptionsTests
{
    public TestContext TestContext { get; set; } = null!;

    [TestInitialize]
    public void InitializeSoftly() => SoftlyMSTestLifecycle.Initialize(TestContext);

    [TestCleanup]
    public void CleanupSoftly() => SoftlyMSTestLifecycle.Cleanup();

    [TestMethod]
    [TestCategory(TestTrait.Negative)]
    public async Task ExceptionAssertionsSupportSyncAsyncAndExactTypes()
    {
        var syncException = ((Action)(() => throw new ArgumentNullException("name")))
            .Throws<ArgumentException>("derived exception accepted");
        var asyncException = await ((Func<Task>)(() => Task.FromException(new InvalidOperationException("async"))))
            .ThrowsAsync<InvalidOperationException>("expected async exception");

        syncException.IsInstanceOf<ArgumentNullException>("derived exception accepted");
        asyncException?.Message.IsEqualTo("async", "async exception message");

        using var failures = TestLogs.BeginScope(new TestContextLogWriter(TestContext));
        ((Action)(() => throw new ArgumentNullException("name")))
            .ThrowsExactly<ArgumentException>("exact type requested");
        ((Action)(() => { }))
            .Throws<InvalidOperationException>("missing exception");
        ((Action)failures.Log.ThrowIfFailed).ThrowsExactly<SoftlyException>("wrong and missing exceptions fail", new AssertionOptions { FailHard = true });
    }

    [TestMethod]
    [TestCategory(TestTrait.Positive)]
    public void SyncThrowsAcceptsExactExpectedType()
    {
        var exception = ((Action)(() => throw new InvalidOperationException("expected")))
            .ThrowsExactly<InvalidOperationException>("exact type");
        exception?.Message.IsEqualTo("expected", "exception message");
    }

    [TestMethod]
    [TestCategory(TestTrait.Negative)]
    public void SyncThrowsRejectsDerivedTypeWhenExactTypeRequested()
    {
        using var scope = TestLogs.BeginScope(new TestContextLogWriter(TestContext));
        ((Action)(() => throw new ArgumentNullException("name")))
            .ThrowsExactly<ArgumentException>("reject derived");
        ((Action)scope.Log.ThrowIfFailed).ThrowsExactly<SoftlyException>("derived exception is not exact", new AssertionOptions { FailHard = true });
    }

    [TestMethod]
    [TestCategory(TestTrait.Negative)]
    public void SyncThrowsRejectsUnexpectedExceptionType()
    {
        using var scope = TestLogs.BeginScope(new TestContextLogWriter(TestContext));
        ((Action)(() => throw new InvalidOperationException()))
            .Throws<ArgumentException>("wrong exception");
        ((Action)scope.Log.ThrowIfFailed).ThrowsExactly<SoftlyException>("wrong exception type fails", new AssertionOptions { FailHard = true });
    }

    [TestMethod]
    [TestCategory(TestTrait.Negative)]
    public void SyncThrowsFailsWhenActionDoesNotThrow()
    {
        using var scope = TestLogs.BeginScope(new TestContextLogWriter(TestContext));
        ((Action)(() => { })).Throws<InvalidOperationException>("no exception");
        ((Action)scope.Log.ThrowIfFailed).ThrowsExactly<SoftlyException>("missing exception fails", new AssertionOptions { FailHard = true });
    }

    [TestMethod]
    [TestCategory(TestTrait.Negative)]
    public void SyncThrowsHonorsFailHard()
    {
        using var scope = TestLogs.BeginScope(new TestContextLogWriter(TestContext));
        ((Action)(() => ((Action)(() => { })).Throws<InvalidOperationException>("hard missing exception", new AssertionOptions { FailHard = true })))
            .ThrowsExactly<SoftlyException>("fail-hard exception assertion", new AssertionOptions { FailHard = true });
    }

    [TestMethod]
    [TestCategory(TestTrait.Positive)]
    public async Task AsyncThrowsAcceptsExactExpectedType()
    {
        var exception = await ((Func<Task>)(() => Task.FromException(new InvalidOperationException("async expected"))))
            .ThrowsExactlyAsync<InvalidOperationException>("async exact type");
        exception?.Message.IsEqualTo("async expected", "exception message");
    }

    [TestMethod]
    [TestCategory(TestTrait.Negative)]
    public async Task AsyncThrowsRejectsUnexpectedExceptionType()
    {
        using var scope = TestLogs.BeginScope(new TestContextLogWriter(TestContext));
        await ((Func<Task>)(() => Task.FromException(new InvalidOperationException())))
            .ThrowsAsync<ArgumentException>("async wrong type");
        ((Action)scope.Log.ThrowIfFailed).ThrowsExactly<SoftlyException>("async wrong type fails", new AssertionOptions { FailHard = true });
    }

    [TestMethod]
    [TestCategory(TestTrait.Negative)]
    public async Task AsyncThrowsFailsWhenActionCompletesNormally()
    {
        using var scope = TestLogs.BeginScope(new TestContextLogWriter(TestContext));
        await ((Func<Task>)(() => Task.CompletedTask)).ThrowsAsync<InvalidOperationException>("async no exception");
        ((Action)scope.Log.ThrowIfFailed).ThrowsExactly<SoftlyException>("missing async exception fails", new AssertionOptions { FailHard = true });
    }

    [TestMethod]
    [TestCategory(TestTrait.Negative)]
    public void NullSyncActionIsRejectedImmediately()
    {
        ((Action)(() => ((Action)null!).Throws<InvalidOperationException>("null action")))
            .ThrowsExactly<ArgumentNullException>("null action is rejected", new AssertionOptions { FailHard = true });
    }

    [TestMethod]
    [TestCategory(TestTrait.Exploratory)]
    public void ErrorMessageFormatsCustomAndExceptionDetails()
    {
        var customMessage = new ErrorMessage("custom failure");
        var unthrownException = new InvalidOperationException("not thrown");
        var noStackTrace = new ErrorMessage(unthrownException);

        var thrownException = new InvalidOperationException("thrown failure");
        try
        {
            throw thrownException;
        } catch (InvalidOperationException)
        {
        }

        var withStackTrace = new ErrorMessage(thrownException);

        customMessage.FailureReason.Contains("custom failure", StringComparison.Ordinal).IsTrue("custom failure is retained");
        customMessage.StackTrace.IsEqualTo(string.Empty, "custom error has no stack trace");
        customMessage.ToString().Contains("custom failure", StringComparison.Ordinal).IsTrue("custom message is formatted");
        noStackTrace.StackTrace.IsEqualTo(string.Empty, "unthrown exception has no stack trace");
        withStackTrace.StackTrace.Contains(nameof(ErrorMessageFormatsCustomAndExceptionDetails), StringComparison.Ordinal).IsTrue("thrown exception has stack trace");
        withStackTrace.ToString().Contains(withStackTrace.StackTrace, StringComparison.Ordinal).IsTrue("formatted error includes stack trace");
    }

    [TestMethod]
    [TestCategory(TestTrait.Exploratory)]
    public void ExceptionTypesPreserveMessagesAndInnerExceptions()
    {
        var inner = new InvalidOperationException("inner");
        var invalidDefault = new InvalidEnumException();
        var invalidMessage = new InvalidEnumException("invalid enum");
        var invalidWithInner = new InvalidEnumException("invalid enum with inner", inner);
        var retryDefault = new RetryLimitExceededException();
        var retryMessage = new RetryLimitExceededException("custom retry");
        var retryInner = new RetryLimitExceededException(inner);
        var retryMessageAndInner = new RetryLimitExceededException("custom retry with inner", inner);

        invalidDefault.IsNotNull("default invalid enum exception exists");
        invalidMessage.Message.IsEqualTo("invalid enum", "custom invalid enum message");
        invalidWithInner.InnerException.IsSameAs(inner, "inner exception is retained");
        retryDefault.Message.Contains("retry limit", StringComparison.OrdinalIgnoreCase).IsTrue("default retry message");
        retryMessage.Message.IsEqualTo("custom retry", "custom retry message");
        retryInner.InnerException.IsSameAs(inner, "retry inner exception is retained");
        retryInner.Message.IsEqualTo("inner", "retry inner exception message");
        retryMessageAndInner.Message.IsEqualTo("custom retry with inner", "custom retry message and inner");
        retryMessageAndInner.InnerException.IsSameAs(inner, "retry message inner exception is retained");
        new RetryLimitExceededException((Exception)null!).Message.IsEqualTo(retryDefault.Message, "null inner exception uses default message");
    }

    [TestMethod]
    [TestCategory(TestTrait.Exploratory)]
    public void TestExceptionFormatsOnlyNonWhitespaceMessages()
    {
        var formatted = new TestException("failure details");
        var withInner = new TestException("inner failure", new InvalidOperationException("cause"));
        var empty = new TestException(string.Empty);
        var whitespace = new TestException("  ");

        formatted.Message.Contains("TEST FAILURE:", StringComparison.Ordinal).IsTrue("test exception prefix");
        formatted.Message.Contains("failure details", StringComparison.Ordinal).IsTrue("test exception details");
        withInner.InnerException.IsInstanceOf<InvalidOperationException>("inner exception type");
        empty.Message.IsEqualTo(string.Empty, "empty message stays empty");
        whitespace.Message.IsEqualTo(string.Empty, "whitespace message is omitted");
    }
}
