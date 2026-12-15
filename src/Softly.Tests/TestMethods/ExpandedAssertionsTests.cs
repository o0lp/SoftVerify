namespace Softly.Tests.TestMethods;

[TestClass]
[TestCategory(TestTrait.Unit)]
public sealed class ExpandedAssertionsTests
{
    private static BaseLog NewLog() => new();

    private static void AssertCounts(BaseLog log, int passes, int failures)
    {
        Assert.AreEqual(passes, log.PassCount, "pass count");
        Assert.AreEqual(failures, log.AssertionFailCount, "fail count");
    }

    [TestMethod]
    public void MessageIsOptionalAndDescribedFromTheAssertion()
    {
        var log = NewLog();
        Assertions.Verify(5, log).Equals(6);
        Assertions.Verify("abc", log).Equals("abc");

        AssertCounts(log, 1, 1);
        Assert.IsFalse(log.ToReport().Contains("Assertion:  ", StringComparison.Ordinal));
    }

    [TestMethod]
    public void StatusCodeHelpersPassAndFail()
    {
        var log = NewLog();
        Assertions.Verify(HttpStatusCode.OK, log).IsOk();
        Assertions.Verify(HttpStatusCode.Created, log).IsCreated();
        Assertions.Verify(HttpStatusCode.NoContent, log).IsNoContent();
        Assertions.Verify(HttpStatusCode.BadRequest, log).IsBadRequest();
        Assertions.Verify(HttpStatusCode.Unauthorized, log).IsUnauthorized();
        Assertions.Verify(HttpStatusCode.Forbidden, log).IsForbidden();
        Assertions.Verify(HttpStatusCode.NotFound, log).IsNotFound();
        Assertions.Verify(HttpStatusCode.OK, log).IsNotFound();

        AssertCounts(log, 7, 1);
    }

    [TestMethod]
    public void EnumerableAdditionsPassAndFail()
    {
        var log = NewLog();
        int[] items = [1, 2, 3];
        Assertions.Verify(items, log).IsNotNull();
        Assertions.Verify(items, log).ContainsAll([1, 3]);
        Assertions.Verify(items, log).HasNoDuplicates();
        Assertions.Verify(items, log).IsInOrder();
        Assertions.Verify<int>([3, 2, 1], log).IsInDescendingOrder();
        Assertions.Verify(items, log).NoneSatisfy(x => x > 3);
        AssertCounts(log, 6, 0);

        Assertions.Verify((IEnumerable<int>?)null, log).IsNotNull();
        Assertions.Verify(items, log).ContainsAll([1, 9]);
        Assertions.Verify<int>([1, 1], log).HasNoDuplicates();
        Assertions.Verify<int>([3, 2, 1], log).IsInOrder();
        Assertions.Verify(items, log).IsInDescendingOrder();
        Assertions.Verify(items, log).NoneSatisfy(x => x == 2);
        Assertions.Verify((IEnumerable<int>?)null, log).IsInOrder();
        AssertCounts(log, 6, 7);
    }

    [TestMethod]
    public void EnumAdditionsPassAndFail()
    {
        var log = NewLog();
        var value = FileAccess.Read | FileAccess.Write;
        Assertions.VerifyEnums(value, log).HasFlag(FileAccess.Read);
        Assertions.VerifyEnums(value, log).DoesNotEqual(FileAccess.Read);
        Assertions.VerifyEnums(value, log).IsOneOf([FileAccess.Read, value]);
        AssertCounts(log, 3, 0);

        Assertions.VerifyEnums(FileAccess.Read, log).HasFlag(FileAccess.Write);
        Assertions.VerifyEnums(FileAccess.Read, log).DoesNotEqual(FileAccess.Read);
        Assertions.VerifyEnums(FileAccess.Read, log).IsOneOf([FileAccess.Write]);
        AssertCounts(log, 3, 3);
    }

    [TestMethod]
    public void DictionaryAssertionsPassAndFail()
    {
        var log = NewLog();
        var map = new Dictionary<string, int> { ["a"] = 1, ["b"] = 2 };
        Assertions.VerifyDictionary(map, log).IsNotNull();
        Assertions.VerifyDictionary(map, log).IsNotEmpty();
        Assertions.VerifyDictionary(map, log).HasCount(2);
        Assertions.VerifyDictionary(map, log).ContainsKey("a");
        Assertions.VerifyDictionary(map, log).DoesNotContainKey("z");
        Assertions.VerifyDictionary(map, log).ContainsValue(2);
        Assertions.VerifyDictionary(map, log).HasValue("a", 1);
        Assertions.VerifyDictionary(map, log).ContainsAll(new Dictionary<string, int> { ["b"] = 2 });
        Assertions.VerifyDictionary(new Dictionary<string, int>(), log).IsEmpty();
        Assertions.VerifyDictionary<string, int>(null, log).IsNull();
        AssertCounts(log, 10, 0);

        Assertions.VerifyDictionary(map, log).IsNull();
        Assertions.VerifyDictionary(map, log).IsEmpty();
        Assertions.VerifyDictionary(map, log).IsNotEmpty("x");
        Assertions.VerifyDictionary<string, int>(null, log).IsNotNull();
        Assertions.VerifyDictionary<string, int>(null, log).IsNotEmpty();
        Assertions.VerifyDictionary(map, log).HasCount(5);
        Assertions.VerifyDictionary(map, log).ContainsKey("z");
        Assertions.VerifyDictionary(map, log).DoesNotContainKey("a");
        Assertions.VerifyDictionary(map, log).ContainsValue(99);
        Assertions.VerifyDictionary(map, log).HasValue("a", 7);
        Assertions.VerifyDictionary(map, log).HasValue("zz", 7);
        Assertions.VerifyDictionary(map, log).ContainsAll(new Dictionary<string, int> { ["b"] = 3, ["q"] = 1 });
        AssertCounts(log, 11, 11);
    }

    [TestMethod]
    public void GuidAndTimeSpanAssertionsPassAndFail()
    {
        var log = NewLog();
        var id = Guid.NewGuid();
        Assertions.Verify(id, log).Equals(id);
        Assertions.Verify(id, log).DoesNotEqual(Guid.NewGuid());
        Assertions.Verify(id, log).IsNotEmpty();
        Assertions.Verify(Guid.Empty, log).IsEmpty();
        var span = TimeSpan.FromSeconds(2);
        Assertions.Verify(span, log).Equals(span);
        Assertions.Verify(span, log).DoesNotEqual(TimeSpan.Zero);
        Assertions.Verify(span, log).IsGreaterThan(TimeSpan.FromSeconds(1));
        Assertions.Verify(span, log).IsLessThan(TimeSpan.FromSeconds(3));
        Assertions.Verify(span, log).IsCloseTo(TimeSpan.FromSeconds(2.1), TimeSpan.FromMilliseconds(200));
        Assertions.Verify(span, log).IsInRange(TimeSpan.Zero, TimeSpan.FromSeconds(5));
        AssertCounts(log, 10, 0);

        Assertions.Verify(id, log).Equals(Guid.NewGuid());
        Assertions.Verify(id, log).DoesNotEqual(id);
        Assertions.Verify(id, log).IsEmpty();
        Assertions.Verify(Guid.Empty, log).IsNotEmpty();
        Assertions.Verify(span, log).Equals(TimeSpan.Zero);
        Assertions.Verify(span, log).DoesNotEqual(span);
        Assertions.Verify(span, log).IsGreaterThan(TimeSpan.FromSeconds(5));
        Assertions.Verify(span, log).IsLessThan(TimeSpan.FromSeconds(1));
        Assertions.Verify(span, log).IsCloseTo(TimeSpan.FromSeconds(9), TimeSpan.FromSeconds(1));
        Assertions.Verify(span, log).IsInRange(TimeSpan.FromSeconds(3), TimeSpan.FromSeconds(5));
        AssertCounts(log, 10, 10);
    }

    [TestMethod]
    public void UriAssertionsPassAndFail()
    {
        var log = NewLog();
        var uri = new Uri("https://example.com/api/items?id=7&flag&name=a%20b");
        Assertions.Verify(uri, log).IsNotNull();
        Assertions.Verify(uri, log).Equals(new Uri("https://example.com/api/items?id=7&flag&name=a%20b"));
        Assertions.Verify(uri, log).HasScheme("HTTPS");
        Assertions.Verify(uri, log).HasHost("example.com");
        Assertions.Verify(uri, log).HasPath("/api/items");
        Assertions.Verify(uri, log).HasQueryParameter("id", "7");
        Assertions.Verify(uri, log).HasQueryParameter("flag");
        Assertions.Verify(uri, log).HasQueryParameter("name", "a b");
        Assertions.Verify((Uri?)null, log).IsNull();
        AssertCounts(log, 9, 0);

        Assertions.Verify(uri, log).IsNull();
        Assertions.Verify((Uri?)null, log).IsNotNull();
        Assertions.Verify(uri, log).Equals(new Uri("https://other.com"));
        Assertions.Verify((Uri?)null, log).Equals(new Uri("https://other.com"));
        Assertions.Verify(uri, log).HasScheme("http");
        Assertions.Verify(uri, log).HasHost("other.com");
        Assertions.Verify(uri, log).HasPath("/nope");
        Assertions.Verify(uri, log).HasQueryParameter("id", "8");
        Assertions.Verify(uri, log).HasQueryParameter("missing");
        Assertions.Verify(new Uri("/relative", UriKind.Relative), log).HasHost("example.com");
        Assertions.Verify(uri, log).HasQueryParameter("flag", "x");
        AssertCounts(log, 9, 11);
    }

    [TestMethod]
    public async Task HttpResponseAssertionsPassAndFail()
    {
        var log = NewLog();
        using var response = new HttpResponseMessage(HttpStatusCode.OK) { Content = new StringContent("{\"ok\":true}", Encoding.UTF8, "application/json") };
        response.Headers.Add("X-Trace", "abc");
        Assertions.Verify(response, log).HasStatus(HttpStatusCode.OK);
        Assertions.Verify(response, log).IsSuccess();
        Assertions.Verify(response, log).HasHeader("X-Trace");
        Assertions.Verify(response, log).HasHeader("Content-Type");
        Assertions.Verify(response, log).HasHeaderValue("X-Trace", "abc");
        Assertions.Verify(response, log).HasContentType("application/json");
        await Assertions.Verify(response, log).ContentContainsAsync("\"ok\"");
        AssertCounts(log, 7, 0);

        using var failed = new HttpResponseMessage(HttpStatusCode.InternalServerError);
        Assertions.Verify(failed, log).HasStatus(HttpStatusCode.OK);
        Assertions.Verify(failed, log).IsSuccess();
        Assertions.Verify(failed, log).HasHeader("X-Trace");
        Assertions.Verify(failed, log).HasHeaderValue("X-Trace", "abc");
        Assertions.Verify(response, log).HasHeaderValue("X-Trace", "zzz");
        Assertions.Verify(failed, log).HasContentType("application/json");
        await Assertions.Verify(failed, log).ContentContainsAsync("x");
        await Assertions.Verify(response, log).ContentContainsAsync("missing");
        Assertions.Verify((HttpResponseMessage?)null, log).HasStatus(HttpStatusCode.OK);
        Assertions.Verify((HttpResponseMessage?)null, log).HasHeader("X");
        AssertCounts(log, 7, 10);
    }

    [TestMethod]
    public async Task DoesNotThrowAndThrowsWithMessageRecordResults()
    {
        var log = NewLog();
        Assertions.DoesNotThrow(() => { }, logging: log);
        await Assertions.DoesNotThrowAsync(() => Task.CompletedTask, logging: log);
        Assertions.ThrowsWithMessage<InvalidOperationException>(() => throw new InvalidOperationException("bad state"), "bad", logging: log);
        await Assertions.ThrowsWithMessageAsync<InvalidOperationException>(() => throw new InvalidOperationException("bad state"), "state", "async", logging: log);
        Assert.AreEqual(0, log.AssertionFailCount);

        Assertions.DoesNotThrow(() => throw new InvalidOperationException("boom"), "sync", log);
        await Assertions.DoesNotThrowAsync(() => throw new InvalidOperationException("boom"), "async", log);
        Assertions.ThrowsWithMessage<InvalidOperationException>(() => throw new InvalidOperationException("bad state"), "other", "wrong text", log);
        Assertions.ThrowsWithMessage<InvalidOperationException>(() => { }, "any", logging: log);
        Assert.AreEqual(4, log.AssertionFailCount);
    }

    [TestMethod]
    public async Task EventuallyAsyncPollsUntilTheConditionHoldsOrTimesOut()
    {
        var log = NewLog();
        var attempts = 0;
        await Assertions.EventuallyAsync(() => ++attempts >= 3, TimeSpan.FromSeconds(5), "becomes true", TimeSpan.FromMilliseconds(10), log);
        await Assertions.EventuallyAsync(() => Task.FromResult(true), TimeSpan.Zero, logging: log);
        AssertCounts(log, 2, 0);
        Assert.AreEqual(3, attempts);

        await Assertions.EventuallyAsync(() => false, TimeSpan.FromMilliseconds(60), "never true", TimeSpan.FromMilliseconds(10), log);
        await Assertions.EventuallyAsync((Func<bool>)(() => throw new InvalidOperationException("not ready")), TimeSpan.FromMilliseconds(30), "throws", TimeSpan.FromMilliseconds(10), log);
        AssertCounts(log, 2, 2);
        Assert.Contains("not ready", log.ToReport());

        await Assert.ThrowsExactlyAsync<ArgumentOutOfRangeException>(() => Assertions.EventuallyAsync(() => true, TimeSpan.FromSeconds(1), pollInterval: TimeSpan.Zero, logging: log));
    }
}
