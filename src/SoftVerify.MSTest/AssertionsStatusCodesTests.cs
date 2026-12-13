using SoftVerify.Logging;
using SoftAssertions = SoftVerify.Assertions.Assertions;

namespace SoftVerify.MSTest;

[TestClass]
[TestCategory("Assertions.HttpStatus")]
public sealed class AssertionsStatusCodesTests
{
    [TestMethod]
    public void HttpStatusAssertionsCoverStatusClassesAndInclusiveRanges()
    {
        var log = new BaseLog(output: TextWriter.Null);
        SoftAssertions.Verify(System.Net.HttpStatusCode.Created, log).IsSuccess("created is success");
        SoftAssertions.Verify(System.Net.HttpStatusCode.MovedPermanently, log).IsRedirection("moved is redirect");
        SoftAssertions.Verify(System.Net.HttpStatusCode.BadRequest, log).IsClientError("bad request is client error");
        SoftAssertions.Verify(System.Net.HttpStatusCode.InternalServerError, log).IsServerError("500 is server error");
        SoftAssertions.Verify(System.Net.HttpStatusCode.Accepted, log).IsInRange(
            System.Net.HttpStatusCode.OK, System.Net.HttpStatusCode.NoContent, "inclusive status range");

        Assert.AreEqual(0, log.FailCount);
    }
}