# Copilot Instructions

## Build, format and test (run before completing any change)
1. `dotnet format Softly.slnx` to apply `.editorconfig` whitespace, style and analyzer fixes. Review the diff afterwards; revert and hand-fix any file it mangles.
2. `dotnet format Softly.slnx --verify-no-changes` must report nothing.
3. `dotnet build Softly.slnx -c Release` must finish with 0 warnings and 0 errors (`TreatWarningsAsErrors` and `EnforceCodeStyleInBuild` are on).
4. `dotnet test Softly.slnx -c Release` must pass on net8.0, net9.0, net10.0 and net11.0 with coverage above the 91% threshold in `Softly.Tests.csproj`. Use the coverage report; do not estimate it.

## Coding style and diagnostics
- Follow the root `.editorconfig` (LF endings, UTF-8 without BOM, file-scoped namespaces, braces always, explicit accessibility). Do not bypass diagnostics just to pass the build.
- Resolve every warning in affected projects. Do not suppress, downgrade or ignore warnings unless the suppression is narrowly justified, documented and approved. The only relaxed rules are the test-project section of `.editorconfig` (`src/*.Tests/**.cs`).
- Prefer project-wide imports in the existing `Usings.cs` global usings file; keep file-specific imports local.
- Build multiline messages with `StringBuilder.AppendLine()`, not `Environment.NewLine` concatenation.
- Use `CultureInfo.InvariantCulture` for formatting numbers and interpolated strings appended to a `StringBuilder` (CA1305), so logs are identical on every machine.
- Validate public-method reference parameters with `ArgumentNullException.ThrowIfNull` (CA1062).
- Use `System.Text.Json` only; do not reintroduce Newtonsoft.Json or other third-party runtime dependencies in `src/Softly`.

## Architecture
- Keep `src/Softly` framework-independent; test-framework dependencies belong in the adapter packages (`Softly.MSTest`, `Softly.NUnit`, `Softly.XUnit`, `Softly.XUnit.V3`).
- Assertions must fail softly (record and continue). Failure output must stay copy-paste friendly for bug reports, and assertion names should read fluently.
- Logged values pass through `LogSanitizer` redaction and truncation. When redacting URL query parameters, handle `password`, `client_secret` and `pw`. Never log secrets unredacted.

## Testing
- Give each test its own `BaseLog` and call `ThrowIfFailed()` (or the framework adapter's teardown) so accumulated failures fail the test.
- Add focused tests for new and changed behavior, including regression tests for assertion semantics: empty and unequal collection dimensions, string comparison direction/case/null behavior, and structural object equality.
- Fix coverage regressions; never weaken the threshold or exclude production code.

## Packaging and docs
- Keep NuGet metadata, `README.md` (usage workflow) and `changelog.md` accurate when changing public APIs or package boundaries.
- Any change to shipped `src/Softly*` package code (including bug fixes) needs a `changelog.md` entry and a `<Version>` bump in `Directory.Build.props` (SemVer: patch for fixes, minor for features); the publish workflow requires tag `vX.Y.Z` to match it. Skip both for CI, docs, test-only and other non-shipping changes.