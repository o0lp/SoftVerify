# SoftVerify
SoftVerify collects assertion failures so a test can report multiple problems in one run, then fail once with the complete failure list.

## Packages

- `SoftVerify` contains framework-independent assertions and logging.
The packages target .NET 10.

## Usage

Use the framework-independent `SoftVerify` package with any test framework. Import the assertion factories with `using static` once per file; no per-test logger setup is needed. Assertions write their result and details to the current console output. Failed assertions are recorded and execution continues by default. In the framework's teardown, call `Assertions.TakeSummary()` and fail the test if its `Failed` count is nonzero. Taking a summary writes the aggregate counts and resets them for the next test. Pass `failHard: true` to a `Verify` overload to throw `SoftAssertionException` immediately when that assertion fails.

```csharp
using Microsoft.VisualStudio.TestTools.UnitTesting;
using SoftVerify;
using static SoftVerify.Assertions;

[TestClass]
public sealed class ExampleTests
{
	[TestMethod]
	public void ValuesAreChecked()
	{
		Verify("actual").Equals("expected", "sample value");
		Verify(42).Equals(42, "sample number");
	}
}
```

In teardown, use the test framework's own assertion to fail when `Failed` is nonzero:

```csharp
var summary = Assertions.TakeSummary();
Assert.AreEqual(0, summary.Failed, $"{summary.Failed} soft assertion(s) failed.");
```

Taking the summary resets the counts; take it once after each test. The console output uses the active `Console.Out`, so test-runner capture and redirection continue to work normally.

## Test coverage

The MSTest project collects line coverage for the production library and fails test runs below a 91% total line-coverage threshold (strictly above 90%). Coverage is emitted in Cobertura format at Coverlet's default output location. Run the `SoftVerify.MSTest` test project to collect coverage; add or update focused tests when production changes reduce coverage.

## Assertion coverage

The framework-independent API includes assertions for strings, objects, integer and generic numeric values, generic sequences, `DateTime`/`DateTimeOffset`, enums, expected exceptions (sync and async), and HTTP status codes. For example, generic sequences support count, emptiness, membership, ordered or unordered equality, and predicate checks; numeric assertions support comparisons, inclusive ranges, and tolerance; object assertions include null, type, and reference-identity checks. `AllSatisfy` follows standard universal-quantification semantics, so an empty sequence passes.

Use `VerifyNumber<T>` for numeric types other than the existing integer-specific `Verify(int)` overload. Exception helpers return the caught exception on success and record a failure if the operation throws the wrong type or no exception.

## Log output

When output logging is enabled, SoftVerify writes timestamped text logs to `TestResults/SoftVerify` under the current working directory. Set the `SOFTVERIFY_LOG_DIRECTORY` environment variable to use a different directory; SoftVerify creates the directory if needed.
