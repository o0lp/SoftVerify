namespace SoftVerify.MSTest.Setup;

[TestClass]
public class BaseTest
{
    /// <summary>
    /// Cleans up the test environment after test execution.
    /// Evaluates the test outcome, processes log entries, and throws exceptions for failures.
    /// </summary>
    [TestCleanup]
    public void TestCleanup()
    {
        var summary = Assertions.TakeSummary();
        Assert.AreEqual(0, summary.Failed, $"{summary.Failed} soft assertion(s) failed.");
    }
}
