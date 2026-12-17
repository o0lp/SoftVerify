using Softly.Exceptions;
using Softly.Logging;
using Softly.XUnit.V3;

namespace Softly.XUnit.V3.Tests;

public sealed class XUnitAdapterTests : SoftlyXUnitTest
{
    private readonly ITestOutputHelper _output;

    public XUnitAdapterTests(ITestOutputHelper output) : base(output) => _output = output;

    [Fact]
    public void AmbientExtensionsRecordToTheTestLog()
    {
        "ready".IsEqualTo("ready");

        Assert.Equal(1, Logging.PassCount);
    }

    [Fact]
    public async Task AmbientLogFlowsAcrossAwaits()
    {
        await Task.Delay(1, TestContext.Current.CancellationToken);
        "ready".IsEqualTo("ready");

        Assert.Equal(1, Logging.PassCount);
    }

    [Fact]
    public void DisposeThrowsWhenAssertionsFailedAndRestoresThePreviousLog()
    {
        var outer = TestLogs.Log;
        var inner = new FailingTest(_output);
        inner.RecordFailures();

        var exception = Assert.Throws<SoftlyException>(inner.Dispose);

        Assert.Contains("inner failure", exception.Message);
        Assert.Same(outer, TestLogs.Log);
        inner.Dispose();
    }

    [Fact]
    public async Task AsyncDisposalRunsCleanupAndChecksFailuresAndRestoresThePreviousLog()
    {
        var outer = TestLogs.Log;
        var inner = new AsyncTest(_output);
        IAsyncDisposable lifetime = inner;

        var disposal = lifetime.DisposeAsync();

        Assert.Same(outer, TestLogs.Log);
        var exception = await Assert.ThrowsAsync<SoftlyException>(async () => await disposal);
        Assert.Contains("async cleanup failure", exception.Message);
        Assert.True(inner.CleanupRan);
        Assert.True(inner.AmbientLogMatches);
        Assert.Same(outer, TestLogs.Log);
        await lifetime.DisposeAsync();
    }

    [Fact]
    public async Task AsyncCleanupExceptionStillFinalizesSoftAssertions()
    {
        var outer = TestLogs.Log;
        var inner = new ThrowingAsyncTest(_output);
        inner.RecordFailure();

        var disposal = inner.DisposeAsync();

        Assert.Same(outer, TestLogs.Log);
        var exception = await Assert.ThrowsAsync<SoftlyException>(async () => await disposal);
        Assert.Contains("pending failure", exception.Message);
        Assert.Same(outer, TestLogs.Log);
    }

    [Fact]
    public void WriteAndInfoReachTestOutputInOrder()
    {
        var start = _output.Output.Length;
        using (var inner = new OutputTest(_output))
        {
            inner.WriteMessages();
        }

        Assert.Equal($"first second{Environment.NewLine}third{Environment.NewLine}last", _output.Output[start..]);
    }

    private sealed class FailingTest(ITestOutputHelper output) : SoftlyXUnitTest(output)
    {
        public void RecordFailures() => "a".IsEqualTo("b", "inner failure");
    }

    private sealed class AsyncTest(ITestOutputHelper output) : SoftlyXUnitTest(output), IAsyncLifetime
    {
        public bool CleanupRan { get; private set; }
        public bool AmbientLogMatches { get; private set; }

        public ValueTask InitializeAsync() => ValueTask.CompletedTask;

        protected override async ValueTask OnDisposeAsync()
        {
            await Task.Yield();
            CleanupRan = true;
            AmbientLogMatches = ReferenceEquals(TestLogs.Log, Logging);
            "a".IsEqualTo("b", "async cleanup failure");
        }
    }

    private sealed class OutputTest(ITestOutputHelper output) : SoftlyXUnitTest(output)
    {
        public void WriteMessages()
        {
            Logging.Write("first ");
            Logging.Info("second");
            Logging.WriteLine("third");
            Logging.Write("last");
        }
    }

    private sealed class ThrowingAsyncTest(ITestOutputHelper output) : SoftlyXUnitTest(output)
    {
        public void RecordFailure() => "a".IsEqualTo("b", "pending failure");

        protected override async ValueTask OnDisposeAsync()
        {
            await Task.Yield();
            throw new InvalidOperationException("cleanup failed");
        }
    }
}
