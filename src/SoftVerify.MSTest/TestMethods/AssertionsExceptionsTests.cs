using SoftVerify.MSTest.Setup;

namespace SoftVerify.MSTest.TestMethods;

[TestClass]
[TestCategory(TestTrait.Unit, TestTrait.Exceptions)]
public sealed class AssertionsExceptionsTests
{
    [TestMethod]
    [TestCategory(TestTrait.Negative)]
    public async Task ExceptionAssertionsSupportSyncAsyncAndExactTypes()
    {
        var log = new BaseLog(output: TextWriter.Null);
        var syncException = Throws<ArgumentException>(
            () => throw new ArgumentNullException("name"), log, "derived exception accepted");
        var asyncException = await ThrowsAsync<InvalidOperationException>(
            () => Task.FromException(new InvalidOperationException("async")), log, "expected async exception");

        Assert.IsInstanceOfType<ArgumentNullException>(syncException);
        Assert.AreEqual("async", asyncException?.Message);
        Assert.AreEqual(0, log.FailCount);

        var mismatchLog = new BaseLog(output: TextWriter.Null);
        var mismatch = Throws<ArgumentException>(
            () => throw new ArgumentNullException("name"), mismatchLog, "exact type", exactType: true);
        Assert.IsNull(mismatch);
        Assert.AreEqual(1, mismatchLog.FailCount);

        var missingLog = new BaseLog(output: TextWriter.Null);
        Throws<InvalidOperationException>(() => { }, missingLog, "missing exception");
        Assert.AreEqual(1, missingLog.FailCount);
    }

    [TestMethod]
    [TestCategory(TestTrait.Positive)]
    public void SyncThrowsAcceptsExactExpectedType()
    {
        var log = new BaseLog(output: TextWriter.Null);

        var exception = Throws<InvalidOperationException>(
            () => throw new InvalidOperationException("expected"), log, "exact type");

        Assert.AreEqual("expected", exception?.Message);
        Assert.AreEqual(0, log.FailCount);
    }

    [TestMethod]
    [TestCategory(TestTrait.Negative)]
    public void SyncThrowsRejectsDerivedTypeWhenExactTypeRequested()
    {
        var log = new BaseLog(output: TextWriter.Null);

        var exception = Throws<ArgumentException>(
            () => throw new ArgumentNullException("name"), log, "reject derived", exactType: true);

        Assert.IsNull(exception);
        Assert.AreEqual(1, log.FailCount);
    }

    [TestMethod]
    [TestCategory(TestTrait.Negative)]
    public void SyncThrowsRejectsUnexpectedExceptionType()
    {
        var log = new BaseLog(output: TextWriter.Null);

        var exception = Throws<ArgumentException>(
            () => throw new InvalidOperationException(), log, "wrong exception");

        Assert.IsNull(exception);
        Assert.AreEqual(1, log.FailCount);
    }

    [TestMethod]
    [TestCategory(TestTrait.Negative)]
    public void SyncThrowsFailsWhenActionDoesNotThrow()
    {
        var log = new BaseLog(output: TextWriter.Null);

        var exception = Throws<InvalidOperationException>(() => { }, log, "no exception");

        Assert.IsNull(exception);
        Assert.AreEqual(1, log.FailCount);
    }

    [TestMethod]
    [TestCategory(TestTrait.Negative)]
    public void SyncThrowsHonorsFailHard()
    {
        var log = new BaseLog(output: TextWriter.Null);

        Assert.ThrowsExactly<SoftAssertionException>(() =>
            Throws<InvalidOperationException>(() => { }, log, "hard missing exception", failHard: true));

        Assert.AreEqual(1, log.FailCount);
    }

    [TestMethod]
    [TestCategory(TestTrait.Positive)]
    public async Task AsyncThrowsAcceptsExactExpectedType()
    {
        var log = new BaseLog(output: TextWriter.Null);

        var exception = await ThrowsAsync<InvalidOperationException>(
            () => Task.FromException(new InvalidOperationException("async expected")), log, "async exact type");

        Assert.AreEqual("async expected", exception?.Message);
        Assert.AreEqual(0, log.FailCount);
    }

    [TestMethod]
    [TestCategory(TestTrait.Negative)]
    public async Task AsyncThrowsRejectsUnexpectedExceptionType()
    {
        var log = new BaseLog(output: TextWriter.Null);

        var exception = await ThrowsAsync<ArgumentException>(
            () => Task.FromException(new InvalidOperationException()), log, "async wrong type");

        Assert.IsNull(exception);
        Assert.AreEqual(1, log.FailCount);
    }

    [TestMethod]
    [TestCategory(TestTrait.Negative)]
    public async Task AsyncThrowsFailsWhenActionCompletesNormally()
    {
        var log = new BaseLog(output: TextWriter.Null);

        var exception = await ThrowsAsync<InvalidOperationException>(() => Task.CompletedTask, log, "async no exception");

        Assert.IsNull(exception);
        Assert.AreEqual(1, log.FailCount);
    }

    [TestMethod]
    [TestCategory(TestTrait.Negative)]
    public void NullSyncActionIsRejectedImmediately()
    {
        var log = new BaseLog(output: TextWriter.Null);

        Assert.ThrowsExactly<ArgumentNullException>(() => Throws<InvalidOperationException>(null!, log, "null action"));
        Assert.AreEqual(0, log.Count);
    }
}