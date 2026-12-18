# Changelog

All notable changes to Softly are documented here. The format follows [Keep a Changelog](https://keepachangelog.com/en/1.1.0/) and the project adheres to [Semantic Versioning](https://semver.org/spec/v2.0.0.html).

## [Unreleased]

### Added

- Add .NET Standard 2.0 assets so Softly packages can be consumed by .NET Framework 4.6.1 and later.

## [0.3.2] - 2026-12-17

### Fixed

- Format generic equality operands once and keep diagnostic formatting failures from interrupting soft assertions.

## [0.3.1] - 2026-12-17

### Fixed

- Preserve structural enum comparisons, numeric BigInteger diagnostics, soft handling of cyclic values, and consistent float tolerance across targets.

## [0.3.0] - 2026-12-17

### Added

- `Softly` and `Softly.NUnit` now target .NET Standard 2.1 (Unity, NUnit 3.x). The numeric assertions use `IComparable<T>`/`IConvertible` there instead of `INumber<T>`, so `BigInteger` and `Half` are not supported on that target.
- `IsEqualTo`/`IsNotEqualTo` now accept any type (bool, enums, structs, records), not only numbers.

### Changed

- Generic equality failures and structural (`IsEquivalentTo`) failures show enum names instead of numbers.

## [0.2.1]

### Fixed
- Test log scopes restore their parent independently in each execution context without accumulating disposed scopes, keeping xUnit v3 asynchronous cleanup isolated until it completes.
- Invalid custom log redactors mask the affected text and emit a warning instead of interrupting assertions or leaving null log values.
- Negative `MaxDetailLength` values are rejected when options are configured.
- Structural object comparisons record serialization and comparison errors as assertion failures instead of throwing.

## [0.2.0]

### Added
- `Softly.XUnit.V3` package: xUnit v3 adapter (`Softly.XUnit.V3.SoftlyXUnitTest`) using `Xunit.ITestOutputHelper`. `Softly.XUnit` remains the xUnit v2 adapter.
- The xUnit v3 adapter supports asynchronous cleanup via `OnDisposeAsync()` and forwards partial and informational writes to test output.

## [0.1.1]

### Fixed
- `LogSanitizer` no longer throws `RegexMatchTimeoutException` when redaction stalls on a loaded machine: the timeout is 5 seconds and a timeout masks the whole text instead of failing the assertion.

## [0.1.0]

First public release.

### Added
- Packages: `Softly` (core), `Softly.MSTest`, `Softly.NUnit` and `Softly.XUnit`, multi-targeting net8.0, net9.0, net10.0 and net11.0.
- Assertions: HTTP status helpers, richer sequence and enum checks, dictionaries (`VerifyDictionary`), `Guid`, `TimeSpan`, `Uri`, `HttpResponseMessage`, `DoesNotThrow`, `ThrowsWithMessage` and `EventuallyAsync` polling.
- `IsEquivalentTo` structural comparison with ignored members, sequence assertions on string lists, and `Assertions.Soft`/`SoftAsync` step blocks.
- `SoftlyAssume` for MSTest and NUnit, and `AssertionOptions.OnFailure` hooks for attaching evidence.
- Txt report formatter and per-test log files (`SoftlyLogFiles`, `ILogFormatter`, `BaseLog.ToReport`).
- `AssertionOptions.RedactSensitiveValues`, `Redact` and `MaxDetailLength` to mask secrets and cap log size.
- Test suites for MSTest, NUnit and xUnit, each running about 8,000 data-driven scenarios from one shared catalog (`src/Softly.TestCases`) plus framework-specific behavior tests.
- PR validation, tag-driven NuGet publishing with build provenance attestations and CycloneDX SBOMs, CodeQL, Dependabot and package validation.
- SECURITY, CONTRIBUTING, Code of Conduct, issue and PR templates, and third-party notices.

### Changed
- Test-framework code moved out of `Softly` into `Softly.MSTest`.
- The MSTest adapter types are named `SoftlyMSTestTest` and `SoftlyMSTestLifecycle`, matching the NUnit and xUnit adapters (`SoftlyNUnitTest`, `SoftlyXUnitTest`).
- Explicit `BaseLog` assertions record on that log and mirror into the active scope.
- Assertion `message` arguments are optional on every method and default to the caller expression.
- Replaced Newtonsoft.Json with System.Text.Json; `Softly` has no third-party dependencies. `NullValueHandling` and `Formatting` are now Softly's own enums in the `Softly` namespace.
- Log file names replace Windows-reserved characters on every OS, so names are identical across platforms.
- JSON serializer options are cached and reused, which speeds up object and equivalence assertions.

[Unreleased]: https://github.com/o0lp/Softly/compare/v0.1.0...HEAD
[0.1.0]: https://github.com/o0lp/Softly/releases/tag/v0.1.0
