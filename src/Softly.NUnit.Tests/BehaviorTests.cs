using Softly.Exceptions;
using Softly.Logging;
using Softly.TestCatalog;

namespace Softly.NUnit.Tests;

public sealed class BehaviorTests
{
    [Test]
    public void InvertedRangeThrowsForNumbers() =>
        Assert.Throws<ArgumentException>(() => Assertions.Verify(5, new BaseLog()).IsInRange(10, 1));

    [Test]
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

    [Test]
    public void FailHardThrowsImmediatelyAndStillLogsTheFailure()
    {
        var log = new BaseLog();

        Assert.Throws<SoftlyException>(() => Assertions.Verify(1, log, failHard: true).Equals(2));

        Assert.That(log.AssertionFailCount, Is.EqualTo(1));
    }

    [Test]
    public void ThrowIfFailedListsEveryFailureAndNoPasses()
    {
        var log = new BaseLog();
        Assertions.Verify(1, log).Equals(2, "first");
        Assertions.Verify(3, log).Equals(3, "second");
        Assertions.Verify("a", log).Equals("b", "third");

        var ex = Assert.Throws<SoftlyException>(log.ThrowIfFailed)!;

        Assert.That(ex.Message, Does.Contain("first").And.Contain("third"));
        Assert.That(log.PassCount, Is.EqualTo(1));
        Assert.That(log.AssertionFailCount, Is.EqualTo(2));
    }

    [Test]
    public void ThrowIfFailedDoesNothingWhenAllAssertionsPass()
    {
        var log = new BaseLog();
        Assertions.Verify(1, log).Equals(1);

        Assert.DoesNotThrow(log.ThrowIfFailed);
    }

    [Test]
    public void EmptyLogHasNoFailures()
    {
        var log = new BaseLog();

        Assert.Multiple(() =>
        {
            Assert.That(log.AssertionFailCount, Is.Zero);
            Assert.That(log.PassCount, Is.Zero);
            Assert.That(log.FailCount, Is.Zero);
        });
    }

    [Test]
    public void ExplicitMessageAppearsInTheReport()
    {
        var log = new BaseLog();
        Assertions.Verify(1, log).Equals(2, "order total matches");

        Assert.That(log.ToReport(), Does.Contain("order total matches"));
    }

    [Test]
    public void MissingMessageIsDescribedFromTheAssertion()
    {
        var log = new BaseLog();
        Assertions.Verify("a", log).Equals("b");

        Assert.That(log.ToReport(), Is.Not.Empty);
        Assert.That(log.AssertionFailCount, Is.EqualTo(1));
    }

    [TestCase("password=hunter2")]
    [TestCase("client_secret=abc123")]
    [TestCase("pw=letmein")]
    public void SensitiveQueryValuesAreRedactedFromReports(string secret)
    {
        var log = new BaseLog();
        var value = secret.Split('=')[1];
        Assertions.Verify($"https://x.test/?{secret}", log).Equals("nothing", "url check");

        Assert.That(log.ToReport(), Does.Not.Contain(value));
    }

    [Test]
    public void OnFailureHookReceivesEachFailure()
    {
        var seen = new List<AssertionFailure>();
        var log = new BaseLog(assertionOptions: new AssertionOptions { OnFailure = seen.Add });

        Assertions.Verify(1, log).Equals(2, "one");
        Assertions.Verify(2, log).Equals(2, "two");
        Assertions.Verify(3, log).Equals(4, "three");

        Assert.That(seen.Select(f => f.Message), Is.EqualTo(new[] { "one", "three" }));
    }

    [Test]
    public void ThrowingOnFailureHookDoesNotBreakTheAssertion()
    {
        var log = new BaseLog(assertionOptions: new AssertionOptions { OnFailure = _ => throw new InvalidOperationException("hook") });

        Assertions.Verify(1, log).Equals(2, "one");

        Assert.That(log.AssertionFailCount, Is.EqualTo(1));
        Assert.That(log.WarningCount, Is.GreaterThan(0));
    }

    [Test]
    public void SoftThrowsOnceAfterRunningEveryAssertion()
    {
        var log = new BaseLog();

        var ex = Assert.Throws<SoftlyException>(() => Assertions.Soft(() =>
        {
            Assertions.Verify(1, log).Equals(2, "a");
            Assertions.Verify(1, log).Equals(3, "b");
        }, null, log))!;

        Assert.That(ex.Message, Does.Contain("a").And.Contain("b"));
    }

    [Test]
    public void SoftDoesNotThrowWhenEverythingPasses()
    {
        var log = new BaseLog();

        Assert.DoesNotThrow(() => Assertions.Soft(() => Assertions.Verify(1, log).Equals(1), null, log));
    }

    [Test]
    public void SoftRecordsUnexpectedExceptionsAsFailures()
    {
        var log = new BaseLog();

        Assert.Throws<SoftlyException>(() => Assertions.Soft(() => throw new InvalidOperationException("boom"), null, log));

        Assert.That(log.FailCount, Is.GreaterThan(0));
    }

    [Test]
    public void SoftAsyncThrowsAfterAwaitedFailures()
    {
        var log = new BaseLog();

        Assert.ThrowsAsync<SoftlyException>(() => Assertions.SoftAsync(async () =>
        {
            await Task.Yield();
            Assertions.Verify(1, log).Equals(2, "late");
        }, null, log));
    }

    [Test]
    public async Task EventuallySucceedsOnceConditionBecomesTrue()
    {
        var log = new BaseLog();
        var calls = 0;

        await Assertions.EventuallyAsync(() => ++calls >= 3, TimeSpan.FromSeconds(5), "ready", TimeSpan.FromMilliseconds(5), log);

        Assert.That(log.AssertionFailCount, Is.Zero);
        Assert.That(calls, Is.GreaterThanOrEqualTo(3));
    }

    [Test]
    public async Task EventuallyFailsWhenTheTimeoutExpires()
    {
        var log = new BaseLog();

        await Assertions.EventuallyAsync(() => false, TimeSpan.FromMilliseconds(50), "never", TimeSpan.FromMilliseconds(5), log);

        Assert.That(log.AssertionFailCount, Is.EqualTo(1));
    }

    [Test]
    public async Task EventuallyReportsTheLastErrorWhenTheConditionThrows()
    {
        var log = new BaseLog();

        await Assertions.EventuallyAsync((Func<bool>)(() => throw new InvalidOperationException("not yet")), TimeSpan.FromMilliseconds(50), "throws", TimeSpan.FromMilliseconds(5), log);

        Assert.That(log.ToReport(), Does.Contain("not yet"));
    }

    [Test]
    public void EventuallyHonoursCancellation()
    {
        using var cts = new CancellationTokenSource();
        cts.Cancel();

        Assert.CatchAsync<OperationCanceledException>(() =>
            Assertions.EventuallyAsync(async () =>
            {
                await Task.Yield();
                return false;
            }, TimeSpan.FromSeconds(5), "cancel", null, new BaseLog(), cancellationToken: cts.Token));
    }

    [Test]
    public async Task AsyncAssertionsAreIsolatedPerLog()
    {
        var logs = Enumerable.Range(0, 20).Select(_ => new BaseLog()).ToArray();

        await Task.WhenAll(logs.Select(async (log, i) =>
        {
            await Task.Yield();
            Assertions.Verify(i, log).Equals(i % 2 == 0 ? i : -1);
        }));

        Assert.That(logs.Count(l => l.AssertionFailCount == 1), Is.EqualTo(10));
        Assert.That(logs.Count(l => l.PassCount == 1), Is.EqualTo(10));
    }

    [Test]
    public void AssumeInconclusiveIsRaisedWhenConditionIsFalse() =>
        Assert.Throws<InconclusiveException>(() => SoftlyAssume.That(false, "not applicable"));

    [Test]
    public void AssumeContinuesWhenConditionIsTrue() =>
        Assert.DoesNotThrow(() => SoftlyAssume.That(true, "applicable"));

    [Test]
    public void CatalogContainsThousandsOfScenarios() =>
        Assert.That(SharedCases.All.Count, Is.GreaterThan(1000));
}
