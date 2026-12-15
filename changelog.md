[[_TOC_]]

## 0.1.0

### Updates
- Initial commit
- Split test-framework code out of `Softly` into `Softly.MSTest`; added `Softly.NUnit` and `Softly.XUnit`.
- Renamed the MSTest lifecycle class to `SoftlyTestLifecycle` (no longer collides with the `Softly` namespace).
- Added a txt report formatter and per-test log files (`SoftlyLogFiles`, `ILogFormatter`, `BaseLog.ToReport`).
- Explicit `BaseLog` assertions now record on that log and mirror into the active scope.
- Extension `message` arguments are optional and default to the caller expression.
- Multi-targeted net8.0 and net10.0; added shared build/package metadata and CI.