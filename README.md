# Softly
Softly collects assertion failures so a test can report multiple problems in one run, then fail once with the complete failure list.

## Packages

| Package | Purpose |
|---|---|
| `Softly` | Framework-independent assertions, logging and txt report/log-file output. |
| `Softly.MSTest` | MSTest adapter: `BaseTest` and `SoftlyTestLifecycle`. |
| `Softly.NUnit` | NUnit adapter: `SoftlyNUnitTest` and `SoftlyNUnitLifecycle`. |
| `Softly.XUnit` | xUnit v2 adapter: `SoftlyXUnitTest`. |

Install `Softly` plus the adapter for your test framework. Packages target .NET 8, 9, 10 and 11. `Softly` has no third-party dependencies (JSON uses `System.Text.Json`). It uses generic math (`INumber<T>`), so .NET Standard / .NET Framework are not supported.

## Why Softly
| | Softly | Typical hard-fail `Assert` | Assertion-library scopes |
|---|---|---|---|
| Records every failure in one run | Yes, by default | No, stops at the first | Opt-in (`using` scope / `Assert.Multiple`) |
| Copy-paste bug report log | Built in (console + txt files) | No | Limited |
| Reads as a sentence | `order.Total.IsEqualTo(10, "order total")` | `Assert.AreEqual(10, order.Total)` | Yes |
| Secret masking in logs | Built in | No | No |

## Support, versioning and sponsorship
- Versioning follows [SemVer](https://semver.org); breaking changes only in major versions once 1.0 ships. Each release is recorded in `changelog.md`.
- Latest minor version receives fixes; security reports go through [SECURITY.md](SECURITY.md).
- Softly is free and MIT licensed. If your team relies on it, please consider [sponsoring the project](https://github.com/sponsors/o0lp). Company sponsors help fund maintenance, faster issue response and new adapters.
- See [CONTRIBUTING.md](CONTRIBUTING.md) to get involved.

## Protecting sensitive data in logs
Logs are designed to be pasted into bug reports, so Softly masks `password`, `passwd`, `pwd`, `pw`, `client_secret`, `secret`, `token`, `access_token`, `refresh_token`, `api_key` and `apikey` values in URL query strings and JSON properties by default. Add your own rules or cap output size with `AssertionOptions`:

```csharp
new AssertionOptions
{
    Redact = text => text.Replace(accountNumber, "<account>"),
    MaxDetailLength = 4000,          // longer details are truncated
    RedactSensitiveValues = true     // default
};
```

### NUnit and xUnit

```csharp
public sealed class ExampleTests : SoftlyNUnitTest   // NUnit: [SetUp]/[TearDown] fail the test once
{
	[Test]
	public void ValuesAreChecked() => "ready".IsEqualTo("ready");
}

public sealed class ExampleTests : SoftlyXUnitTest    // xUnit: Dispose fails the test once
{
	public ExampleTests(ITestOutputHelper output) : base(output) { }

	[Fact]
	public void ValuesAreChecked() => "ready".IsEqualTo("ready");
}
```

Other frameworks can use `TestLogs.BeginScope(writer)` at setup and `log.ThrowIfFailed()` at teardown; the core package has no test-framework dependency.

## Usage

Use `Softly` with an adapter. The `message` argument on extensions is optional; when omitted it defaults to the source text of the value under test (for example `response.StatusCode`). Import `Softly.Extensions` to use natural assertion extensions; no per-test logger setup is needed. Value assertions return the original value, so multiple expectations can be chained against the same actual value. Extensions delegate to the `Verify` factories, which remain available when you need an assertion object, an explicit logger, or immediate failure behavior. Assertions write their result and details to the current test output when using `BaseTest`; otherwise configure a writer through `TestLogs.BeginScope`. Failed assertions are recorded and execution continues by default. Tests that do not inherit `BaseTest` should fail in their own teardown when `Assertions.TakeSummary().Failed` is nonzero. Taking a summary writes the aggregate counts and resets them for the next test.

```csharp
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Softly;
using Softly.Extensions;

[TestClass]
public sealed class ExampleTests
{
	[TestMethod]
	public void ValuesAreChecked()
	{
		"ready"
			.StartsWithText("re", "starts with text")
			.EndsWithText("dy", "ends with text");
		42.IsGreaterThan(0, "sample number is positive");
		new[] { "a", "b" }.ContainsValue("a", "expected item is present");
	}
}
```

Consumers who do not want to inherit from `BaseTest` can use `SoftlyTestLifecycle` from their own MSTest hooks:

```csharp
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Softly.MSTest;

[TestClass]
public sealed class ExampleTests
{
	public TestContext TestContext { get; set; } = null!;

	[TestInitialize]
	public void InitializeSoftly() => SoftlyTestLifecycle.Initialize(TestContext);

	[TestCleanup]
	public void CleanupSoftly() => SoftlyTestLifecycle.Cleanup();
}
```

In teardown, use the test framework's own assertion to fail when `Failed` is nonzero:

```csharp
var summary = Assertions.TakeSummary();
Assert.AreEqual(0, summary.Failed, $"{summary.Failed} soft assertion(s) failed.");
```

Taking the summary resets the counts; take it once after each test. The console output uses the active `Console.Out`, so test-runner capture and redirection continue to work normally.

### Optional MSTest base class

MSTest consumers can inherit from `BaseTest` to create an isolated ambient log during test initialization, write assertion output to the MSTest test result, and fail cleanup if any soft assertions failed. This is opt-in; consumers can continue managing `TestLogs` and cleanup themselves.

```csharp
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Softly;
using Softly.Extensions;
using Softly.MSTest;

[TestClass]
public sealed class ExampleTests : BaseTest
{
	[TestMethod]
	public void ValuesAreChecked()
	{
		"ready".StartsWithText("re", "starts with text");
		Assertions.Verify(42, Logging).IsGreaterThan(0, "sample number is positive");
	}
}
```

## Test coverage

The core test project (`src/Softly.Tests/Softly.Tests.csproj`) collects line coverage for the production library and fails test runs below a 91% total line-coverage threshold (strictly above 90%). Coverage is emitted in Cobertura format (`coverage.cobertura.xml`, git-ignored). Run `dotnet test src/Softly.Tests`; add or update focused tests when production changes reduce coverage. The NUnit and xUnit adapters have their own test projects.

## Assertion coverage

The framework-independent API includes assertions for strings, objects, integer and generic numeric values, generic sequences, `DateTime`/`DateTimeOffset`, enums, expected exceptions (sync and async), and HTTP status codes. For example, generic sequences support count, emptiness, membership, ordered or unordered equality, and predicate checks; numeric assertions support comparisons, inclusive ranges, and tolerance; object assertions include null, type, and reference-identity checks. `AllSatisfy` follows standard universal-quantification semantics, so an empty sequence passes.

The extension API covers strings, numeric values, objects, sequences, dates, enums, HTTP status codes, nullable values, and synchronous/asynchronous exception assertions. Exception extensions return the caught exception on success and record a failure if the operation throws the wrong type or no exception. The `Verify` factories and `Throws` helpers remain available for explicit loggers, fail-hard behavior, and assertion operations that do not have an extension wrapper.

### More assertions

- **Optional messages:** every assertion's `message` is optional. When omitted, the log describes the assertion itself (for example `Equals`).
- **HTTP status:** `IsOk`, `IsCreated`, `IsNoContent`, `IsBadRequest`, `IsUnauthorized`, `IsForbidden`, `IsNotFound` alongside the class and range checks.
- **Sequences:** `IsNotNull`, `ContainsAll`, `HasNoDuplicates`, `IsInOrder`, `IsInDescendingOrder`, `NoneSatisfy`.
- **Enums:** `DoesNotEqual`, `HasFlag`, `IsOneOf`.
- **Dictionaries:** `Assertions.VerifyDictionary(map)` with `ContainsKey`, `DoesNotContainKey`, `ContainsValue`, `HasValue`, `ContainsAll`, `HasCount`, `IsEmpty`, `IsNull`.
- **`Guid`, `TimeSpan`, `Uri`:** `Assertions.Verify(...)` overloads, including `IsCloseTo`/`IsInRange` for durations and `HasScheme`/`HasHost`/`HasPath`/`HasQueryParameter` for URLs.
- **`HttpResponseMessage`:** `HasStatus`, `IsSuccess`, `HasHeader`, `HasHeaderValue`, `HasContentType`, `ContentContainsAsync`.
- **Exceptions:** `DoesNotThrow`, `DoesNotThrowAsync`, `ThrowsWithMessage`, `ThrowsWithMessageAsync`.
- **Polling:** `await Assertions.EventuallyAsync(() => api.IsReady(), TimeSpan.FromSeconds(30), "service becomes ready")` retries until true or the timeout, then records one pass or fail with the attempt count.
- **Structural comparison:** `Verify(obj).IsEquivalentTo(expected, "message", ignoreMembers: ["Id", "CreatedAt"])` ignores volatile members at any depth.
- **Lists:** `Verify(List<string>)` supports every sequence assertion as well as `Equals(..., sortLists)`.
- **Step blocks:** `Assertions.Soft(() => { ... }, "checkout step")` (and `SoftAsync`) records every failure and unexpected exception inside the block, then fails once at the end so later steps do not run on a bad state.
- **Assumptions:** `SoftlyAssume.That(condition, "reason")` in `Softly.MSTest` and `Softly.NUnit` ends the test as inconclusive instead of failed. xUnit v2 has no runtime skip, so it is not offered there.
- **Failure hooks:** `new AssertionOptions { OnFailure = failure => { var path = Screenshot(); failure.Log.AddResultFilePath(path); } }` runs after each failed assertion to attach screenshots, response bodies or traces. Exceptions from the hook are logged as warnings.

## Log output

Log files are off by default. Enable them with `SOFTLY_ENABLE_OUTPUT_LOGS=true` (or `1`) or `SoftlyLogFiles.Enabled = true`. Each test then writes one human-readable txt report (header with test name and pass/fail summary, timestamped entries with levels, assertion numbers, expected/actual details, and a total line) to `TestResults/Softly` under the current directory, named after the test. Set `SOFTLY_LOG_DIRECTORY` or `SoftlyLogFiles.Directory` to change the folder. The MSTest and NUnit adapters attach the file to the test result; upload that folder to your reporting site. `log.ToReport()` returns the same text in memory, and `SoftlyLogFiles.Formatter` accepts a custom `ILogFormatter` for other formats.

An assertion made through an explicit `BaseLog` is recorded on that log, using its options and numbering, and is mirrored into the active test scope so it still fails the test.

Passing assertions include their assertion number and expected/actual details by default. Configure scope defaults without affecting recorded results:

```csharp
using Softly;
using Softly.Extensions;
using Softly.Logging;

using var scope = TestLogs.BeginScope(output,
	new AssertionOptions { LogDetailedPassingAssertions = false });
```

Set `LogPassingAssertions = false` to suppress passing assertion output entirely; pass entries and assertion numbering are still retained. With the optional MSTest `BaseTest`, override `AssertionLogOptions` to apply the same options for each test.

`AssertionOptions` also supports `FailHard` to throw immediately on an assertion failure and `IgnoreCase` as the default for string comparisons. An explicit `ignoreCase` argument on a string assertion takes precedence over that default.

An individual assertion can override the active scope options. Extension methods accept an optional `options` argument; direct assertions accept it on `Verify`:

```csharp
42.IsGreaterThan(0, "positive", options: new AssertionOptions { LogDetailedPassingAssertions = false });
Assertions.Verify(42, options: new AssertionOptions { LogPassingAssertions = false }).Equals(42, "expected value");
```

When supplied, per-assertion options replace the scope defaults for that assertion only.
