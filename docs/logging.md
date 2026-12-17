# Logging and diagnostics

Softly keeps assertion results in a `BaseLog`. Adapters create one log for each test and route it to the framework's test output. For custom integrations, `TestLogs.BeginScope()` associates a log with the current asynchronous execution context.

## Assertion options

Set defaults on a test scope or adapter base class with `AssertionOptions`:

```csharp
using Softly.Logging;

var options = new AssertionOptions
{
    LogPassingAssertions = false,
    IgnoreCase = true,
    MaxDetailLength = 4000
};

using var scope = TestLogs.BeginScope(assertionOptions: options);
```

| Option | Effect |
|---|---|
| `LogPassingAssertions` | Suppresses passing assertion output when false; results remain recorded. |
| `LogDetailedPassingAssertions` | Includes expected/actual details in passing output. |
| `FailHard` | Throws immediately for a failed assertion instead of only recording it. |
| `IgnoreCase` | Default case behavior for string assertions; per-call settings take precedence. |
| `RedactSensitiveValues` | Enables built-in masking of common sensitive keys; enabled by default. |
| `Redact` | Custom text transformation for organization-specific data. |
| `OnFailure` | Callback after a failure is recorded, useful for attaching evidence. |
| `MaxDetailLength` | Maximum length for individual assertion message, detail, and failure-reason text; `null` means unlimited. |

Options supplied to an individual assertion override the log defaults for that assertion.

## Reports and result files

Text log files are disabled by default. Enable them with `SOFTLY_ENABLE_OUTPUT_LOGS=true` (or `1`) or set `SoftlyLogFiles.Enabled = true`. Files are written under `TestResults/Softly` by default.

| Setting | Purpose |
|---|---|
| `SOFTLY_ENABLE_OUTPUT_LOGS` / `SoftlyLogFiles.Enabled` | Enable or disable report files. An explicit property value takes precedence over the environment variable. |
| `SOFTLY_LOG_DIRECTORY` / `SoftlyLogFiles.Directory` | Select the report directory. |
| `SoftlyLogFiles.Formatter` | Replace the default text formatter with an `ILogFormatter`. |
| `BaseLog.ToReport()` | Format a report in memory without writing a file. |

MSTest and NUnit adapters attach enabled report files to the test result. xUnit adapters write the report path to test output; configure your runner or reporting pipeline to collect that file if needed.

`OnFailure` receives an `AssertionFailure` after the failure is recorded. Use `failure.Log.AddResultFilePath(path)` to register evidence with the log. A custom test integration can retrieve registered paths with `GetResultFilePaths()` and attach them through its framework API; built-in adapters attach the Softly report file, but do not automatically attach arbitrary paths registered by the callback. If the callback throws, Softly records a warning rather than replacing the assertion result.

## Sensitive data

Built-in redaction masks common credential names in URL-like query parameters and quoted JSON string properties, including `password`, `passwd`, `pwd`, `pw`, `client_secret`, `secret`, `token`, `access_token`, `refresh_token`, `api_key`, and `apikey`. It is a safety net, not a general-purpose data-loss-prevention system: custom formats, encoded keys, and organization-specific identifiers may need a custom `Redact` callback.

Assertion messages and expected/actual details can contain application data. Do not include secrets in test names or assertion messages. Arbitrary text written directly through `BaseLog.Write`, `WriteLine`, `Info`, or similar methods is not an assertion value and should be sanitized by the caller before writing.

The custom redactor runs on assertion text before it is stored or written. Keep it deterministic, avoid throwing, and test it with representative sensitive values. `MaxDetailLength` limits assertion text fields, not the total size of an entire test report or arbitrary log output.

## Counts and finalization

`BaseLog.ThrowIfFailed()` throws `SoftlyException` containing recorded failures. Framework adapters call it during cleanup. `Assertions.TakeSummary()` returns counts and removes assertion entries from the log; only use it when the test integration takes responsibility for failing on the returned `Failed` count.
