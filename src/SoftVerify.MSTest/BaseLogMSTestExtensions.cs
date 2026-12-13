using Microsoft.VisualStudio.TestTools.UnitTesting;
using SoftVerify.Exceptions;
using SoftVerify.Logging;

namespace SoftVerify.MSTest;

/// <summary>
/// Provides MSTest integration for SoftVerify log aggregation.
/// </summary>
public static class BaseLogMSTestExtensions
{
    /// <summary>
    /// Fails the current MSTest when the log contains one or more failed soft assertions.
    /// </summary>
    /// <param name="log">The log containing assertion results.</param>
    public static void AssertAll(this BaseLog log)
    {
        ArgumentNullException.ThrowIfNull(log);

        try
        {
            log.ThrowIfFailed();
        } catch (SoftAssertionException exception)
        {
            Assert.Fail(exception.Message);
        }
    }
}
