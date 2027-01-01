# Wolfgang.Etl.Csv

A `CsvExtractor<T>` and `CsvLoader<T>` for streaming CSV files into and out of strongly-typed records, built on [`Wolfgang.Etl.Abstractions`](https://github.com/Chris-Wolfgang/ETL-Abstractions). Supports compile-time and runtime column mapping, progress reporting with line numbers and bad-data counts, and an async-first I/O model.

[![NuGet](https://img.shields.io/nuget/v/Wolfgang.Etl.Csv.svg?logo=nuget&label=NuGet)](https://www.nuget.org/packages/Wolfgang.Etl.Csv/)
[![Downloads](https://img.shields.io/nuget/dt/Wolfgang.Etl.Csv.svg?logo=nuget&label=downloads)](https://www.nuget.org/packages/Wolfgang.Etl.Csv/)
[![PR build](https://img.shields.io/github/actions/workflow/status/Chris-Wolfgang/ETL-Csv/pr.yaml?event=pull_request&label=PR%20build&logo=github)](https://github.com/Chris-Wolfgang/ETL-Csv/actions/workflows/pr.yaml)
[![release](https://img.shields.io/github/actions/workflow/status/Chris-Wolfgang/ETL-Csv/release.yaml?event=release&label=release&logo=github)](https://github.com/Chris-Wolfgang/ETL-Csv/actions/workflows/release.yaml)
[![License: MIT](https://img.shields.io/badge/License-MIT-blue.svg)](LICENSE)
[![.NET](https://img.shields.io/badge/.NET-Multi--Targeted-purple.svg)](https://dotnet.microsoft.com/)
[![GitHub](https://img.shields.io/badge/GitHub-Repository-181717?logo=github)](https://github.com/Chris-Wolfgang/ETL-Csv)
[![OpenSSF Scorecard](https://api.scorecard.dev/projects/github.com/Chris-Wolfgang/ETL-Csv/badge)](https://scorecard.dev/viewer/?uri=github.com/Chris-Wolfgang/ETL-Csv)

---

## 📦 Installation

```bash
dotnet add package Wolfgang.Etl.Csv
```

**NuGet Package:** [Wolfgang.Etl.Csv on NuGet.org](https://www.nuget.org/packages/Wolfgang.Etl.Csv/)

---

## 📄 License

This project is licensed under the **MIT License**. See the [LICENSE](LICENSE) file for details.

---

## 📚 Documentation

- **GitHub Repository:** [https://github.com/Chris-Wolfgang/ETL-Csv](https://github.com/Chris-Wolfgang/ETL-Csv)
- **API Documentation:** https://Chris-Wolfgang.github.io/ETL-Csv/
- **Formatting Guide:** [docs/README-FORMATTING.md](docs/README-FORMATTING.md)
- **Contributing Guide:** [CONTRIBUTING.md](CONTRIBUTING.md)
- **Cookbook — resumable extraction:** [docs/cookbook/resumable-extraction.md](docs/cookbook/resumable-extraction.md)
- **Cookbook — polymorphic rows (mixed shapes):** [docs/cookbook/polymorphic-rows.md](docs/cookbook/polymorphic-rows.md)
- **Cookbook — streaming record validation:** [docs/cookbook/record-validation.md](docs/cookbook/record-validation.md)
- **Pipeline extensions (`EtlPipeline` CSV source / sink builders):** [docs/pipeline-extensions.md](docs/pipeline-extensions.md)

---

## 🚀 Quick Start

Define a record type, then read or write CSV with a single `await foreach` / `await LoadAsync(...)`.

### Reading a CSV

```csharp
using System.IO;
using System.Threading;
using Wolfgang.Etl.Csv;

var cancellationToken = CancellationToken.None; // or a token from your host

using var reader = new StreamReader("people.csv");
var extractor = new CsvExtractor<Person>(reader);

await foreach (var person in extractor.ExtractAsync(cancellationToken))
{
    Console.WriteLine($"{person.FirstName} {person.LastName} ({person.Age})");
}

// Type declarations follow the top-level statements in a single-file program.
public sealed record Person
{
    public string FirstName { get; set; } = string.Empty;
    public string LastName  { get; set; } = string.Empty;
    public int    Age       { get; set; }
}
```

### Writing a CSV

`CsvLoader<T>.LoadAsync` takes an `IAsyncEnumerable<T>`. If you already have one
(e.g. piped from another extractor), pass it directly. Otherwise, define a tiny
async iterator method to yield your records:

```csharp
using var writer = new StreamWriter("people.csv");
var loader = new CsvLoader<Person>(writer);

await loader.LoadAsync(GetPeopleAsync(), cancellationToken);

static async IAsyncEnumerable<Person> GetPeopleAsync()
{
    yield return new Person { FirstName = "Alice", LastName = "Smith", Age = 30 };
    yield return new Person { FirstName = "Bob",   LastName = "Jones", Age = 25 };
    await Task.CompletedTask;   // satisfies the async signature
}
```

> **Tip:** to load an in-memory collection, call `someCollection.ToAsyncEnumerable()` instead of
> writing an iterator. On .NET 10 and later it is part of the framework (`System.Linq.AsyncEnumerable`);
> on earlier targets add the [`System.Linq.Async`](https://www.nuget.org/packages/System.Linq.Async) package.

That's the full surface for the simplest case. The library auto-maps record properties to CSV columns by name; everything below is opt-in.

---

## ✨ Features

| Feature | Where it lives |
|---|---|
| Async-first read/write of CSV streams | `CsvExtractor<T>`, `CsvLoader<T>` |
| Multi-targeted: net462 → net11.0 | csproj `<TargetFrameworks>` |
| Progress reporting with item count, skip count, line number, bad-data count | `CsvExtractorProgress`, `CsvLoaderProgress` |
| Cancellation support throughout | `CancellationToken` on every async API |
| Skip metadata rows / start at a specific line | `InitialRecordIndex` |
| Resume an interrupted extraction from a checkpoint file ([cookbook](docs/cookbook/resumable-extraction.md)) | `CsvCheckpointExtensions`: `ReadCheckpointAsync`, `WriteCheckpointAsync` |
| Limit how many records get processed (comment and blank lines never count; see [below](#example-comment-and-blank-lines-and-the-item-counts)) | `MaximumItemCount`, `SkipItemCount` (options record) |
| Dry-run a load: enumerate, count and report progress, write nothing | `IsDryRun` (loader options record) |
| Compile-time column mapping (declarative) | `[CsvColumn]`, `[CsvIgnore]` |
| Runtime column mapping (configuration / DB-driven layouts) | `CsvColumnMap`, `ColumnMaps` property |
| Type-safe code-first schema (undecorated / generated types) | `CsvSchemaBuilder<T>`, `CsvSchema`, `Schema` option, builder `Column(...)` / `Schema(...)` |
| Parser-agnostic public surface (no `CsvHelper` types leaked) | `CsvTrimOptions`, `CsvBadDataInfo`, `CsvShouldQuoteContext` |
| Custom delimiter, quote, escape, comment character | `Delimiter`, `Quote`, `Escape`, `Comment`, `AllowComments` |
| Line terminator for written records; skip or surface blank lines when reading | `NewLine` (loader), `IgnoreBlankLines` (extractor) |
| `LeaveOpen` semantics matching .NET conventions | `LeaveOpen` |
| Trim whitespace inside or outside quotes | `TrimOptions` |
| Culture for parsing and formatting numbers and dates (defaults to the host's current culture; see [below](#example-parsing-and-formatting-culture)) | `Culture` (options record) |
| Skip-or-abort policy for rows that fail to parse or convert, and records that fail to write | `ErrorPolicy` (options record) |
| Custom quoting callback | `ShouldQuote` |
| Fluent `EtlPipeline` source / sink builders (see [pipeline extensions](docs/pipeline-extensions.md)) | `EtlPipelineCsvExtensions.CsvExtractor<T>(…)` / `CsvLoader<T>(…)`, `ICsvExtractorBuilder<T>`, `ICsvLoaderBuilder<T>` |

CSV knobs are configured through `CsvExtractorOptions<TRecord>` / `CsvLoaderOptions<TRecord>` passed to the constructor. The settable properties on the stages themselves are `[Obsolete]`.

The stream's text encoding is whatever the `StreamReader` / `StreamWriter` you pass in was constructed with. The `Encoding` property is inert.

### Example: Compile-time column mapping with `[CsvColumn]`

When the CSV's column names don't match your record's property names, decorate properties:

```csharp
public sealed record Person
{
    [CsvColumn(Name = "first_name")]
    public string FirstName { get; set; } = string.Empty;

    [CsvColumn(Name = "last_name")]
    public string LastName { get; set; } = string.Empty;

    [CsvColumn(Name = "dob", Format = "yyyy-MM-dd", Optional = true, Default = "1970-01-01")]
    public DateTime DateOfBirth { get; set; }

    [CsvIgnore]
    public string ComputedDisplayName { get; set; } = string.Empty;
}
```

`CsvColumnAttribute` accepts `Name`, `Index` (0-based), `Optional`, `Format`, and `Default`. `[CsvIgnore]` excludes a property entirely. Records without any of these attributes fall back to by-name mapping: each public property binds to the header column with exactly its name (case-sensitive).

### Example: Runtime column mapping (when the layout isn't known at compile time)

When column positions come from configuration or a database — for example, several supplier files with different column orders all binding into the same DTO — set `ColumnMaps` instead of (or in addition to) attributes:

```csharp
var template = LoadTemplateFromDb("supplier-a"); // 1-based positions per the user's domain

var extractor = new CsvExtractor<ProductRecord>
(
    reader,
    new CsvExtractorOptions<ProductRecord>
    {
        InitialRecordIndex = template.StartRow,
        HasHeaderRecord = false,
        ColumnMaps = new[]
        {
            new CsvColumnMap(nameof(ProductRecord.ProductNumber)) { Index = template.ProductNumberColumn - 1 },
            new CsvColumnMap(nameof(ProductRecord.RetailPrice))   { Index = template.RetailPriceColumn   - 1 },
            new CsvColumnMap(nameof(ProductRecord.MSRP))          { Index = template.MsrpColumn          - 1 },
        },
    }
);
```

When `ColumnMaps` is non-null and non-empty, runtime maps override any attribute-based mapping for that instance. See the runnable example under [`examples/Wolfgang.Etl.Csv.Examples.DynamicTemplates/`](examples/Wolfgang.Etl.Csv.Examples.DynamicTemplates/).

### Example: Type-safe schema builder (for records you can't decorate)

When the record is a third-party or generated type you can't put `[CsvColumn]` on — or you'd rather keep the layout in code — describe it with `CsvSchemaBuilder<T>`. Property selectors are compile-time checked and survive a rename, and `.Build()` produces a `CsvSchema` that lists exactly the columns you describe:

```csharp
var schema = new CsvSchemaBuilder<Order>()
    .Column(o => o.Id,       name: "order_id")
    .Column(o => o.PlacedOn, name: "placed_at", format: "yyyy-MM-dd")
    .Column(o => o.Total,    name: "amount",    format: "0.00")
    .Build();

var extractor = new CsvExtractor<Order>(reader, new CsvExtractorOptions<Order> { Schema = schema });
var loader    = new CsvLoader<Order>(writer,    new CsvLoaderOptions<Order>    { Schema = schema });
```

In a pipeline, chain the same columns straight onto the extractor or loader builder; they become that stage's `CsvSchema`. Pass a built schema with `.Schema(schema)` instead:

```csharp
await EtlPipeline
    .Create()
    .CsvExtractor<Order>("orders.csv")
    .Column(o => o.Id,       name: "order_id")
    .Column(o => o.PlacedOn, name: "placed_at", format: "yyyy-MM-dd")
    .CsvLoader("orders-out.csv")
    .Schema(schema)
    .RunAsync();
```

`.Column(selector, name, index, format, optional, default)` mirrors every `[CsvColumn]` / `CsvColumnMap` field. A column binds by name or by index, not both: passing a non-blank `name` together with a non-negative `index`, or a blank `name`, throws `ArgumentException` (stricter than `[CsvColumn]`, which tolerates both); pass neither to bind by the property's own name. A schema maps **only the columns it lists** — a public property you leave out is neither read nor written — whereas an attributed record keeps every unlisted public property mapped by name (attributes adjust that default map). To get the attributed behaviour as a schema, start from `CsvSchema.For<T>()`, which includes every mapped property. `Schema` overrides attribute resolution for that instance and is mutually exclusive with `ColumnMaps`; leaving both unset keeps attribute behaviour. A schema is bound to the record type it was built for — an extractor or loader for a different type rejects it at construction. `CsvSchema.For<T>()` reifies a type's attribute-resolved mapping as a `CsvSchema` you can inspect (`RecordType`, `Columns`). See the runnable example under [`examples/Wolfgang.Etl.Csv.Examples.SchemaBuilder/`](examples/Wolfgang.Etl.Csv.Examples.SchemaBuilder/).

### Example: Progress reporting

```csharp
var progress = new Progress<CsvExtractorProgress>(p =>
    Console.WriteLine($"Item {p.CurrentItemCount} (line {p.CurrentLineNumber}); skipped {p.CurrentSkippedItemCount}; bad data {p.CurrentBadDataCount}"));

await foreach (var person in extractor.ExtractAsync(progress, cancellationToken))
{
    // ...
}
```

`ReportingInterval` on `CsvExtractorOptions<TRecord>` / `CsvLoaderOptions<TRecord>` controls how often progress is sampled (the setter inherited from `ExtractorBase` / `LoaderBase` is deprecated).

### Example: Handling rows that fail to parse

A row that fails type conversion or mapping goes through `ErrorPolicy`, which comes from
`ExtractorOptions` in `Wolfgang.Etl.Abstractions`. The default is fail-fast: the exception propagates
out of `ExtractAsync`. Return `ItemErrorAction.Skip` to drop the row and keep going. Skipped rows are
counted in `CurrentErrorItemCount` on the extractor and its progress report.

Every read or write failure in the CSV data is a `CsvDataException`, both in the policy
(`context.Exception`) and when it propagates. `Kind` says what failed (`Conversion`, `MissingHeader`,
`MissingField`, `MalformedRecord`, `Write`, or `Other`), and `LineNumber`, `ColumnNumber`,
`ColumnName` and `RawRecord` say where. `InnerException` is set only when your own code threw, such as
a property getter during a write. New kinds may be added, so keep a default arm when you switch on
`Kind`:

```csharp
catch (CsvDataException ex) when (ex.Kind == CsvDataErrorKind.MissingHeader)
{
    Console.Error.WriteLine($"The file is missing column(s) {ex.ColumnName}.");
}
```

The library does **not** log CSV record contents by default, because bad rows can contain PII. Log
them from the policy yourself if you want them. `LogDebug` keeps raw values out of normal logs:

```csharp
var extractor = new CsvExtractor<Person>
(
    reader,
    new CsvExtractorOptions<Person>
    {
        ErrorPolicy = context =>
        {
            _logger.LogDebug(context.Exception, "Skipping a CSV row that failed to parse");
            return ItemErrorAction.Skip;
        },
    }
);
```

The older `BadDataFound` and `ReadingExceptionOccurred` callbacks are `[Obsolete]`. They still fire,
but only to observe. `ErrorPolicy` decides whether a row is skipped or aborts the run.

`CsvLoader<T>` consults `ErrorPolicy` too, for a record that cannot be written (for example
because reading a property or converting a field threw). Each record is formatted into a row
buffer first, so `ItemErrorAction.Skip` drops the record without leaving a half-written row,
counts it in `CurrentErrorItemCount` on the loader and its progress report, and keeps loading.
The default policy aborts, as before. A record type with no column layout (one that implements
`IEnumerable`, which throws `InvalidOperationException`) and a failure in the destination writer
itself always abort. To drop records before they are written, use `Validators` with
`OnValidationFailure = CsvValidationFailureAction.Skip`.

### Example: Parsing and formatting culture

Numbers and dates are parsed and formatted with `Culture` from the options record. Left unset, it is the
current culture of the thread that starts the run, so the same file can read differently on another
machine: on a de-DE host `9.99` is read as `999`, and `9.99m` is written as `"9,99"`. For files exchanged
between systems, set the culture the file was produced in, usually `CultureInfo.InvariantCulture`:

```csharp
using System.Globalization;

var extractor = new CsvExtractor<Order>(reader, new CsvExtractorOptions<Order> { Culture = CultureInfo.InvariantCulture });
var loader    = new CsvLoader<Order>(writer,    new CsvLoaderOptions<Order>    { Culture = CultureInfo.InvariantCulture });
```

A per-column `Format` is still applied with this culture.

### Example: Comment and blank lines and the item counts

Comment lines (with `AllowComments`), blank lines (with `IgnoreBlankLines`, the default) and any lines before
`InitialRecordIndex` are not records. They never count toward `SkipItemCount`, `MaximumItemCount`,
`CurrentItemCount` or `CurrentSkippedItemCount`; only real data rows do. With `SkipItemCount = 1` and
`MaximumItemCount = 2`, a file with comments and blank lines between its data rows still yields the 2nd and
3rd data rows. Line numbers in progress reports and errors stay physical source lines.

If you set `IgnoreBlankLines = false`, a blank line is surfaced to the parser as a row and is counted.

### Example: Polymorphic rows (mixed shapes in one file)

Bind each row to a different concrete type chosen by a discriminator column — a header/detail/trailer
file, for instance. Build a `CsvDiscriminator<TBase>` and set it on the extractor (and the loader, to
write the shapes back). Full walkthrough: [docs/cookbook/polymorphic-rows.md](docs/cookbook/polymorphic-rows.md).

```csharp
var discriminator = new CsvDiscriminatorBuilder<LedgerRow>(columnIndex: 0)
    .Map<HeaderRow>("HDR", headerColumns)
    .Map<PaymentRow>("PMT", paymentColumns)
    .Map<TrailerRow>("TRL", trailerColumns)
    .Build();

var extractor = new CsvExtractor<LedgerRow>
(
    reader,
    new CsvExtractorOptions<LedgerRow>
    {
        HasHeaderRecord = false, Discriminator = discriminator
    }
);
// each yielded row is a HeaderRow / PaymentRow / TrailerRow
```

### Example: Streaming record validation

Run per-record validators after each row binds and choose a failure policy — `Skip` drops dirty rows,
counts them, and reports each, instead of aborting the batch. The same trio works on `CsvLoader<TRecord>`.
Full walkthrough: [docs/cookbook/record-validation.md](docs/cookbook/record-validation.md).

```csharp
var extractor = new CsvExtractor<Order>
(
    reader,
    new CsvExtractorOptions<Order>
    {
        Validators =
        [
            CsvValidator.NotNullOrEmpty<Order>(o => o.OrderNumber, nameof(Order.OrderNumber)),
            CsvValidator.GreaterThan<Order>(o => o.Quantity, 0, nameof(Order.Quantity)),
        ],
        OnValidationFailure = CsvValidationFailureAction.Skip,
        InvalidRecordHandler = bad => _logger.LogWarning("Row {Line}: {Why}", bad.LineNumber, string.Join("; ", bad.Failures)),
    }
);
```

---

## 🎯 Supported Frameworks

This library targets:

- **.NET Framework:** 4.6.2
- **.NET Standard:** 2.0, 2.1
- **.NET:** 5.0, 6.0, 7.0, 8.0, 10.0, 11.0

The out-of-support 5.0–7.0 targets exist for binary compatibility with `Wolfgang.Etl.Abstractions`, which ships per-runtime assemblies: an `init`-only setter's `IsExternalInit` modreq has a different identity in its `netstandard2.0` and `net5.0+` builds, so a `netstandard`-compiled Wolfgang.Etl.Csv running on .NET 5–7 would fail with `MissingMethodException` when it sets an inherited option (for example `SkipRecordCount` forwarding to `SkipItemCount`). Each Wolfgang.Etl.Csv assembly is compiled against the matching Abstractions assembly instead.

See the [NuGet package page](https://www.nuget.org/packages/Wolfgang.Etl.Csv/) for the authoritative per-TFM compatibility matrix.

**Test matrix.** Every pull request runs the unit tests on five legs: Linux x64, Linux ARM64 (`ubuntu-24.04-arm`), Windows x64, Windows ARM64 (`windows-11-arm`) and macOS ARM64. Each leg runs the test target frameworks that runtime supports there: Windows x64 runs every one, .NET Framework 4.6.2-4.8.1 included; Linux x64 runs .NET Core 3.1 and .NET 5.0 and later; the ARM64 and macOS legs run .NET 6.0 and later. The ARM64 legs run on public repositories only. A Native AOT smoke app is also published and run on linux-x64 and linux-arm64.

### Trim / NativeAOT

**Wolfgang.Etl.Csv is not trim-safe and not NativeAOT-compatible.** It binds records by reflecting over the record type's members at run time (including type-converter constructors and members beyond what `DynamicallyAccessedMembers(PublicProperties)` can express).

The public `CsvExtractor` and `CsvLoader` constructors are annotated `[RequiresUnreferencedCode]`. Consumer projects with `PublishTrimmed=true` will see `IL2026` warnings on every call site, prompting the caller to either:
- Suppress at the call site (acknowledges the risk), or
- Annotate the calling method `[RequiresUnreferencedCode]` (propagates the contract), or
- Avoid trimming for assemblies that use this library.

A Native AOT publish (`PublishAot=true`) additionally reports `IL3050` (`[RequiresDynamicCode]`) warnings; they come from the parser the library uses internally. The library's own reflection paths carry `[RequiresDynamicCode]` internally, so the public constructors surface only `IL2026`.

---

## 🔍 Code Quality & Static Analysis

This project enforces **strict code quality standards** through **8 specialized analyzers** and custom async-first rules:

### Analyzers in Use

1. **Microsoft.CodeAnalysis.NetAnalyzers** - Built-in .NET analyzers for correctness and performance
2. **Roslynator.Analyzers** - Advanced refactoring and code quality rules
3. **AsyncFixer** - Async/await best practices and anti-pattern detection
4. **Microsoft.VisualStudio.Threading.Analyzers** - Thread safety and async patterns
5. **Microsoft.CodeAnalysis.BannedApiAnalyzers** - Prevents usage of banned synchronous APIs
6. **Meziantou.Analyzer** - Comprehensive code quality rules
7. **SonarAnalyzer.CSharp** - Industry-standard code analysis
8. **Microsoft.CodeAnalysis.PublicApiAnalyzers** - Tracks the shipped public surface (RS0016/RS0017)

### Async-First Enforcement

This library uses **`BannedSymbols.txt`** to prohibit synchronous APIs and enforce async-first patterns:

**Blocked APIs Include:**
- ❌ `Task.Wait()`, `Task.Result` - Use `await` instead
- ❌ `Thread.Sleep()` - Use `await Task.Delay()` instead
- ❌ Synchronous file I/O (`File.ReadAllText`) - Use async versions
- ❌ Synchronous stream operations - Use `ReadAsync()`, `WriteAsync()`
- ❌ `Parallel.For/ForEach` - Use `Task.WhenAll()` or `Parallel.ForEachAsync()`
- ❌ Obsolete APIs (`WebClient`, `BinaryFormatter`)

**Why?** To ensure all code is **truly async** and **non-blocking** for optimal performance in async contexts.

---

## 🛠️ Building from Source

### Prerequisites
- [.NET 11.0 SDK](https://dotnet.microsoft.com/download) — required to build the highest TFM (`net11.0`; `global.json` pins 11.0.100). Older TFM targets (`net462`, `netstandard2.0`/`2.1`, `net5.0`–`net10.0`) compile through the .NET 11 SDK; you don't need additional SDKs installed.
- Optional: [PowerShell Core](https://github.com/PowerShell/PowerShell) for formatting scripts

### Build Steps

```bash
# Clone the repository
git clone https://github.com/Chris-Wolfgang/ETL-Csv.git
cd ETL-Csv

# Restore dependencies
dotnet restore

# Build the solution
dotnet build --configuration Release

# Run tests
dotnet test --configuration Release

# Run code formatting (PowerShell Core)
pwsh ./scripts/format.ps1
```

### Code Formatting

This project uses `.editorconfig` and `dotnet format`:

```bash
# Format code
dotnet format

# Verify formatting (the PR workflow does not run this; see docs/README-FORMATTING.md)
dotnet format --verify-no-changes
```

See [docs/README-FORMATTING.md](docs/README-FORMATTING.md) for detailed formatting guidelines.

### Building Documentation

This project uses [DocFX](https://dotnet.github.io/docfx/) to generate API documentation:

```bash
# Install DocFX (one-time setup)
dotnet tool install -g docfx

# Generate API metadata and build documentation
cd docfx_project
docfx metadata  # Extract API metadata from source code
docfx build     # Build HTML documentation

# Documentation is generated in docfx_project/_site/
```

The documentation is built and deployed to GitHub Pages when a release is published: `release.yaml` calls the reusable `docfx.yaml` workflow, which can also be run by hand (`workflow_dispatch`).

**Local Preview:**
```bash
# Serve documentation locally (with live reload)
cd docfx_project
docfx build --serve

# Open http://localhost:8080 in your browser
```

**Documentation Structure:**
- `docfx_project/` - DocFX configuration and source files
- `docfx_project/_site/` - Generated HTML documentation (published to GitHub Pages; not committed)
- `docs/` - Hand-written docs: ADRs, cookbook, workflow notes
- `docfx_project/index.md` - Main landing page content
- `docfx_project/docs/` - Additional documentation articles
- `docfx_project/api/` - Auto-generated API reference YAML files

---

## 🤝 Contributing

Contributions are welcome! Please see [CONTRIBUTING.md](CONTRIBUTING.md) for:
- Code quality standards
- Build and test instructions
- Pull request guidelines
- Analyzer configuration details

---


## 🙏 Acknowledgments

- [**CsvHelper**](https://joshclose.github.io/CsvHelper/) by Josh Close — the underlying CSV parser and writer. Dual-licensed under MS-PL and Apache 2.0; both are MIT-compatible.
- [**Wolfgang.Etl.Abstractions**](https://github.com/Chris-Wolfgang/ETL-Abstractions) — the `ExtractorBase<T, TProgress>` / `LoaderBase<T, TProgress>` contracts this library implements.
- [**Wolfgang.Etl.TestKit.Xunit**](https://github.com/Chris-Wolfgang/ETL-Abstractions) — provides the `ExtractorBaseContractTests` / `LoaderBaseContractTests` used to verify behavioural conformance.

