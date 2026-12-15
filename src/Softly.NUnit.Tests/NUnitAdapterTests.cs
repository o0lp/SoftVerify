using Softly.Exceptions;
using Softly.Logging;

namespace Softly.NUnit.Tests;

public sealed class NUnitAdapterTests : SoftlyNUnitTest
{
    [Test]
    public void AmbientExtensionsRecordToTheTestLog()
    {
        const int status = 200;

        status.IsEqualTo(200);
        "ready".IsEqualTo("ready");

        Assert.That(Logging.PassCount, Is.EqualTo(2));
        Assert.That(Logging.AssertionFailCount, Is.EqualTo(0));
    }

}

public sealed class NUnitLifecycleTests
{
    [Test]
    public void AssertionsKeepRunningAfterAFailureAndCleanupFailsTheTest()
    {
        var log = SoftlyNUnitLifecycle.Initialize();
        try
        {
            "a".IsEqualTo("b", "first");
            "c".IsEqualTo("d", "second");
            Assert.That(log.AssertionFailCount, Is.EqualTo(2));
        } finally
        {
            var exception = Assert.Throws<AssertionException>(SoftlyNUnitLifecycle.Cleanup);
            Assert.That(exception!.Message, Does.Contain("first").And.Contain("second"));
        }
    }

    [Test]
    public void InitializingTwiceIsRejectedAndCleanupWithoutInitializeIsIgnored()
    {
        SoftlyNUnitLifecycle.Initialize();
        try
        {
            Assert.Throws<InvalidOperationException>(() => SoftlyNUnitLifecycle.Initialize());
        } finally
        {
            SoftlyNUnitLifecycle.Cleanup();
        }

        Assert.DoesNotThrow(SoftlyNUnitLifecycle.Cleanup);
    }

    [Test]
    [NonParallelizable]
    public void LogFileIsAttachedWhenEnabled()
    {
        var directory = Path.Combine(Path.GetTempPath(), $"Softly-{Guid.NewGuid():N}");
        var previousDirectory = SoftlyLogFiles.Directory;
        SoftlyLogFiles.Directory = directory;
        SoftlyLogFiles.Enabled = true;
        try
        {
            SoftlyNUnitLifecycle.Initialize();
            "x".IsEqualTo("x", "file content");
            SoftlyNUnitLifecycle.Cleanup();

            var file = Directory.GetFiles(directory, "*.txt").Single();
            Assert.That(File.ReadAllText(file), Does.Contain("file content"));
        } finally
        {
            SoftlyLogFiles.Enabled = null;
            SoftlyLogFiles.Directory = previousDirectory;
            if (Directory.Exists(directory))
            {
                Directory.Delete(directory, true);
            }
        }
    }
}
