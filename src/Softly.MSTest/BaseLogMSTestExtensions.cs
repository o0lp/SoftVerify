namespace Softly.MSTest;

/// <summary>
/// Provides MSTest integration for Softly log aggregation.
/// </summary>
public static class BaseLogMSTestExtensions
{
    /// <summary>
    /// Fails the current MSTest when the log contains one or more failed soft assertions.
    /// </summary>
    /// <param name="log">The log containing assertion results.</param>
    public static void AssertAll(this BaseLog log)
    {
#if NET6_0_OR_GREATER
        ArgumentNullException.ThrowIfNull(log);
#else
        if (log is null)
        {
            throw new ArgumentNullException(nameof(log));
        }
#endif

        try
        {
            log.ThrowIfFailed();
        } catch (SoftlyException exception)
        {
            Assert.Fail(exception.Message);
        }
    }
}
