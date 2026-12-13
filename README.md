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

## Log output

When output logging is enabled, SoftVerify writes timestamped text logs to `TestResults/SoftVerify` under the current working directory. Set the `SOFTVERIFY_LOG_DIRECTORY` environment variable to use a different directory; SoftVerify creates the directory if needed.
