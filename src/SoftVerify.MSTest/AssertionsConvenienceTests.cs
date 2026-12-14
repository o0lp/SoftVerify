namespace SoftVerify.MSTest;

[TestClass]
[TestCategory("Verify")]
public sealed class AssertionsConvenienceTests
{
    [TestMethod]
    public void VerifyUsesTheCurrentTestLogWithoutAnExplicitLogger()
    {
        Verify("actual").Equals("actual", "string assertion");
        Verify(42).Equals(42, "integer assertion");
        Verify([1, 2, 3]).HasCount(3, "sequence assertion");
    }

    [TestMethod]
    public async Task ExceptionAssertionsUseTheCurrentTestLogWithoutAnExplicitLogger()
    {
        var exception = await ThrowsAsync<InvalidOperationException>(
            () => Task.FromException(new InvalidOperationException("expected")),
            "expected async exception");

        Assert.AreEqual("expected", exception?.Message);
    }
}