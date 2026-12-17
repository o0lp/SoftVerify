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

    private sealed class FailingTest(ITestOutputHelper output) : SoftlyXUnitTest(output)
    {
        public void RecordFailures() => "a".IsEqualTo("b", "inner failure");
    }
}
