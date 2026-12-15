- Added assertions: HTTP status helpers, richer sequence and enum checks, dictionaries (`VerifyDictionary`), `Guid`, `TimeSpan`, `Uri`, `HttpResponseMessage`, `DoesNotThrow`, `ThrowsWithMessage` and `EventuallyAsync` polling; assertion `message` is now optional on every method.
- Added `IsEquivalentTo` (ignored members), sequence assertions on string lists, `Assertions.Soft`/`SoftAsync` step blocks, `SoftlyAssume` for MSTest and NUnit, and `AssertionOptions.OnFailure` hooks for attaching evidence.
[[_TOC_]]

## 0.1.0

### Updates
- Initial commit
- Split test-framework code out of `Softly` into `Softly.MSTest`; added `Softly.NUnit` and `Softly.XUnit`.
- Renamed the MSTest lifecycle class to `SoftlyTestLifecycle` (no longer collides with the `Softly` namespace).
- Added a txt report formatter and per-test log files (`SoftlyLogFiles`, `ILogFormatter`, `BaseLog.ToReport`).
- Explicit `BaseLog` assertions now record on that log and mirror into the active scope.
- Extension `message` arguments are optional and default to the caller expression.
- Test suites for MSTest, NUnit and xUnit now each run about 8,000 data-driven scenarios from one shared catalog (`src/Softly.TestCases`) plus framework-specific behavior tests.
- Multi-targeted net8.0, net9.0, net10.0 and net11.0; added shared build/package metadata and CI.
- Replaced Newtonsoft.Json with System.Text.Json; `Softly` now has no third-party dependencies. `NullValueHandling` and `Formatting` are now Softly's own enums (`Softly` namespace).
- Added `AssertionOptions.RedactSensitiveValues`, `Redact` and `MaxDetailLength` to mask secrets and cap log size.
- Added PR validation (Windows + Linux), tag-driven NuGet publishing with build provenance attestations and CycloneDX SBOMs, CodeQL, Dependabot, and package validation.
- Added SECURITY, CONTRIBUTING, Code of Conduct, issue/PR templates and third-party notices.