# ABI Stability and Breaking-Change Detection

How Wolfgang.Etl.Csv tracks public API changes between releases.

## Policy

- **PATCH releases (`0.x.1`, `1.2.3`)** never break ABI or source compatibility. They carry fixes only.
- **Pre-1.0 (`0.x`), the MINOR release is the compatibility line.** A `0.x.0` release may break ABI, as [SemVer allows before 1.0](https://semver.org/spec/v2.0.0.html#spec-item-4). Every break is:
  - recorded in a `type: breaking` changelog fragment, which moves the next release to a new minor and is assembled into that release's **Breaking changes** section of `CHANGELOG.md` (see [`changelog/unreleased/README.md`](../changelog/unreleased/README.md));
  - accepted in [`src/Wolfgang.Etl.Csv/CompatibilitySuppressions.xml`](../src/Wolfgang.Etl.Csv/CompatibilitySuppressions.xml) when it is a binary or source break, so the pack gate below lets it through only as a recorded decision;
  - visible at bind time on .NET Framework, because `AssemblyVersion` moves with every minor ([ADR 0004](adr/0004-derive-assemblyversion-from-the-minor.md)).
- **From 1.0**, only a MAJOR release may break ABI, and each break also gets a migration guide in [`docs/migration/`](migration/) with before/after snippets.

v0.13.0 is an example of a breaking minor: its changelog lists the breaks under **Breaking changes**, and `CompatibilitySuppressions.xml` carries the accepted `CP` entries.

## Detection

### Package validation (every pack)

The enforced gate is .NET [package validation](https://learn.microsoft.com/dotnet/fundamentals/apicompat/package-validation/overview). `src/Wolfgang.Etl.Csv/Wolfgang.Etl.Csv.csproj` sets:

```xml
<EnablePackageValidation>true</EnablePackageValidation>
<PackageValidationBaselineVersion>0.12.0</PackageValidationBaselineVersion>
```

Every `dotnet pack` (in CI and in `release.yaml`) compares the package against the baseline version from NuGet.org and fails on any binary or source break that `CompatibilitySuppressions.xml` does not list. The baseline is bumped to each newly published version after it reaches NuGet, so the next cycle is checked against the last release.

### Manual diff (optional)

[`scripts/check-api-compat.ps1`](../scripts/check-api-compat.ps1) runs the same comparison by hand and prints the report. It downloads the latest stable `Wolfgang.Etl.Csv` from NuGet.org (or a version you name), builds the local source, then runs [`Microsoft.DotNet.ApiCompat.Tool`](https://www.nuget.org/packages/Microsoft.DotNet.ApiCompat.Tool/):

```powershell
# Diff against latest stable on NuGet.org
pwsh ./scripts/check-api-compat.ps1

# Or pin to a specific baseline
pwsh ./scripts/check-api-compat.ps1 -BaselineVersion 0.1.0
```

Exit code 0 = no breaks. Non-zero = ApiCompat surfaced at least one break; review the report inline. Use it to see the full list of breaks before you write the suppressions and the changelog fragment.

## What ApiCompat catches

- Removed types or members
- Changed method signatures (parameter types, return types, generic constraints)
- Visibility narrowing (e.g. `public` → `internal`)
- Removed interface implementations
- Members renamed without retaining the old name as `[Obsolete]`

## What ApiCompat does **not** catch

- Behaviour changes (same signature, different semantics — e.g. a method that used to return `null` now throws)
- Performance regressions
- Changes to internal types or private members (intentional — these aren't part of the public contract)
- XML-doc-only changes (the example in `<example>` is checked by [`CsvXmlDocExampleRotTests`](../tests/Wolfgang.Etl.Csv.Tests.Unit/CsvXmlDocExampleRotTests.cs); semantics changes are not detectable from metadata alone)

For behaviour changes, the test suite is the primary guard. For performance regressions, the benchmark chart at https://chris-wolfgang.github.io/ETL-Csv/dev/bench/ is the trend signal.

## PublicAPI baseline files

`src/Wolfgang.Etl.Csv/PublicAPI.Shipped.txt` and `PublicAPI.Unshipped.txt` are a complementary mechanism enforced at build time by [`Microsoft.CodeAnalysis.PublicApiAnalyzers`](https://www.nuget.org/packages/Microsoft.CodeAnalysis.PublicApiAnalyzers/) — when a new public symbol appears without a corresponding entry in either file, the build emits `RS0016`. This catches accidental API additions at the PR layer; package validation catches accidental removals and signature changes on every pack.

The two are complementary: PublicApiAnalyzers prevents the surface from growing without an explicit author decision, package validation prevents the surface from shrinking or breaking without an explicit author decision (a `CompatibilitySuppressions.xml` entry).

## Versioning

Wolfgang.Etl.Csv follows [Semantic Versioning 2.0.0](https://semver.org/spec/v2.0.0.html):

- `<MAJOR>.<MINOR>.<PATCH>` for releases
- Pre-release identifiers (`-alpha`, `-beta`, `-rc`) reserved for unstable previews
- `0.x.x` — pre-1.0 development. MINOR may break ABI in this range, as described under [Policy](#policy); PATCH never does.

The current shipped version is reported in `src/Wolfgang.Etl.Csv/Wolfgang.Etl.Csv.csproj` `<Version>` and surfaced on NuGet.org.
