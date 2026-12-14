# SoftVerify
SoftVerify collects assertion failures so a test can report multiple problems in one run, then fail once with the complete failure list.

## Packages

- `SoftVerify` contains framework-independent assertions and logging.
- `SoftVerify.MSTest` provides MSTest integration, including the optional `SoftVerifyTestBase` lifecycle helper.
The packages target .NET 10.

## Usage

Use the framework-independent `SoftVerify` package with any test framework. Import `SoftVerify.Extensions` to use natural assertion extensions; no per-test logger setup is needed. Value assertions return the original value, so multiple expectations can be chained against the same actual value. Extensions delegate to the `Verify` factories, which remain available when you need an assertion object, an explicit logger, or immediate failure behavior. Assertions write their result and details to the current console output. Failed assertions are recorded and execution continues by default. In the framework's teardown, call `Assertions.TakeSummary()` and fail the test if its `Failed` count is nonzero. Taking a summary writes the aggregate counts and resets them for the next test.

```csharp
using Microsoft.VisualStudio.TestTools.UnitTesting;
using SoftVerify;
using SoftVerify.Extensions;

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

In teardown, use the test framework's own assertion to fail when `Failed` is nonzero:

```csharp
var summary = Assertions.TakeSummary();
Assert.AreEqual(0, summary.Failed, $"{summary.Failed} soft assertion(s) failed.");
```

Taking the summary resets the counts; take it once after each test. The console output uses the active `Console.Out`, so test-runner capture and redirection continue to work normally.

### Optional MSTest base class

MSTest consumers can inherit from `SoftVerifyTestBase` in the `SoftVerify.MSTest` package to create an isolated ambient log during test initialization, write assertion output to the MSTest test result, and fail cleanup if any soft assertions failed. This is opt-in; consumers can continue managing `TestLogs` and cleanup themselves.

```csharp
using Microsoft.VisualStudio.TestTools.UnitTesting;
using SoftVerify;
using SoftVerify.Extensions;
using SoftVerify.MSTest;

[TestClass]
public sealed class ExampleTests : SoftVerifyTestBase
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

The MSTest project collects line coverage for the production library and fails test runs below a 91% total line-coverage threshold (strictly above 90%). Coverage is emitted in Cobertura format at Coverlet's default output location. Run the `SoftVerify.MSTest` test project to collect coverage; add or update focused tests when production changes reduce coverage.

## Assertion coverage

The framework-independent API includes assertions for strings, objects, integer and generic numeric values, generic sequences, `DateTime`/`DateTimeOffset`, enums, expected exceptions (sync and async), and HTTP status codes. For example, generic sequences support count, emptiness, membership, ordered or unordered equality, and predicate checks; numeric assertions support comparisons, inclusive ranges, and tolerance; object assertions include null, type, and reference-identity checks. `AllSatisfy` follows standard universal-quantification semantics, so an empty sequence passes.

The extension API covers strings, numeric values, objects, sequences, dates, enums, HTTP status codes, nullable values, and synchronous/asynchronous exception assertions. Exception extensions return the caught exception on success and record a failure if the operation throws the wrong type or no exception. The `Verify` factories and `Throws` helpers remain available for explicit loggers, fail-hard behavior, and assertion operations that do not have an extension wrapper.

## Log output

When output logging is enabled, SoftVerify writes timestamped text logs to `TestResults/SoftVerify` under the current working directory. Set the `SOFTVERIFY_LOG_DIRECTORY` environment variable to use a different directory; SoftVerify creates the directory if needed.
