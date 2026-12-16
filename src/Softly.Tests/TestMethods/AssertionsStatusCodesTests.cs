namespace Softly.Tests.TestMethods;

[TestClass]
[TestCategory(TestTrait.Unit, TestTrait.HttpStatus)]
public sealed class AssertionsStatusCodesTests
{
    public TestContext TestContext { get; set; } = null!;

    [TestInitialize]
    public void InitializeSoftly() => SoftlyMSTestLifecycle.Initialize(TestContext);

    [TestCleanup]
    public void CleanupSoftly() => SoftlyMSTestLifecycle.Cleanup();

    [TestMethod]
    [TestCategory(TestTrait.Positive)]
    public void HttpStatusAssertionsCoverStatusClassesAndInclusiveRanges()
    {
        HttpStatusCode.Created.IsSuccessStatus("created is success");
        HttpStatusCode.MovedPermanently.IsRedirectionStatus("moved is redirect");
        HttpStatusCode.BadRequest.IsClientErrorStatus("bad request is client error");
        HttpStatusCode.InternalServerError.IsServerErrorStatus("500 is server error");
        HttpStatusCode.Accepted.IsStatusInRange(HttpStatusCode.OK, HttpStatusCode.NoContent, "inclusive status range");
    }

    [TestMethod]
    [TestCategory(TestTrait.Positive)]
    public void ExactStatusCodeEqualityPasses()
    {
        HttpStatusCode.Accepted.IsEqualTo(HttpStatusCode.Accepted, "same status");
    }

    [TestMethod]
    [TestCategory(TestTrait.Negative)]
    public void ExactStatusCodeEqualityFailsForDifferentStatuses()
    {
        using var scope = TestLogs.BeginScope(new TestContextLogWriter(TestContext));
        HttpStatusCode.OK.IsEqualTo(HttpStatusCode.Created, "different status");
        ((Action)scope.Log.ThrowIfFailed).ThrowsExactly<SoftlyException>("different status fails equality", new AssertionOptions { FailHard = true });
    }

    [TestMethod]
    [TestCategory(TestTrait.Positive)]
    public void SuccessRangeIncludesBothBoundaryCodes()
    {
        HttpStatusCode.OK.IsSuccessStatus("lower success boundary");
        HttpStatusCode.IMUsed.IsSuccessStatus("upper success boundary");
    }

    [TestMethod]
    [TestCategory(TestTrait.Negative)]
    public void SuccessRangeRejectsCodesOutsideItsClass()
    {
        using var scope = TestLogs.BeginScope(new TestContextLogWriter(TestContext));
        ((HttpStatusCode)199).IsSuccessStatus("below success class");
        HttpStatusCode.MultipleChoices.IsSuccessStatus("above success class");
        ((Action)scope.Log.ThrowIfFailed).ThrowsExactly<SoftlyException>("codes outside the success class fail", new AssertionOptions { FailHard = true });
    }

    [TestMethod]
    [TestCategory(TestTrait.Positive)]
    public void RedirectAndClientErrorUpperBoundariesAreIncluded()
    {
        ((HttpStatusCode)399).IsRedirectionStatus("last redirect status");
        ((HttpStatusCode)499).IsClientErrorStatus("last client error status");
    }

    [TestMethod]
    [TestCategory(TestTrait.Negative)]
    public void ServerErrorAssertionRejectsNonServerStatus()
    {
        using var scope = TestLogs.BeginScope(new TestContextLogWriter(TestContext));
        HttpStatusCode.BadRequest.IsServerErrorStatus("client status is not server error");
        ((Action)scope.Log.ThrowIfFailed).ThrowsExactly<SoftlyException>("client errors are not server errors", new AssertionOptions { FailHard = true });
    }

    [TestMethod]
    [TestCategory(TestTrait.Positive)]
    public void CustomStatusCodesAreComparedByNumericValue()
    {
        ((HttpStatusCode)218).IsStatusInRange((HttpStatusCode)210, (HttpStatusCode)220, "custom range");
    }

    [TestMethod]
    [TestCategory(TestTrait.Negative)]
    public void StatusRangeRejectsValueAboveMaximum()
    {
        using var scope = TestLogs.BeginScope(new TestContextLogWriter(TestContext));
        HttpStatusCode.NoContent.IsStatusInRange(HttpStatusCode.OK, HttpStatusCode.Created, "above range");
        ((Action)scope.Log.ThrowIfFailed).ThrowsExactly<SoftlyException>("code above the range fails", new AssertionOptions { FailHard = true });
    }

    [TestMethod]
    [TestCategory(TestTrait.Negative)]
    public void ReversedStatusRangeThrowsArgumentException()
    {
        ((Action)(() => HttpStatusCode.OK.IsStatusInRange(HttpStatusCode.Created, HttpStatusCode.OK, "reversed range")))
            .ThrowsExactly<ArgumentException>("reversed status range", new AssertionOptions { FailHard = true });
    }
}
