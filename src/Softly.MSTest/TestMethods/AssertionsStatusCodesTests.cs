namespace Softly.MSTest.TestMethods;

[TestClass]
[TestCategory(TestTrait.Unit, TestTrait.HttpStatus)]
public sealed class AssertionsStatusCodesTests
{
    [TestMethod]
    [TestCategory(TestTrait.Positive)]
    public void HttpStatusAssertionsCoverStatusClassesAndInclusiveRanges()
    {
        var log = new BaseLog(output: TextWriter.Null);
        Assertions.Verify(HttpStatusCode.Created, log).IsSuccess("created is success");
        Assertions.Verify(HttpStatusCode.MovedPermanently, log).IsRedirection("moved is redirect");
        Assertions.Verify(HttpStatusCode.BadRequest, log).IsClientError("bad request is client error");
        Assertions.Verify(HttpStatusCode.InternalServerError, log).IsServerError("500 is server error");
        Assertions.Verify(HttpStatusCode.Accepted, log).IsInRange(
            HttpStatusCode.OK, HttpStatusCode.NoContent, "inclusive status range");

        Assert.AreEqual(0, log.FailCount);
    }

    [TestMethod]
    [TestCategory(TestTrait.Positive)]
    public void ExactStatusCodeEqualityPasses()
    {
        var log = new BaseLog(output: TextWriter.Null);

        Assertions.Verify(HttpStatusCode.Accepted, log).Equals(HttpStatusCode.Accepted, "same status");

        Assert.AreEqual(0, log.FailCount);
    }

    [TestMethod]
    [TestCategory(TestTrait.Negative)]
    public void ExactStatusCodeEqualityFailsForDifferentStatuses()
    {
        var log = new BaseLog(output: TextWriter.Null);

        Assertions.Verify(HttpStatusCode.OK, log).Equals(HttpStatusCode.Created, "different status");

        Assert.AreEqual(1, log.FailCount);
    }

    [TestMethod]
    [TestCategory(TestTrait.Positive)]
    public void SuccessRangeIncludesBothBoundaryCodes()
    {
        var log = new BaseLog(output: TextWriter.Null);

        Assertions.Verify(HttpStatusCode.OK, log).IsSuccess("lower success boundary");
        Assertions.Verify(HttpStatusCode.IMUsed, log).IsSuccess("upper success boundary");

        Assert.AreEqual(0, log.FailCount);
    }

    [TestMethod]
    [TestCategory(TestTrait.Negative)]
    public void SuccessRangeRejectsCodesOutsideItsClass()
    {
        var log = new BaseLog(output: TextWriter.Null);

        Assertions.Verify((System.Net.HttpStatusCode)199, log).IsSuccess("below success class");
        Assertions.Verify(HttpStatusCode.MultipleChoices, log).IsSuccess("above success class");

        Assert.AreEqual(2, log.FailCount);
    }

    [TestMethod]
    [TestCategory(TestTrait.Positive)]
    public void RedirectAndClientErrorUpperBoundariesAreIncluded()
    {
        var log = new BaseLog(output: TextWriter.Null);

        Assertions.Verify((System.Net.HttpStatusCode)399, log).IsRedirection("last redirect status");
        Assertions.Verify((System.Net.HttpStatusCode)499, log).IsClientError("last client error status");

        Assert.AreEqual(0, log.FailCount);
    }

    [TestMethod]
    [TestCategory(TestTrait.Negative)]
    public void ServerErrorAssertionRejectsNonServerStatus()
    {
        var log = new BaseLog(output: TextWriter.Null);

        Assertions.Verify(HttpStatusCode.BadRequest, log).IsServerError("client status is not server error");

        Assert.AreEqual(1, log.FailCount);
    }

    [TestMethod]
    [TestCategory(TestTrait.Positive)]
    public void CustomStatusCodesAreComparedByNumericValue()
    {
        var log = new BaseLog(output: TextWriter.Null);

        Assertions.Verify((System.Net.HttpStatusCode)218, log).IsInRange((System.Net.HttpStatusCode)210, (System.Net.HttpStatusCode)220, "custom range");

        Assert.AreEqual(0, log.FailCount);
    }

    [TestMethod]
    [TestCategory(TestTrait.Negative)]
    public void StatusRangeRejectsValueAboveMaximum()
    {
        var log = new BaseLog(output: TextWriter.Null);

        Assertions.Verify(HttpStatusCode.NoContent, log).IsInRange(HttpStatusCode.OK, HttpStatusCode.Created, "above range");

        Assert.AreEqual(1, log.FailCount);
    }

    [TestMethod]
    [TestCategory(TestTrait.Negative)]
    public void ReversedStatusRangeThrowsArgumentException()
    {
        var assertion = Assertions.Verify(HttpStatusCode.OK, new BaseLog(output: TextWriter.Null));

        Assert.ThrowsExactly<ArgumentException>(() => assertion.IsInRange(HttpStatusCode.Created, HttpStatusCode.OK, "reversed range"));
    }
}