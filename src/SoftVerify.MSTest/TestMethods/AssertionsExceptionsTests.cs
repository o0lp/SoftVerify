namespace SoftVerify.MSTest.TestMethods;

[TestClass]
[TestCategory(TestTrait.Unit, TestTrait.Exceptions)]
public sealed class AssertionsExceptionsTests : BaseTest
{
    [TestMethod]
    [TestCategory(TestTrait.Negative)]
    public async Task ExceptionAssertionsSupportSyncAsyncAndExactTypes()
    {
        var log = new BaseLog(output: TextWriter.Null);
        var syncException = Assertions.Throws<ArgumentException>(
            () => throw new ArgumentNullException("name"), log, "derived exception accepted");
        var asyncException = await Assertions.ThrowsAsync<InvalidOperationException>(
            () => Task.FromException(new InvalidOperationException("async")), log, "expected async exception");

        Assert.IsInstanceOfType<ArgumentNullException>(syncException);
        Assert.AreEqual("async", asyncException?.Message);
        Assert.AreEqual(0, log.FailCount);

        var mismatchLog = new BaseLog(output: TextWriter.Null);
        var mismatch = Assertions.Throws<ArgumentException>(
            () => throw new ArgumentNullException("name"), mismatchLog, "exact type", exactType: true);
        Assert.IsNull(mismatch);
        Assert.AreEqual(1, mismatchLog.FailCount);

        var missingLog = new BaseLog(output: TextWriter.Null);
        Assertions.Throws<InvalidOperationException>(() => { }, missingLog, "missing exception");
        Assert.AreEqual(1, missingLog.FailCount);
    }

    [TestMethod]
    [TestCategory(TestTrait.Positive)]
    public void SyncThrowsAcceptsExactExpectedType()
    {
        var log = new BaseLog(output: TextWriter.Null);

        var exception = Assertions.Throws<InvalidOperationException>(
            () => throw new InvalidOperationException("expected"), log, "exact type");

        Assert.AreEqual("expected", exception?.Message);
        Assert.AreEqual(0, log.FailCount);
    }

    [TestMethod]
    [TestCategory(TestTrait.Negative)]
    public void SyncThrowsRejectsDerivedTypeWhenExactTypeRequested()
    {
        var log = new BaseLog(output: TextWriter.Null);

        var exception = Assertions.Throws<ArgumentException>(
            () => throw new ArgumentNullException("name"), log, "reject derived", exactType: true);

        Assert.IsNull(exception);
        Assert.AreEqual(1, log.FailCount);
    }

    [TestMethod]
    [TestCategory(TestTrait.Negative)]
    public void SyncThrowsRejectsUnexpectedExceptionType()
    {
        var log = new BaseLog(output: TextWriter.Null);

        var exception = Assertions.Throws<ArgumentException>(
            () => throw new InvalidOperationException(), log, "wrong exception");

        Assert.IsNull(exception);
        Assert.AreEqual(1, log.FailCount);
    }

    [TestMethod]
    [TestCategory(TestTrait.Negative)]
    public void SyncThrowsFailsWhenActionDoesNotThrow()
    {
        var log = new BaseLog(output: TextWriter.Null);

        var exception = Assertions.Throws<InvalidOperationException>(() => { }, log, "no exception");

        Assert.IsNull(exception);
        Assert.AreEqual(1, log.FailCount);
    }

    [TestMethod]
    [TestCategory(TestTrait.Negative)]
    public void SyncThrowsHonorsFailHard()
    {
        var log = new BaseLog(output: TextWriter.Null);

        Assert.ThrowsExactly<SoftAssertionException>(() =>
            Assertions.Throws<InvalidOperationException>(() => { }, log, "hard missing exception", failHard: true));

        Assert.AreEqual(1, log.FailCount);
    }

    [TestMethod]
    [TestCategory(TestTrait.Positive)]
    public async Task AsyncThrowsAcceptsExactExpectedType()
    {
        var log = new BaseLog(output: TextWriter.Null);

        var exception = await Assertions.ThrowsAsync<InvalidOperationException>(
            () => Task.FromException(new InvalidOperationException("async expected")), log, "async exact type");

        Assert.AreEqual("async expected", exception?.Message);
        Assert.AreEqual(0, log.FailCount);
    }

    [TestMethod]
    [TestCategory(TestTrait.Negative)]
    public async Task AsyncThrowsRejectsUnexpectedExceptionType()
    {
        var log = new BaseLog(output: TextWriter.Null);

        var exception = await Assertions.ThrowsAsync<ArgumentException>(
            () => Task.FromException(new InvalidOperationException()), log, "async wrong type");

        Assert.IsNull(exception);
        Assert.AreEqual(1, log.FailCount);
    }

    [TestMethod]
    [TestCategory(TestTrait.Negative)]
    public async Task AsyncThrowsFailsWhenActionCompletesNormally()
    {
        var log = new BaseLog(output: TextWriter.Null);

        var exception = await Assertions.ThrowsAsync<InvalidOperationException>(() => Task.CompletedTask, log, "async no exception");

        Assert.IsNull(exception);
        Assert.AreEqual(1, log.FailCount);
    }

    [TestMethod]
    [TestCategory(TestTrait.Negative)]
    public void NullSyncActionIsRejectedImmediately()
    {
        var log = new BaseLog(output: TextWriter.Null);

        Assert.ThrowsExactly<ArgumentNullException>(() => Assertions.Throws<InvalidOperationException>(null!, log, "null action"));
        Assert.AreEqual(0, log.Count);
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

        Assert.IsTrue(customMessage.FailureReason.Contains("custom failure", StringComparison.Ordinal));
        Assert.AreEqual(string.Empty, customMessage.StackTrace);
        Assert.IsTrue(customMessage.ToString().Contains("custom failure", StringComparison.Ordinal));
        Assert.AreEqual(string.Empty, noStackTrace.StackTrace);
        Assert.IsTrue(withStackTrace.StackTrace.Contains(nameof(ErrorMessageFormatsCustomAndExceptionDetails), StringComparison.Ordinal));
        Assert.IsTrue(withStackTrace.ToString().Contains(withStackTrace.StackTrace, StringComparison.Ordinal));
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

        Assert.IsNotNull(invalidDefault);
        Assert.AreEqual("invalid enum", invalidMessage.Message);
        Assert.AreSame(inner, invalidWithInner.InnerException);
        Assert.IsTrue(retryDefault.Message.Contains("retry limit", StringComparison.OrdinalIgnoreCase));
        Assert.AreEqual("custom retry", retryMessage.Message);
        Assert.AreSame(inner, retryInner.InnerException);
        Assert.AreEqual("inner", retryInner.Message);
        Assert.AreEqual("custom retry with inner", retryMessageAndInner.Message);
        Assert.AreSame(inner, retryMessageAndInner.InnerException);
        Assert.AreEqual(retryDefault.Message, new RetryLimitExceededException((Exception)null!).Message);
    }

    [TestMethod]
    [TestCategory(TestTrait.Exploratory)]
    public void TestExceptionFormatsOnlyNonWhitespaceMessages()
    {
        var formatted = new TestException("failure details");
        var withInner = new TestException("inner failure", new InvalidOperationException("cause"));
        var empty = new TestException(string.Empty);
        var whitespace = new TestException("  ");

        Assert.IsTrue(formatted.Message.Contains("TEST FAILURE:", StringComparison.Ordinal));
        Assert.IsTrue(formatted.Message.Contains("failure details", StringComparison.Ordinal));
        Assert.IsInstanceOfType<InvalidOperationException>(withInner.InnerException);
        Assert.AreEqual(string.Empty, empty.Message);
        Assert.AreEqual(string.Empty, whitespace.Message);
    }
}