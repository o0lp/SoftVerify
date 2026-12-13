# SoftVerify
SoftVerify collects assertion failures so a test can report multiple problems in one run, then fail once with the complete failure list.

## Packages

- `SoftVerify` contains framework-independent assertions and logging.
- `SoftVerify.MSTest` provides MSTest integration through `BaseLog.AssertAll()`.

Both packages currently target .NET 10.

## Usage

For MSTest, install both `SoftVerify` and `SoftVerify.MSTest`. Create a separate `BaseLog` per test, run assertions against it, then check the collected results at the end of the test. By default, failed assertions are recorded and execution continues. Pass `failHard: true` to a `Verify` overload to throw `SoftAssertionException` immediately when that assertion fails.

```csharp
using SoftVerify.Assertions;
using SoftVerify.Logging;
using SoftVerify.MSTest;

[TestClass]
public sealed class ExampleTests
{
	private BaseLog _log = null!;

	[TestInitialize]
	public void Initialize() => _log = new BaseLog();

	[TestCleanup]
	public void AssertSoftFailures() => _log.AssertAll();

	[TestMethod]
	public void ValuesAreChecked()
	{
		Assertions.Verify("actual", _log).Equals("expected", "sample value");
		Assertions.Verify(42, _log).Equals(42, "sample number");
	}
}
```

For other test frameworks, use `BaseLog.ThrowIfFailed()` in the test's cleanup/teardown phase. It throws `SoftAssertionException` with all failed assertions.

## Assertion coverage

The framework-independent API includes assertions for strings, objects, integer and generic numeric values, generic sequences, `DateTime`/`DateTimeOffset`, enums, expected exceptions (sync and async), and HTTP status codes. For example, generic sequences support count, emptiness, membership, ordered or unordered equality, and predicate checks; numeric assertions support comparisons, inclusive ranges, and tolerance; object assertions include null, type, and reference-identity checks. `AllSatisfy` follows standard universal-quantification semantics, so an empty sequence passes.

Use `VerifyNumber<T>` for numeric types other than the existing integer-specific `Verify(int)` overload. Exception helpers return the caught exception on success and record a failure if the operation throws the wrong type or no exception.

## Log output

When output logging is enabled, SoftVerify writes timestamped text logs to `TestResults/SoftVerify` under the current working directory. Set the `SOFTVERIFY_LOG_DIRECTORY` environment variable to use a different directory; SoftVerify creates the directory if needed.
