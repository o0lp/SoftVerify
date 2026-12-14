# Softly
Softly collects assertion failures so a test can report multiple problems in one run, then fail once with the complete failure list.

## Packages

- `Softly` contains assertions, logging, and the optional MSTest lifecycle APIs (`BaseTest` and `SoftlyTestLifecycle`).
The projects target .NET 10.

## Usage

Use the `Softly` package with MSTest. Import `Softly.Extensions` to use natural assertion extensions; no per-test logger setup is needed. Value assertions return the original value, so multiple expectations can be chained against the same actual value. Extensions delegate to the `Verify` factories, which remain available when you need an assertion object, an explicit logger, or immediate failure behavior. Assertions write their result and details to the current test output when using `BaseTest`; otherwise configure a writer through `TestLogs.BeginScope`. Failed assertions are recorded and execution continues by default. Tests that do not inherit `BaseTest` should fail in their own teardown when `Assertions.TakeSummary().Failed` is nonzero. Taking a summary writes the aggregate counts and resets them for the next test.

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

The MSTest project (`src/Softly.MSTest/Softly.MSTest.csproj`) collects line coverage for the production library and fails test runs below a 91% total line-coverage threshold (strictly above 90%). Coverage is emitted in Cobertura format at Coverlet's default output location. Run the `Softly.MSTest` test project to collect coverage; add or update focused tests when production changes reduce coverage.

## Assertion coverage

The framework-independent API includes assertions for strings, objects, integer and generic numeric values, generic sequences, `DateTime`/`DateTimeOffset`, enums, expected exceptions (sync and async), and HTTP status codes. For example, generic sequences support count, emptiness, membership, ordered or unordered equality, and predicate checks; numeric assertions support comparisons, inclusive ranges, and tolerance; object assertions include null, type, and reference-identity checks. `AllSatisfy` follows standard universal-quantification semantics, so an empty sequence passes.

The extension API covers strings, numeric values, objects, sequences, dates, enums, HTTP status codes, nullable values, and synchronous/asynchronous exception assertions. Exception extensions return the caught exception on success and record a failure if the operation throws the wrong type or no exception. The `Verify` factories and `Throws` helpers remain available for explicit loggers, fail-hard behavior, and assertion operations that do not have an extension wrapper.

## Log output

When output logging is enabled, Softly writes timestamped text logs to `TestResults/Softly` under the current working directory. Set the `SOFTLY_LOG_DIRECTORY` environment variable to use a different directory; Softly creates the directory if needed.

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
