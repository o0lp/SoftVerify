using Softly.Exceptions;
using Softly.Logging;
using Softly.TestCatalog;

namespace Softly.XUnit.Tests;

public sealed class BehaviorTests
{
#if XUNIT_V3
    private static CancellationToken Token => TestContext.Current.CancellationToken;
#else
    private static CancellationToken Token => CancellationToken.None;
#endif

    [Fact]
    public void InvertedRangeThrowsForNumbers() =>
        Assert.Throws<ArgumentException>(() => Assertions.Verify(5, new BaseLog()).IsInRange(10, 1));

    [Fact]
    public void NullArgumentsAreRejected()
    {
        var log = new BaseLog();
        Assert.Throws<ArgumentNullException>(() => Assertions.Verify("a", log).Contains(null!));
        Assert.Throws<ArgumentNullException>(() => Assertions.Verify("a", log).StartsWith(null!));
        Assert.Throws<ArgumentNullException>(() => Assertions.Verify("a", log).EndsWith(null!));
        Assert.Throws<ArgumentNullException>(() => Assertions.Verify("a", log).Matches(null!));
        Assert.Throws<ArgumentNullException>(() => Assertions.Verify<int>([1], log).AllSatisfy(null!));
        Assert.Throws<ArgumentNullException>(() => Assertions.VerifyEnums(Color.Red, log).IsOneOf(null!));
    }

    [Fact]
    public void FailHardThrowsImmediatelyAndStillLogsTheFailure()
    {
        var log = new BaseLog();

        Assert.Throws<SoftlyException>(() => Assertions.Verify(1, log, failHard: true).Equals(2));

        Assert.Equal(1, log.AssertionFailCount);
    }

    [Fact]
    public void ThrowIfFailedListsEveryFailureAndNoPasses()
    {
        var log = new BaseLog();
        Assertions.Verify(1, log).Equals(2, "first");
        Assertions.Verify(3, log).Equals(3, "second");
        Assertions.Verify("a", log).Equals("b", "third");

        var ex = Assert.Throws<SoftlyException>(log.ThrowIfFailed);

        Assert.Contains("first", ex.Message);
        Assert.Contains("third", ex.Message);
        Assert.Equal(1, log.PassCount);
        Assert.Equal(2, log.AssertionFailCount);
    }

    [Fact]
    public void ThrowIfFailedDoesNothingWhenAllAssertionsPass()
    {
        var log = new BaseLog();
        Assertions.Verify(1, log).Equals(1);

        log.ThrowIfFailed();
    }

    [Fact]
    public void EmptyLogHasNoFailures()
    {
        var log = new BaseLog();

        Assert.Equal(0, log.AssertionFailCount);
        Assert.Equal(0, log.PassCount);
        Assert.Equal(0, log.FailCount);
    }

    [Fact]
    public void ExplicitMessageAppearsInTheReport()
    {
        var log = new BaseLog();
        Assertions.Verify(1, log).Equals(2, "order total matches");

        Assert.Contains("order total matches", log.ToReport());
    }

    [Fact]
    public void MissingMessageIsDescribedFromTheAssertion()
    {
        var log = new BaseLog();
        Assertions.Verify("a", log).Equals("b");

        Assert.NotEmpty(log.ToReport());
        Assert.Equal(1, log.AssertionFailCount);
    }

    [Theory]
    [InlineData("password=hunter2")]
    [InlineData("client_secret=abc123")]
    [InlineData("pw=letmein")]
    public void SensitiveQueryValuesAreRedactedFromReports(string secret)
    {
        var log = new BaseLog();
        var value = secret.Split('=')[1];
        Assertions.Verify($"https://x.test/?{secret}", log).Equals("nothing", "url check");

        Assert.DoesNotContain(value, log.ToReport());
    }

    [Fact]
    public void OnFailureHookReceivesEachFailure()
    {
        var seen = new List<AssertionFailure>();
        var log = new BaseLog(assertionOptions: new AssertionOptions { OnFailure = seen.Add });

        Assertions.Verify(1, log).Equals(2, "one");
        Assertions.Verify(2, log).Equals(2, "two");
        Assertions.Verify(3, log).Equals(4, "three");

        Assert.Equal(["one", "three"], seen.Select(f => f.Message));
    }

    [Fact]
    public void ThrowingOnFailureHookDoesNotBreakTheAssertion()
    {
        var log = new BaseLog(assertionOptions: new AssertionOptions { OnFailure = _ => throw new InvalidOperationException("hook") });

        Assertions.Verify(1, log).Equals(2, "one");

        Assert.Equal(1, log.AssertionFailCount);
        Assert.True(log.WarningCount > 0);
    }

    [Fact]
    public void SoftThrowsOnceAfterRunningEveryAssertion()
    {
        var log = new BaseLog();

        var ex = Assert.Throws<SoftlyException>(() => Assertions.Soft(() =>
        {
            Assertions.Verify(1, log).Equals(2, "a");
            Assertions.Verify(1, log).Equals(3, "b");
        }, null, log));

        Assert.Contains("a", ex.Message);
        Assert.Contains("b", ex.Message);
    }

    [Fact]
    public void SoftDoesNotThrowWhenEverythingPasses()
    {
        var log = new BaseLog();

        Assertions.Soft(() => Assertions.Verify(1, log).Equals(1), null, log);

        Assert.Equal(1, log.PassCount);
    }

    [Fact]
    public void SoftRecordsUnexpectedExceptionsAsFailures()
    {
        var log = new BaseLog();

        Assert.Throws<SoftlyException>(() => Assertions.Soft(() => throw new InvalidOperationException("boom"), null, log));

        Assert.True(log.FailCount > 0);
    }

    [Fact]
    public async Task SoftAsyncThrowsAfterAwaitedFailures()
    {
        var log = new BaseLog();

        await Assert.ThrowsAsync<SoftlyException>(() => Assertions.SoftAsync(async () =>
        {
            await Task.Yield();
            Assertions.Verify(1, log).Equals(2, "late");
        }, null, log));
    }

    [Fact]
    public async Task EventuallySucceedsOnceConditionBecomesTrue()
    {
        var log = new BaseLog();
        var calls = 0;

        await Assertions.EventuallyAsync(() => ++calls >= 3, TimeSpan.FromSeconds(5), "ready", TimeSpan.FromMilliseconds(5), log, cancellationToken: Token);

        Assert.Equal(0, log.AssertionFailCount);
        Assert.True(calls >= 3);
    }

    [Fact]
    public async Task EventuallyFailsWhenTheTimeoutExpires()
    {
        var log = new BaseLog();

        await Assertions.EventuallyAsync(() => false, TimeSpan.FromMilliseconds(50), "never", TimeSpan.FromMilliseconds(5), log, cancellationToken: Token);

        Assert.Equal(1, log.AssertionFailCount);
    }

    [Fact]
    public async Task EventuallyReportsTheLastErrorWhenTheConditionThrows()
    {
        var log = new BaseLog();

        await Assertions.EventuallyAsync((Func<bool>)(() => throw new InvalidOperationException("not yet")), TimeSpan.FromMilliseconds(50), "throws", TimeSpan.FromMilliseconds(5), log, cancellationToken: Token);

        Assert.Contains("not yet", log.ToReport());
    }

    [Fact]
    public async Task EventuallyHonoursCancellation()
    {
        using var cts = new CancellationTokenSource();
        await cts.CancelAsync();

        await Assert.ThrowsAnyAsync<OperationCanceledException>(() =>
            Assertions.EventuallyAsync(async () =>
            {
                await Task.Yield();
                return false;
            }, TimeSpan.FromSeconds(5), "cancel", null, new BaseLog(), cancellationToken: cts.Token));
    }

    [Fact]
    public async Task AsyncAssertionsAreIsolatedPerLog()
    {
        var logs = Enumerable.Range(0, 20).Select(_ => new BaseLog()).ToArray();

        await Task.WhenAll(logs.Select(async (log, i) =>
        {
            await Task.Yield();
            Assertions.Verify(i, log).Equals(i % 2 == 0 ? i : -1);
        }));

        Assert.Equal(10, logs.Count(l => l.AssertionFailCount == 1));
        Assert.Equal(10, logs.Count(l => l.PassCount == 1));
    }

    [Fact]
    public void CatalogContainsThousandsOfScenarios() =>
        Assert.True(SharedCases.All.Count > 1000);
}
