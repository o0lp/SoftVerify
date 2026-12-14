# SoftVerify
SoftVerify collects assertion failures so a test can report multiple problems in one run, then fail once with the complete failure list.

## Packages

- `SoftVerify` contains framework-independent assertions and logging.
- `SoftVerify.MSTest` provides MSTest integration through `SoftVerifyTestMethodAttribute`.

Both packages currently target .NET 10.

## Usage

For MSTest, install both `SoftVerify` and `SoftVerify.MSTest`, then use `[SoftVerifyTestMethod]` on each test to get an isolated log and automatic aggregated failure handling. This does not require inheriting from a SoftVerify base class, so existing test-class base classes remain usable. Import the assertion factories with `using static` once per file; no alias or per-test `BaseLog` setup is needed. By default, failed assertions are recorded and execution continues. Pass `failHard: true` to a `Verify` overload to throw `SoftAssertionException` immediately when that assertion fails.

```csharp
using SoftVerify.MSTest;
using static SoftVerify.Assertions.Assertions;

[TestClass]
public sealed class ExampleTests
{
	[SoftVerifyTestMethod]
	public void ValuesAreChecked()
	{
		Verify("actual").Equals("expected", "sample value");
		Verify(42).Equals(42, "sample number");
	}
}
```

For other test frameworks, or MSTest tests that need to keep `[TestMethod]`, start an isolated log scope and check it in the framework's cleanup/teardown phase:

```csharp
using SoftVerify.Logging;
using static SoftVerify.Assertions.Assertions;

using var scope = TestLogs.BeginScope();
Verify("actual").Equals("expected", "sample value");
scope.Log.ThrowIfFailed();
```

Omitting the `BaseLog` parameter uses the current asynchronous test log. Explicit logs remain supported when a test needs separate assertion groups.

## Test coverage

The MSTest project collects line coverage for the production library and fails test runs below a 91% total line-coverage threshold (strictly above 90%). Coverage is emitted in Cobertura format at Coverlet's default output location. Run the `SoftVerify.MSTest` test project to collect coverage; add or update focused tests when production changes reduce coverage.

## Assertion coverage

The framework-independent API includes assertions for strings, objects, integer and generic numeric values, generic sequences, `DateTime`/`DateTimeOffset`, enums, expected exceptions (sync and async), and HTTP status codes. For example, generic sequences support count, emptiness, membership, ordered or unordered equality, and predicate checks; numeric assertions support comparisons, inclusive ranges, and tolerance; object assertions include null, type, and reference-identity checks. `AllSatisfy` follows standard universal-quantification semantics, so an empty sequence passes.

Use `VerifyNumber<T>` for numeric types other than the existing integer-specific `Verify(int)` overload. Exception helpers return the caught exception on success and record a failure if the operation throws the wrong type or no exception.

## Log output

When output logging is enabled, SoftVerify writes timestamped text logs to `TestResults/SoftVerify` under the current working directory. Set the `SOFTVERIFY_LOG_DIRECTORY` environment variable to use a different directory; SoftVerify creates the directory if needed.
