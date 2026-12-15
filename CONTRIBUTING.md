# Contributing to Softly

Thanks for helping improve Softly.

## Getting started
1. Install the .NET 11 SDK (it builds net8.0, net9.0, net10.0 and net11.0; install the matching runtimes to run all tests).
2. `dotnet build Softly.slnx -c Release` — must finish with **zero warnings** (warnings are errors).
3. `dotnet test Softly.slnx -c Release` — must pass and keep **line coverage above the 91% gate**.

## Pull requests
- Branch from `main` and keep each PR focused.
- Add focused tests for new and changed behaviour (assertion semantics, including empty/unequal collections, string comparison direction/case/null behaviour, and structural equality).
- `src/Softly` must stay test-framework independent; framework code belongs in the adapter packages.
- Update the README and `changelog.md` when public APIs or package boundaries change.
- CI (build, tests, coverage, pack, dependency audit, CodeQL) must be green before merge.

## Releasing (maintainers)
1. Update `<Version>` in `Directory.Build.props` and `changelog.md`.
2. Merge to `main`, then push a tag `vX.Y.Z` matching that version.
3. Approve the `nuget` environment deployment; the workflow publishes the packages, attests provenance and attaches SBOMs to the GitHub release.

## Conduct
Participation is governed by the [Code of Conduct](CODE_OF_CONDUCT.md).
