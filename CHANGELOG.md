# Changelog

All notable changes to this project will be documented in this file.

The format is based on [Keep a Changelog](https://keepachangelog.com/en/1.1.0/),
and this project adheres to [Semantic Versioning](https://semver.org/spec/v2.0.0.html).

## [Unreleased]

### Added

### Changed

### Deprecated

### Removed

### Fixed

### Security


## [0.13.0] - 2026-12-31

### Breaking changes

- The pipeline builders take a column mapping directly: `Column(o => o.Id, name: "order_id", format: ...)` (the same parameters as `CsvSchemaBuilder<T>.Column`) and `Schema(schema)` on both `ICsvExtractorBuilder<T>` and `ICsvLoaderBuilder<T>`, so a mapping no longer needs a separate `CsvSchemaBuilder` and an options record. The chained columns become the stage's `CsvSchema`, so they behave exactly like the equivalent schema. Mixing them with `ColumnMaps(...)`, or `Column(...)` with `Schema(...)`, throws at the call. Adding the members breaks any type outside this library that implements the two interfaces. (#940)
- `ICsvExtractorBuilder<T>` and `ICsvLoaderBuilder<T>` gain `SkipItemCount(int)` and `MaximumItemCount(int)`, so the loader builder can now set both. On the extractor builder, `SkipRecordCount(int)` and `MaxRecordCount(int)` are deprecated aliases of the new members. Adding members to the two interfaces breaks any type outside this library that implements them. Deprecated, because each one configures an already-constructed stage through its deprecated setters: the `CsvExtractor(pipeline, extractor)` and `CsvLoader(pipeline, loader)` builder overloads (configure the stage through its options constructor and use `From(extractor)` / `To(loader)`, or use a path or stream overload), the `BadDataFound` / `ReadingExceptionOccurred` builder members (use `ErrorPolicy`), and `ResumeFromCheckpointAsync` (read the count with `ReadCheckpointAsync` and pass it as `SkipItemCount` on `CsvExtractorOptions`). (#939)
- Add `CsvColumnMap.IndexNotSet` (`-1`), the index that means "bind by name". `CsvColumnMap.Index` now throws `ArgumentOutOfRangeException` for values below it. `CsvColumnAttribute.Index` does the same; when the attribute is declared on a property, reading the record type's layout (or `CsvSchema.For<T>()`) fails with `InvalidOperationException` naming the property and type. Before this change, such values were quietly treated as "bind by name". (#961)
- Read and write failures in the CSV data now throw `CsvDataException`, the library's own type, instead of CsvHelper's (`TypeConverterException`, `HeaderValidationException`, `MissingFieldException`, `WriterException` and the rest). `Kind` (`CsvDataErrorKind`: `Conversion`, `MissingHeader`, `MissingField`, `MalformedRecord`, `Write`, `Other`) says what failed; `LineNumber`, `ColumnNumber`, `ColumnName` and `RawRecord` say where. The same instance reaches `ErrorPolicy` (`ItemErrorContext.Exception`), the deprecated `ReadingExceptionOccurred` callback, and the caller when it propagates. `InnerException` is set only when the caller's own code threw (for example a property getter during a write) and never holds a CsvHelper exception. Replace `catch` clauses and `ErrorPolicy` type checks on CsvHelper exception types with `CsvDataException` and its `Kind`. (#943)
- CsvHelper is no longer visible to your compilation: the package still depends on it and ships it at run time, but a project that referenced `CsvHelper.*` types only through Wolfgang.Etl.Csv now needs its own `CsvHelper` package reference. CsvHelper is an implementation detail and may be upgraded or replaced without notice; a test now fails if any public signature exposes one of its types. (#942)
- Two setup mistakes no longer surface as CsvHelper's exceptions or as bad data. A record type that implements `IEnumerable` (for example `string`, `List<string>`, a dictionary, `ExpandoObject`, or your own class that implements `IEnumerable`) wherever its column layout is needed throws `InvalidOperationException` ("The type List`1 cannot be mapped to columns because it implements IEnumerable.") on every path: read or written, with or without a header, by convention or through `CsvColumn`/`CsvIgnore` attributes, as a discriminated row or record, mapped in a `CsvDiscriminatorBuilder`, or written as a record declared as `object`. Before, the attribute and `CsvDiscriminatorBuilder` paths threw CsvHelper's `ConfigurationException`, and the others reported a `CsvDataException` (passed to `ReadingExceptionOccurred` and the `ErrorPolicy` on read). It is now a setup error: it aborts the run without reaching `ReadingExceptionOccurred` or the `ErrorPolicy`. It is raised when the header is checked or written (a header needs the layout), otherwise at the first record of that type, before any of that record's fields is written; records written before it stay written. A `CsvDiscriminator` whose `Mapping` is set directly still wraps it in `TargetInvocationException`, as it wraps every layout failure. Rows read as `object` and dictionary or dynamic records written without a header are written by their own keys and are unchanged. A missing field of a row read as `object` (`row.Missing`, or `((IDictionary<string, object?>)row)["Missing"]`) throws `KeyNotFoundException` instead of `CsvHelperException`, with the same message. (#969)

### Added

- `CsvExtractorOptions<TRecord>.Culture` and `CsvLoaderOptions<TRecord>.Culture` choose the culture used to parse and format numbers and dates. Unset, the host's current culture is used as before; set `CultureInfo.InvariantCulture` for files exchanged between systems, so that `9.99` is not read as `999` on a de-DE host. (#909)
- `CsvLoader<T>` now consults the inherited `ErrorPolicy` for a record that cannot be written: `ItemErrorAction.Skip` drops the record without leaving a half-written row and counts it in the new `CsvLoaderProgress.CurrentErrorItemCount`; the default policy still aborts. A record type with no column layout (one that implements `IEnumerable`) is a setup error: its `InvalidOperationException` aborts the load without consulting the policy. (#970)

### Fixed

- Checkpoint writes and the path-based loader builder replace the destination without a check-then-move window, so two writers creating the same new file no longer make a valid write fail with `IOException` on net462 / netstandard hosts; net5.0-net7.0 now use the atomic overwrite move too. (#862)
- A `BadDataFound` callback that throws now aborts extraction with the caller's own exception, unwrapped and not routed to `ErrorPolicy`; before, a `Skip` policy swallowed it and dropped the rest of the file. (#859)
- An empty `Delimiter` now fails when a path-based extractor pipeline is composed, and the deprecated `CsvExtractor.Delimiter` setter rejects it at once, instead of failing mid-enumeration. (#862)
- Cached class maps are now fully initialised before they are shared, so the first parallel runs for a record type no longer race to mutate the same map. (#860)
- `ColumnMaps` and `CsvSchema` now bind the most-derived declaration of a `new`-shadowed property and ignore indexers, instead of failing with a bare duplicate-key `ArgumentException`. (#860)
- A `Default` on a non-string property (through `[CsvColumn(Default = ...)]`, `CsvColumnMap.Default` or `CsvSchemaBuilder.Column(..., @default: ...)`) is now converted to the property's type, using the column's `Format` and the extractor's culture, when the column is missing or empty. Before, extraction failed at the start with an `ArgumentException`. A default text that does not convert fails the row with a `CsvDataException` of kind `Conversion`. (#952)
- `CsvLoader` now quotes a field that contains a lone carriage return or line feed. The default quoting rule only looked for the whole `NewLine` string (`\r\n` by default), so a field holding just `\n` or `\r` was written unquoted and a reader split its record in two. The default rule is now the library's own and documented on `CsvLoaderOptions.ShouldQuote`: a field is quoted when it contains the quote character, the delimiter, the `NewLine` string, a carriage return or a line feed, or starts or ends with a space. A custom `ShouldQuote` is unaffected. (#944)
- A name-based `Discriminator` whose column is missing from the header now fails with a "column not found" error instead of treating every row as an unknown discriminator value, and a negative `ColumnIndex` is rejected when the extractor is constructed. (#859)
- A dry run through the path-based loader builder (`.CsvLoader(path).IsDryRun(true)`) no longer touches the destination. It used to commit its empty temporary file, which replaced an existing destination with an empty file, or created an empty file where none existed. (#907)
- Two `[CsvColumn]` properties bound to the same index or name, and two `ColumnMaps` entries with the same `Name`, are now rejected instead of silently reading the same field. (#860)
- `CsvExtractor` now observes cancellation before it reads the preamble, the header and the `SkipItemCount` window, so a cancelled run stops without consuming the skipped rows. (#859)
- `CsvExtractorProgress.CurrentLineNumber` now counts blank lines at the end of the source, as its documentation says (every physical line counts). Before, the final report stopped at the last record or comment, so a file ending in blank lines reported fewer lines than it has. (#953)
- `CsvLoaderProgress.CurrentLineNumber` is now the physical line of the output file: a line break inside a quoted field (or a header name) moves it on, where it used to count rows. A loader validation failure (`CsvValidationException.LineNumber`, `CsvInvalidRecord.LineNumber`) now reports the output line the record would have started on - with a header, the first record is line 2 - instead of the record's position in the input. The record count stays `CurrentItemCount`. (#908)
- Reading a record without a header whose collection member holds collections that re-read the same member (`List<List<T>>`, `T[][]`, `IEnumerable<IList<T>>`, `Dictionary<string, Dictionary<string, T>>`) now fails the record as a conversion error instead of overflowing the stack, which ended the process. (#963)
- Rows skipped for an unmapped discriminator value, an unmapped runtime type or a null record now log their own Debug event (EventId 4 `SkippedUnmappedRecord`, EventId 15 `SkippedNullRecord`) instead of `Skipped item N of <SkipItemCount>`, which misreported them as part of the skip window. (#871)
- `CsvExtractorProgress` and `CsvLoaderProgress` now carry `StartedAt` and `Elapsed`, so `ItemsPerSecond` and `EstimatedRemaining` report real values instead of 0 and null for the whole run. (#906)
- `CsvSchemaBuilder<T>.Build()` and `CsvSchema.For<T>()` now throw `InvalidOperationException` when a property is mapped twice or two columns bind the same index or name. Before, the schema was accepted and the extractor or loader that used it threw `ArgumentException` at its first record. (#905)

### Documentation

- `CsvLoaderOptions.TrimOptions` now documents that only `CsvTrimOptions.Trim` applies when writing; `CsvTrimOptions.InsideQuotes` is a reading option and does nothing on its own in the loader. (#954)

### Internal

- Update `Wolfgang.Etl.Abstractions`, `Wolfgang.Etl.TestKit` and `Wolfgang.Etl.TestKit.Xunit` to 0.29.0. No source or test changes were required. (#794)
- Update `Wolfgang.Etl.Abstractions`, `Wolfgang.Etl.TestKit` and `Wolfgang.Etl.TestKit.Xunit` to 0.30.0. No source or test changes were required. (#928)
- `PackageValidationBaselineVersion` advances to 0.12.0 now that the release is on the NuGet CDN, so the next release validates its API surface against what actually shipped. (#796)
- The library's binder no longer names the parser's exception types: the reader and writer now say which exceptions are their own, and an empty layout fails registration with an `InvalidOperationException` (no public path builds one). Every `CsvDataException` a caller sees is unchanged. (#967)
- Column layouts (attributes, `ColumnMaps`, schemas and the default convention) are now decided by a library-owned binding model instead of CsvHelper class maps; files read and write exactly as before. (#956)
- Records whose layout binds a collection-typed property or constructor parameter now read and write through the library-owned binder instead of CsvHelper's class maps; they read and write as before, failures included. No run binds records through CsvHelper's class maps any more. (#963)
- Move the CsvHelper trim-option mapping into the engine and add a test that keeps CsvHelper references inside `Engine/`. (#975)
- `CsvDiscriminatorBuilder` no longer builds a CsvHelper class map and write delegate for each mapped type; a discriminator now carries only the library's own layouts, which every extract and load already binds through. (#964)
- Rows read as `object` and dictionary or dynamic records written now go through the library-owned binder instead of CsvHelper; they read and write as before, failures included. A row read as `object` is now a `Wolfgang.Etl.Csv.Binding.FastDynamicObject` rather than CsvHelper's `FastDynamicObject` (same `GetType().Name`, interfaces and behaviour; only its namespace and assembly differ). (#962)
- The engine's reader and writer now raise the library's `CsvDataException` themselves, from the parser's exceptions and from the binder's failures alike, and the translation lives with them; no code outside the engine handles a CsvHelper exception. Every `CsvDataException` a caller sees is unchanged. (#969)
- `CsvExtractor` now reads through an internal engine seam instead of calling CsvHelper directly; behaviour is unchanged. (#950)
- `CsvLoader` now writes through an internal engine seam instead of calling CsvHelper directly; behaviour is unchanged. (#951)
- Tests now cover the last mutation survivors from #404 (duplicate [CsvColumn] index 0, attributes inherited through overrides, the first BadDataFound callback exception and the header rethrow); the remaining mutants that cannot change behaviour are marked equivalent with the reason. (#924)
- Records are now read through a library-owned binder instead of CsvHelper class maps; files read exactly as before, failures included. (#958)
- The library no longer carries the unused CsvHelper class-map binding path; every extract and load already reads and writes records through the library's own binder, so nothing a caller sees changes. (#966)
- `CsvExtractor` and `CsvLoader` drop their internal progress-timer injection constructor and `CreateProgressTimer` override and inherit the base progress timer unchanged; tests now drive progress ticks through TestKit's `ManualProgressTimerCore`. No behaviour change for consumers. (#873)
- Releases are now cut by pushing a `v*` tag: `release.yaml` attaches every asset to a draft release, then publishes it, so the repository can turn on immutable releases. A release published directly from the GitHub UI is refused. (#922)
- Field values are now converted to and from text by library-owned converters that reproduce the previous parsing and formatting rules exactly. (#957)
- Records are now written through a library-owned binder instead of CsvHelper class maps; files are written exactly as before, failures included. (#959)

## [0.12.0] - 2026-12-07

### Fixed

- `CsvCheckpointExtensions.WriteCheckpointAsync` writes each checkpoint through its own uniquely named temporary file (`<path>.<random>.tmp`) instead of a fixed `<path>.tmp`, so concurrent writers of the same checkpoint no longer collide and a stale temporary file is never reused. (#704)

### Internal

- `PackageValidationBaselineVersion` advances to 0.11.0 now that the package is on the NuGet CDN, so the next release validates its API surface against what actually shipped. (#755)

## [0.11.0] - 2026-11-23

### Added

- Add `CsvSchemaBuilder<T>` and `CsvSchema` — a fluent, type-safe, code-first column mapping for record types you cannot decorate with `[CsvColumn]`, applied through the new `Schema` option on `CsvExtractorOptions<TRecord>` / `CsvLoaderOptions<TRecord>` (mutually exclusive with `ColumnMaps`); `CsvSchema.For<T>()` reifies a type's attribute-resolved mapping for inspection. (#167)
- The package now also ships a `net11.0` build. (#734)
- Add the standard `()`, `(string)` and `(string, Exception)` constructors to `CsvValidationException`; exceptions built with them report `LineNumber` 0 and an empty `Failures` list. (#748)

### Fixed

- The path-based `CsvExtractor` / `CsvLoader` pipeline factories reject an empty or whitespace path up front, the builder's `InitialRecordIndex(...)` rejects a value below 1 at the call (naming `oneBasedIndex`), a direct-init `CsvDiscriminator` whose values collide under its `Comparer` or that maps one type twice now throws `InvalidOperationException` instead of letting the last entry win, `CsvValidationResult.Fail(...)` copies the caller's array, `BuildFromColumnMaps` reports an unknown property with `ParamName` `columnMaps`, and `WriteCheckpointAsync` removes its `.tmp` file when the write itself fails. (#590)
- `CsvCheckpointExtensions.WriteCheckpointAsync` now rejects a negative count with `ArgumentOutOfRangeException` and flushes the temporary file to disk before the atomic rename, so a power loss cannot leave an empty checkpoint. `ReadCheckpointAsync` reports a negative value in the file as `FormatException` (the documented failure) instead of letting it surface later from the skip-count setter. (#713)
- ColumnMaps (and CsvDiscriminator.PerTypeColumnMaps) are now copied into a private immutable list when assigned. Editing the list you passed in afterwards, for example `maps[0] = new CsvColumnMap(...)`, no longer affects an extractor or loader built from it, and the list read back cannot be cast to a mutable collection. (#723)
- The path-based `EtlPipeline.CsvExtractor<T>(path)` builder now disposes the `StreamReader` it opened if constructing the extractor or replaying a configuration step throws, so the file handle is not left open.
- `ResumeFromCheckpointAsync<TRecord>` now carries the same `DynamicallyAccessedMembers(PublicProperties)` annotation on `TRecord` as `CsvExtractor<TRecord>`, so trimmed and Native AOT callers no longer see an IL2091 warning flow through it.
- `[CsvIgnore]` and `[CsvColumn]` are now honoured on properties inherited from a base class and on properties overridden in a derived class. Previously an inherited `[CsvIgnore]` property was written by `CsvLoader`, required in the header by `CsvExtractor`, and attributes on an overridden `virtual` property were lost; `CsvSchema.For<T>()` had the same override gap. (#708)
- `InitialRecordIndex` now discards the preamble as raw lines before the CSV parser sees them. Previously a blank line, a comment line (with `AllowComments`) or a quote character in the banner made the skip overshoot and consume the header or the whole file. Reported line numbers are unchanged (physical source lines). (#711)
- `ICsvLoaderBuilder<T>` configuration setters now throw `InvalidOperationException` once `RunAsync` has been called, matching `ICsvExtractorBuilder<T>`, instead of silently applying to the next run (which, for a path sink, reopened and overwrote the file).
- The path-based `CsvLoader(path)` pipeline terminator now validates the options before opening (and truncating) the target file, and disposes the `StreamWriter` it opened if constructing the loader or wiring the sink throws.
- `CsvLoaderProgress.CurrentLineNumber` now reports the line most recently written, as documented; it used to report one more (for example 5 after a header and three records).
- `CsvLoader` now checks `MaximumItemCount` before pulling the next item from its source, so a one-shot upstream no longer loses one item past the limit, and it honours an already-cancelled token before writing the header row. (#710)
- `CsvExtractor` and `CsvLoader` now validate their options record at construction: a null or empty `Delimiter` (and, for the loader, `NewLine`) and a name-based `Discriminator` combined with `HasHeaderRecord = false` throw `ArgumentException` naming `options`, instead of failing mid-enumeration with an `IndexOutOfRangeException` or a `ReaderException` that a skip `ErrorPolicy` could swallow. (#714)
- The path-based `CsvExtractor<T>(path)` pipeline builder now opens its file when the pipeline is enumerated, not when it is composed, so an abandoned, cancelled-before-start or sink-failed pipeline no longer leaks a file handle, and the pipeline can be enumerated more than once. The path-based `CsvLoader(path)` sink now writes to a temporary file that replaces the destination only when the run succeeds, so a failed or cancelled run (for example a missing source file) no longer truncates an existing output file; a second `RunAsync` on the same sink throws `InvalidOperationException` instead of overwriting the first run's output. (#712)
- A reused `CsvExtractor` / `CsvLoader` now resets its CSV-specific progress counters (`CurrentLineNumber`, `CurrentBadDataCount`, `CurrentInvalidItemCount`) and the loader's invalid-record ordinal at the start of every run, matching the base counters, instead of accumulating them across runs.
- The runtime `ColumnMaps` class-map cache no longer returns a stale map when the same list is repopulated with a different layout, and no longer pins every list it has seen for the life of the process: entries are held weakly by list instance and revalidated against a snapshot of the list's contents. (#709)
- `CsvValidator.GreaterThan`, `InRange` and `MaxLength` failure messages now format their thresholds with the invariant culture, so the message text (and `CsvValidationException.Message`) is the same on every host culture (for example `9.99`, not `9,99` under de-DE).

### Documentation

- Document that comment and blank lines never count toward SkipItemCount, MaximumItemCount or the item count. (#716)
- The `CsvDiscriminator<TBase>` and `CsvLoader<TRecord>.Discriminator` XML docs now say the loader writes each record with its concrete type's own mapping and does not emit the discriminator value itself.
- `ICsvExtractorBuilder<T>` now documents that its configuration setters throw `InvalidOperationException` once a pipeline operator has materialized the extractor.
- `CsvExtractorOptions<TRecord>.LeaveOpen` and `CsvLoaderOptions<TRecord>.LeaveOpen` now say the reader/writer is closed (or left open) when the run completes, not when the stage is disposed. (#638)
- `CsvLoaderOptions<TRecord>` and the README now say that `CsvLoader<TRecord>` does not consult the inherited `ErrorPolicy` (a record that fails partway through cannot be withdrawn), and point at validators with `Skip` for dropping records before they are written.
- The `[Obsolete]` messages on the `SkipRecordCount` / `MaxRecordCount` setters of `CsvExtractor<TRecord>` and `CsvLoader<TRecord>` now name `SkipItemCount` / `MaximumItemCount` on the options record, instead of the options aliases that are themselves obsolete. (#638)
- The `CsvExtractor<TRecord>` and `CsvLoader<TRecord>` options constructors now document the `ArgumentException` thrown when the options set both `Schema` and `ColumnMaps`, or a `Schema` built for another record type.
- The resumable-extraction cookbook, example and `CsvCheckpointExtensions` docs now explain that `SkipItemCount` skips raw rows rather than committed records, and give the counter to checkpoint when validators, an `ErrorPolicy` or a discriminator can drop rows. The pipeline-extensions guide's `Through` sample now compiles, and its configuration section and the README schema-builder section no longer overstate what the fluent builders and `CsvSchema` do. (#716)
- `CsvValidationResult` documentation now states that its invariants are enforced by the constructors only: the public `init` accessors on `IsValid` and `Failures` (shipped API) still allow `with` / initializer expressions to create states the constructors reject. (#715)
- XML docs now list the exceptions `ExtractAsync` / `LoadAsync` can throw, say that `InitialRecordIndex` counts lines (not records), that a dry run leaves `CurrentLineNumber` at 0, that the builders' `Encoding(...)` is the one setter without a matching property, and complete the progress, discriminator, column-map and checkpoint remarks. (#591)
- XML doc comments no longer claim that a parse failure always propagates (ErrorPolicy decides), that the builders' `Encoding(...)` sets the inert `Encoding` property, or point at the obsolete `SkipRecordCount` / `MaxRecordCount` aliases.

### Internal

- Update `Wolfgang.Etl.Abstractions`, `Wolfgang.Etl.TestKit` and `Wolfgang.Etl.TestKit.Xunit` to 0.27.0. No source or test changes were required. (#719)
- Update `Wolfgang.Etl.Abstractions`, `Wolfgang.Etl.TestKit` and `Wolfgang.Etl.TestKit.Xunit` to 0.28.0. No source or test changes were required. (#730)
- The library's own reflection path (the direct-init `CsvDiscriminator` maps, runtime-type writes, and the record map registration) is now annotated with `[RequiresUnreferencedCode]` / `[RequiresDynamicCode]` or covered at its seam, so a Native AOT publish reports no trim/AOT warnings from Wolfgang.Etl.Csv itself; the remaining warnings come from CsvHelper.
- The trim, AOT and single-file analyzers now run on the net8.0+ builds (`IsAotCompatible` / `IsTrimmable`), so the existing `[RequiresUnreferencedCode]` annotations are checked for completeness. The library is still not trim-safe: CsvHelper reflects over the record type.
- `PackageValidationBaselineVersion` advances to 0.10.0 now that the package is on the NuGet CDN, so the next release validates its API surface against what actually shipped.
- `Microsoft.Bcl.AsyncInterfaces` and `Microsoft.Extensions.Logging.Abstractions` move to 11.0.0. (#515)
- Formatting-only cleanup (blank-line spacing, Allman layout, a mis-placed backing field, redundant nested pragmas); no behaviour change.
- Project-file hygiene: the package metadata now takes `Authors` / `Copyright` / `RepositoryType` from the shared build props (the copyright year is derived), and the class library no longer sets an `ApplicationIcon`. (#482)
- `CsvSchemaBuilder<T>.Column` now resolves its property selector with the shared `PropertySelector.Resolve` from Wolfgang.Etl.Abstractions 0.27 instead of a private copy. Accepted and rejected selectors are unchanged. (#720)

## [0.10.0] - 2026-09-22

### Added

- Built against `Wolfgang.Etl.Abstractions` 0.26.0 (the API arrived in 0.25.0; TestKit / TestKit.Xunit likewise): the base-stage `ReportingInterval` / `MaximumItemCount` / `SkipItemCount` setters are deprecated fleet-wide in favour of the options record, and `IncrementCurrentItemCount(int)` / `IncrementCurrentSkippedItemCount(int)` are available to derived stages. No change to this package's own API.

### Fixed

- Packages ship one `THIRD-PARTY-NOTICES.md` - the per-package file generated from each project's own NuGet closure - instead of failing to pack (`NU5118`) because the repository-wide file was still added alongside it.

### Documentation

- `THIRD-PARTY-NOTICES.md` is packed unconditionally: a missing file now fails `dotnet pack` instead of silently shipping a package without its licence notices. (#268)

### Internal

- Built against Wolfgang.Etl.Abstractions / ErrorPolicies / TestKit / TestKit.Xunit 0.26.0 (trim- and native-AOT-compatible on net8.0+; no API change from 0.25.0), so the package now requires Abstractions 0.26.0 or later.
- CheckNamespace: the six `Mapping/*` types carry a documented `ReSharper disable once` — the public surface is one flat `Wolfgang.Etl.Csv` namespace and the folder is organisational.
- `CsvExtractor` / `CsvLoader` constructor chains: the `(ILogger?)` casts are gone (the named `options:` argument already disambiguates) the `(reader/writer, logger = null)` overloads keep their default for now — dropping it (S3427; the single-argument constructor already wins `new X(reader)`) changes the recorded public signature and is scheduled for the 2026-12-15 wave (#379).
- Test added: `CsvLoaderOptions<T>.InvalidRecordHandler` configured through the record (the loader-side twin of the extractor's record test).
- S1133 ("remove this deprecated code someday") is excluded per file for `CsvLoader.cs`, `CsvExtractorOptions.cs` and `CsvLoaderOptions.cs` (joining `CsvExtractor.cs`) in the nested `src/.editorconfig`: their `[Obsolete]` setters and record aliases are the deliberate markers for the 2026-12-15 removal wave (#283).
- `AssemblyVersion` is now derived from `<Version>` as `0.{Minor}.0.0` instead of hand-pinned, so it can no longer fall behind on a minor bump.
- The options constructor assigns the stage's backing fields directly instead of going through the deprecated setters, so the `CS0618` suppressions that covered those writes are gone. The `InitialRecordIndex` guard (must be 1 or greater) now also runs on `CsvExtractorOptions<TRecord>.InitialRecordIndex`'s init accessor, with a test. (#339)
- The `(reader|writer, logger = null)` constructor defaults on `CsvExtractor` / `CsvLoader` stay as shipped in 0.9; their removal (S3427) is scheduled for the 2026-12-15 wave (#379), with the rule silenced for those two files until then, so this release carries no public-signature change.
- Record the compiler-synthesized `<Clone>$` members of the shipped records in per-TFM `PublicAPI` files (covariant on net5.0+); they were public all along, no surface change.

## [0.9.0] - 2026-09-16

### Added

- `CsvExtractorOptions<TRecord>` now inherits `ExtractorOptions` and `CsvLoaderOptions<TRecord>` inherits `LoaderOptions`
  (Wolfgang.Etl.Abstractions 0.24.0, ADR-0009): `ReportingInterval`, `ErrorPolicy`, `SkipItemCount` and `MaximumItemCount` are
  configured through the same record as every CSV setting and applied by the base constructor, so one object configures the
  whole stage. `ReportingInterval` and `ErrorPolicy` were previously reachable only through the stage's properties.
- `CsvLoaderOptions<TRecord>.IsDryRun` (`{ get; init; }`) — dry run is now configured through the options
  record like every other loader setting, per ADR-0009 (Chris-Wolfgang/ETL-Abstractions#455).
- `ICsvLoaderBuilder<T>.IsDryRun(bool)` — dry run through the fluent builder, which previously had no way
  to set it (the private mutation hook reserved for it was never wired up and is gone).

### Changed

- **New target frameworks `net5.0`, `net6.0` and `net7.0`.** `Wolfgang.Etl.Abstractions` ships per-runtime assemblies, and an
  `init`-only setter's `IsExternalInit` modreq has a different identity in its `netstandard2.0` and `net5.0+` builds. Now that the
  options records inherit `ExtractorOptions` / `LoaderOptions`, a `netstandard`-compiled Wolfgang.Etl.Csv running on .NET 5–7
  threw `MissingMethodException` from `SkipRecordCount` / `MaxRecordCount` (record aliases and builder methods) when it set the
  inherited property. The new assemblies are compiled against the matching Abstractions assembly, so the signatures agree.

- `Wolfgang.Etl.Abstractions` 0.23.4 → 0.24.0 (and `Wolfgang.Etl.TestKit` / `.TestKit.Xunit` for the test project).
- **Binary-only break on `net462`, `netstandard2.0` and `netstandard2.1`:** because the options records now have a base
  record, the compiler-synthesized `<Clone>$` method (what a `with` expression calls) returns the base record type on
  targets without covariant returns. Source compiles unchanged; an assembly compiled against 0.8.0 on one of those
  targets that uses `with` on an options record must be rebuilt (`CompatibilitySuppressions.xml`, CP0002 ×6).
- The single-argument constructors `CsvExtractor<TRecord>(StreamReader)` and `CsvLoader<TRecord>(StreamWriter)` are
  hidden from IntelliSense (`[EditorBrowsable(Never)]`) and retained permanently for binary compatibility, the same
  rule ETL-Abstractions applies to its hidden base constructors (Chris-Wolfgang/ETL-Abstractions#461). Not `[Obsolete]`:
  `new CsvExtractor<T>(reader)` binds to this overload by exact match, so a warning could only be silenced by writing
  `logger: null`, which the optional-logger overload makes redundant. Nothing changes for callers; the planned removal
  (#250) is withdrawn.
- `ICsvLoaderBuilder<T>` gained a member (`IsDryRun`). Anyone implementing the interface themselves must add
  it; the builder returned by `EtlPipeline.CsvLoader(...)` is the only implementation in the family.

### Deprecated

- `SkipRecordCount` and `MaxRecordCount` on both options records — they duplicate the inherited `SkipItemCount` and
  `MaximumItemCount` under a second name. They now forward to the inherited members (reads and `init` writes), so the two
  can never disagree, and will be removed with the other deprecated members (#283).
- `CsvLoader<TRecord>.IsDryRun`'s setter, the last live setter on the loader — configure it through
  `CsvLoaderOptions<TRecord>` instead. Marked on the accessor like the other 37; reads stay warning-free.

### Removed

- `CsvLoader<TRecord>` no longer implements `ISupportDryRun`. ETL-Abstractions removes the interface in its
  next release (Chris-Wolfgang/ETL-Abstractions#457); no consumer in the family used it. `IsDryRun` itself
  is unchanged for readers.

## [0.8.0] - 2026-08-29

### Added

- **Configuration via options records (#258).** `CsvExtractor<T>` and `CsvLoader<T>` gained
  constructors taking `CsvExtractorOptions<TRecord>` / `CsvLoaderOptions<TRecord>`, so configuration
  travels through the constructor instead of post-construction property assignment. Defaults live on
  the records' property initializers, so no constructor can diverge from them.

  Purely additive — every existing constructor and property still works exactly as before.

  Five members are deliberately **absent** from the records. `Encoding` is inert: it never controlled
  how bytes are decoded or encoded (the `StreamReader`/`StreamWriter` you supply is authoritative),
  so there is nothing to migrate to. `BadDataFound` and `ReadingExceptionOccurred` were already
  obsolete, superseded by the unified error policy. `IsDryRun` implements
  `ISupportDryRun.IsDryRun`, which declares a `set` accessor and so cannot become `init`-only while
  that interface stands; set it on the loader after construction as before.

- **Third-party notices and a license-audit gate (#253).** `THIRD-PARTY-NOTICES.md` records every
  shipped runtime dependency with its version and license, and is packed into the NuGet output
  alongside `README.md`. A new `license-audit.yaml` workflow runs `dotnet-project-licenses` against
  the `src/` dependency graph on every PR touching a `.csproj`, plus weekly, gating against
  `licenses/allowed-licenses.json`.

  The allowlist carries the literal SPDX expression `MS-PL OR Apache-2.0` alongside the individual
  identifiers. CsvHelper is dual-licensed and declares that compound expression, which
  `dotnet-project-licenses` compares as text — an allowlist holding only `Apache-2.0` would fail the
  audit on it despite one of its alternatives being allowed. This package consumes CsvHelper under
  Apache-2.0.

  Analyzer packages are out of scope: they are `PrivateAssets=all` and never distributed.

### Changed

- **`Wolfgang.Etl.Abstractions`, `Wolfgang.Etl.TestKit` and `Wolfgang.Etl.TestKit.Xunit` moved to
  0.23.4.** No runtime API change on their side — 0.23.4 is CI, test-coverage and packaging work —
  and the shipped dependency floors are unchanged from 0.23.3
  (`Microsoft.Bcl.AsyncInterfaces` 10.0.11, `System.ComponentModel.Annotations` 5.0.0), so this
  introduces no transitive movement for consumers.

- **`logger` is now an optional trailing constructor parameter on `CsvExtractor<T>` and
  `CsvLoader<T>`.** `ILogger<T> logger` became `ILogger<T>? logger = null`, and passing `null` (or
  omitting it) now resolves to `NullLogger.Instance` instead of throwing `ArgumentNullException`.
  This aligns both types with the fleet-wide constructor convention — logger always last, always
  optional — already followed by `Etl-DbClient`.

  Not a breaking change: the parameter list is unchanged, so the emitted signature is identical and
  PackageValidation against the published baseline passes. Only the nullability annotation and the
  default were added. Existing calls that pass a logger continue to bind exactly as before.

  The single-argument `CsvExtractor(StreamReader)` / `CsvLoader(StreamWriter)` constructors are now
  redundant but are **deliberately retained** — deleting them would be a binary breaking change for
  already-compiled consumers, because optional-argument defaults are baked in at the caller's
  compile time. They are scheduled for `[Obsolete]` in the next minor and removal in the one after.

- **`CsvExtractor<T>` and `CsvLoader<T>` now have a single initialization path.** All three
  constructors previously assigned `_reader`/`_writer` and `_logger` independently — three copies of
  the same setup, each free to drift from the others. They now chain into one private constructor
  that assigns the shared fields in exactly one place.

  No API or behavior change: the signatures, the `ArgumentNullException` for a null reader/writer,
  and the order in which arguments are validated are all unchanged.

  This is a defect-prevention change. The identical triplicated-assignment shape produced two
  shipped bugs elsewhere in the fleet — a `LeaveOpen` flag one ETL-Xml constructor set and another
  didn't, and an ETL-FixedWidth internal constructor that hard-coded UTF-8 while its public
  counterpart honored the caller's encoding. In both cases the constructor that was easiest to
  overlook was the one that got it wrong.

### Deprecated

- **The mutable configuration setters on `CsvExtractor<T>` and `CsvLoader<T>` (#259).** 34 property
  setters are now `[Obsolete]`, pointing at the options records above. Configure through the
  constructor instead.

  Only the **setter accessor** is marked, not the whole property — reading these properties stays
  warning-free, and object-initializer syntax now warns because it calls the same setter.

  `Encoding` carries a different message from the rest: rather than pointing at an options record it
  states that the property is inert and directs you to the `StreamReader`/`StreamWriter`, since the
  records deliberately omit it.

  Nothing is removed in this release. Under `TreatWarningsAsErrors` these warnings become build
  errors, so migrate configuration to the options records at your convenience before the removal
  release; the setters continue to work until then.

### Fixed

- **`netcoreapp3.1` and `net5.0` were running zero tests.** Both slots reported
  *"No test is available"* and contributed nothing, while `dotnet test` exited non-zero with **no
  reported failures** — so a green-looking local run said nothing about those two frameworks.

  `xunit.runner.visualstudio` **2.8.2 ships `build`/`lib` assets for `net462` and `net6.0` only**, so
  neither slot resolved a test adapter. The runner is now pinned per slot: **2.4.5** (the newest 2.x
  that still ships a `netcoreapp3.1` asset, which `net5.0` also consumes) for those two frameworks,
  2.8.2 everywhere else, both capped below `3.0.0` since runner 3.x drops these frameworks outright.

  Restores **313** tests on `netcoreapp3.1` and **315** on `net5.0`. Test-infrastructure only — no
  product code, no API change.

### Internal

- **The internal test-injection constructors now take the logger last (#251).** `CsvExtractor<T>`
  and `CsvLoader<T>` previously accepted `(reader, logger, timer)`; they now accept
  `(reader, timer, logger)` with the logger optional, matching the fleet convention that the logger
  is always the trailing parameter. These constructors are `internal` and visible only to
  `Wolfgang.Etl.Csv.Tests.Unit`, so there is no consumer-visible change and no binary-compatibility
  consequence.

- **122 public API symbols were recorded that the analyzer had never reported (#261).** `RS0016`
  defaults below warning on PublicApiAnalyzers 5.x and was not raised for `src/`, so public surface
  could go unrecorded through a fully green build. 30 record-synthesized members that shipped in
  0.7.1 were added to `PublicAPI.Shipped.txt`, and 82 entries for the new options records and their
  constructors to `PublicAPI.Unshipped.txt`. No API changed — this only records what already exists.

## [0.7.1] - 2026-08-23

Analyzer-noise cleanup release. Zero consumer-visible API or behavior changes —
drop-in replacement for 0.7.0.

### Changed

- `CsvClassMapFactory` internal per-column configuration guards rewritten from
  `!string.IsNullOrEmpty(x) + x!` to `x is not null && x.Length > 0`, eliminating
  the null-forgiving operators without any suppression. Same semantic; behavior
  unchanged. Retires 4 SonarAnalyzer S8969 findings at the source. (#241)
- `CsvValidationResult` legacy `[Obsolete]` positional constructor now validates
  its inputs inline (the `ValidateFailures` helper was the only call site and was
  inlined). Same throw behavior; no consumer-visible change. (#240)
- Six record-synthesized members already present on the shipped assembly are now
  declared in `PublicAPI.Shipped.txt` — `operator ==` for `CsvBadDataInfo`,
  `CsvColumnMap`, `CsvReadingExceptionInfo`, `CsvShouldQuoteContext`; and
  `PrintMembers(StringBuilder)` for `CsvExtractorProgress`, `CsvLoaderProgress`.
  Documentation catch-up only — these members were callable in 0.7.0. (#239)

### Internal

- `.zizmor.yml` moved to `.github/zizmor.yml` (zizmor 1.5.2 auto-discovers only
  the `.github/` location) and rewritten to the schema version 1.5.2 requires.
  The existing `dangerous-triggers: ignore: [pr.yaml]` documented-suppression
  rule now actually takes effect. Retires 1 zizmor alert. (#242)
- `.github/workflows/scorecard.yaml` SARIF filter step extended to strip 9
  additional accepted-as-intentional Scorecard findings: `PinnedDependenciesID`
  for `dotnet`/`pip` invocations (no first-class hash-pin verify for either),
  and the four solo-maintainer structural rules `BranchProtectionID`,
  `CIIBestPracticesID`, `CodeReviewID`, `FuzzingID`. Full rationale documented
  inline. Existing `DangerousWorkflowID` filter for pr.yaml unchanged. (#243)
- `Validation/.editorconfig` gains three narrow file-scoped suppressions on
  `CsvValidationResult.cs` — S1133 on the `[Obsolete]` ctor and
  ParameterHidesMember on the explicit `Deconstruct(out bool IsValid, ...)` out
  params — both required to preserve the shipped API surface. Rationale
  documented alongside each entry. (#240)

Part of umbrella #201.

## [0.7.0] - 2026-08-22

### Added

- **`CsvValidationResult` two-constructor API**: two new explicit constructors
  that make illegal states (successful-with-failures, failed-without-failures,
  null failures) unrepresentable at the call site:
  - `new CsvValidationResult()` — successful result, no failures
  - `new CsvValidationResult(IReadOnlyList<string> failures)` — failed result;
    throws `ArgumentNullException` on null or `ArgumentException` on empty

  Recommended over the legacy positional constructor. `Pass` and `Fail(params)`
  are unchanged and still the shortest paths.

### Deprecated

- **`CsvValidationResult.CsvValidationResult(bool IsValid, IReadOnlyList<string> Failures)`**
  (the record's positional primary constructor) is marked `[Obsolete]`. It
  still works — and now validates its inputs, throwing on inconsistent state
  (previously any combination was silently accepted, including the `null!`
  bypass) — but the two named constructors above are the recommended path.
  Will be removed in a future major version. `Deconstruct` is not obsoleted;
  it's the standard record-synthesized shape and stays available.

  **Migration**:
  - `new CsvValidationResult(true, someList)` → `CsvValidationResult.Pass` or `new CsvValidationResult()`
  - `new CsvValidationResult(false, failuresList)` → `new CsvValidationResult(failuresList)`
  - `var (isValid, failures) = result` → `result.IsValid` and `result.Failures`
  - `CsvValidationResult.Fail("reason")` — unchanged

  No public API is removed in this release — consumers of the record's
  value-equality surface (`Equals`, `==`, `GetHashCode`, `IEquatable<T>`,
  `ToString`), `with` expressions, `Deconstruct`, and the legacy positional
  constructor all continue to work; the two deprecations only surface
  compile-time warnings pointing at the new constructors.

### Changed

- Retired the remaining ~26 Code Scanning alerts left after the 0.6.1 `#201`
  sweep. Two alerts became real code fixes (deleted dead `count` in
  `MemoryDeltaBenchmarks.cs`; moved internal `CsvClassMapFactory.cs` to root
  so folder matches the flat `Wolfgang.Etl.Csv` namespace). Remaining
  suppressions on the `Properties/*.cs` polyfills are now per-line
  `// ReSharper disable` comments at each site with rationale, replacing the
  earlier folder-scoped `.editorconfig`. Nothing hidden in an `.editorconfig`
  block.
- `CsvExtractor.TryValidate` drops the defensive `if (result.Failures is not null)`
  wrapper — the ctor guards make the check unreachable. This retires the last
  `ConditionIsAlwaysTrueOrFalseAccordingToNullableAPIContract` suppression from
  Group A.

## [0.6.1] - 2026-08-19

### Security

- Adopted `Wolfgang.Etl.Abstractions` / `Wolfgang.Etl.TestKit` / `Wolfgang.Etl.TestKit.Xunit`
  **0.23.2**, which carries the ETL-Abstractions fleet security fixes from ETL-Abstractions#361.
  No behavioural or API change in ETL-Csv itself.
- Retired ~700 Code Scanning alerts across `InspectCode` / `zizmor` / `Scorecard` via the
  `#201` umbrella:
  - `PublicApiAnalyzer` is now gated on `Exists('PublicAPI.*.txt')` at `Directory.Build.props`
    so `RS0016 / RS0017 / RS0037` no longer flood `tests/` / `benchmarks/` / `examples/`.
  - Every GitHub Actions `uses:` is SHA-pinned with a `# vMAJOR.MINOR.PATCH` note (retires
    all `unpinned-uses` / `PinnedDependenciesID` findings).
  - `codeql.yaml` reads step outputs from an `env:` block instead of interpolating into the
    shell body (retires the `template-injection` findings).
  - `semgrep.yaml` / `pr-benchmarks.yaml` / `scorecard.yaml` narrow `security-events: write`,
    `pull-requests: write`, and `read-all` from workflow-level to job-level scope.
  - Repo-root `.zizmor.yml` documents the one accepted `pull_request_target` finding on
    `pr.yaml` with rationale.
- **New**: pin `<AssemblyVersion>` to `0.6.0.0` for the whole 0.6.x line and derive
  `<FileVersion>` from `<Version>` — so .NET Framework consumers no longer need a binding
  redirect between PATCH bumps. Before this change, `AssemblyVersion` was SDK-derived from
  `<Version>` and shifted on every release. Consumers who added a binding redirect after
  upgrading from earlier 0.x versions can leave it in place; new consumers on 0.6.1+ will
  not need one.

### Changed

- Adopted `Microsoft.Bcl.AsyncInterfaces` / `Microsoft.Extensions.Logging.Abstractions` 10.0.11.
- Bumped test-side deps: `Microsoft.NET.Test.Sdk` 18.9.0 (modern-TFM branch), `Microsoft.CodeAnalysis.CSharp` 5.9.0, `CsCheck` 4.8.0, `Roslynator.Analyzers` 4.16.1, `Meziantou.Analyzer` 3.0.163, `SonarAnalyzer.CSharp` 10.32.0.713, `Microsoft.SourceLink.GitHub` 10.0.400.

## [0.6.0] - 2026-08-13

### Changed

- Adopted **ETL core 0.22.0** — `Wolfgang.Etl.Abstractions` 0.21.0 -> 0.22.0, along with the
  test-only `Wolfgang.Etl.TestKit` / `Wolfgang.Etl.TestKit.Xunit` references. 0.22.0 is the release in
  which the TestKit packages were folded into the ETL-Abstractions repository and now build and ship
  from there. The public API of all four core packages is unchanged.
- Inherited from Abstractions 0.22.0: the `await foreach` sites in `ExtractorBase` and
  `TransformerBase` now use `ConfigureAwait(false)`, removing a sync-over-async deadlock risk for
  consumers on the `net462` and `netstandard2.0` targets that drive the pipeline from a
  synchronization context. No behavioural change on the modern targets.

## [0.5.0] - 2026-08-11

### Added

- Polymorphic extraction — a `CsvExtractor<TRecord>` can now bind each row to a different concrete
  type chosen by a discriminator column, so a single file can mix record shapes (#12). Set
  `Discriminator` to a `CsvDiscriminator<TBase>` built with `CsvDiscriminatorBuilder<TBase>` — a
  fluent, trim/AOT-safe builder that names each concrete type generically and optionally applies
  per-type `CsvColumnMap`s. The discriminator is read by column index or header name; an unmapped
  value is handled per `CsvDiscriminatorAction` (`Throw`, `Skip`, or `YieldAsBase`). While a
  discriminator is set, missing trailing fields are tolerated so narrower row shapes bind cleanly.
- Polymorphic loading — `CsvLoader<TRecord>` now accepts the same `Discriminator` and writes each
  record using the per-type mapping chosen by its runtime type, so a mixed file round-trips through
  the extractor (#13). No header row is written while a discriminator is set (the shapes share no
  common header); a record whose runtime type is unmapped is handled per `CsvDiscriminatorAction`.
- Streaming per-record validation for `CsvExtractor<TRecord>` (#8). Set `Validators` to a list of
  `CsvValidator<TRecord>` rules run after each row binds; a failing record is counted
  (`CsvExtractorProgress.CurrentInvalidItemCount`), passed to `InvalidRecordHandler`, then handled per
  `OnValidationFailure` — `Continue` (yield anyway), `Skip` (drop it), or `Stop` (raise
  `CsvValidationException`, the default). Built-in validators via the `CsvValidator` factory:
  `NotNullOrEmpty`, `GreaterThan`, `InRange`, `MaxLength`, `Matches`, and `Custom`; multiple rules'
  failures aggregate into a single `CsvInvalidRecord<TRecord>`. Async validators and unifying
  type-conversion errors into the same stream are tracked as follow-ups.
- The same validation trio (`Validators`, `OnValidationFailure`, `InvalidRecordHandler`) and
  `CsvLoaderProgress.CurrentInvalidItemCount` on `CsvLoader<TRecord>`, validating each record before
  it is written (#8).
- Runnable examples and cookbook docs for the new features: `examples/…PolymorphicRows` and
  `…RecordValidation`, with matching guides under `docs/cookbook/` (`polymorphic-rows.md`,
  `record-validation.md`) linked from the README.

## [0.4.0] - 2026-08-09

### Added

- `CsvLoader<TRecord>` now implements `ISupportDryRun` (#127). Set `IsDryRun = true` to run the
  full load pipeline against real data — enumerate the source, honor `SkipRecordCount` /
  `MaxRecordCount`, increment progress counters, fire progress reports, and log — but write
  **nothing** to the output (neither the header nor any records). Use it to validate a pipeline
  without producing output. Defaults to `false`.
- `CsvCheckpointExtensions` — atomic-write sugar for the resumable-extraction pattern (#11):
  `ReadCheckpointAsync` (returns `0` for a missing file; throws `FormatException` on non-integer
  content — corruption is loud), `WriteCheckpointAsync` (atomic: writes `path + ".tmp"` then
  renames over the target), and `extractor.ResumeFromCheckpointAsync(path)` (sets
  `SkipRecordCount` from the checkpoint and returns the count). Thin sugar over `SkipRecordCount`
  — checkpoint policy (when/where to acknowledge) stays the caller's. Runnable example under
  `examples/Wolfgang.Etl.Csv.Examples.ResumableExtraction/`.

## [0.3.0] - 2026-08-07

### Added

- CSV pipeline extensions for the generic `EtlPipeline` chain (#14):
  - `EtlPipeline.Create().CsvExtractor<T>(...)` source factories over a file path, a
    caller-supplied `StreamReader`, or a pre-built `CsvExtractor<T>`, returning
    `ICsvExtractorBuilder<T>` for inline fluent configuration.
  - `pipeline.CsvLoader<T>(...)` sink terminators over a file path, a caller-supplied
    `StreamWriter`, or a pre-built `CsvLoader<T>`, returning `ICsvLoaderBuilder<T>`.
  - Fluent setters on both builders map 1:1 to the underlying `CsvExtractor<T>` /
    `CsvLoader<T>` properties (delimiter, quote, escape, encoding, header handling,
    record windowing, trim options, column maps, bad-data / reading-exception callbacks,
    `ShouldQuote`, `NewLine`). The first pipeline operator narrows the builder to
    `IEtlPipeline<T>`, dropping the configuration surface — no explicit `Build()` step.
  - Path-based factories own the file stream they open and dispose it after the run
    (success and failure); caller-supplied streams and pre-built extractors/loaders are
    left to the caller. `.Encoding(...)` binds the actual stream encoding.

### Changed

- Bumped the `Wolfgang.Etl.Abstractions` dependency to **0.21.0** and the test-only
  `Wolfgang.Etl.TestKit` / `Wolfgang.Etl.TestKit.Xunit` packages to **0.14.0**. Adopts
  the expanded `LoaderBase` / `ExtractorBase` contract-test suites (cancellation,
  disposal, error-handling, allocation-budget) — removed the now-redundant hand-written
  `CsvLoader` null-`items` guard test that the contract base now covers.
- `CsvExtractor` row-level failures (parse and type-conversion) now route through the unified
  `ErrorPolicy` (Abstractions 0.21). Assign an `ErrorPolicy` that returns `ItemErrorAction.Skip`
  (e.g. `ErrorPolicy = _ => ItemErrorAction.Skip`) to skip a failed row and continue
  (`CurrentErrorItemCount` / `CsvExtractorProgress.CurrentErrorItemCount` track skipped failures);
  the default is fail-fast (the first failure aborts the run, as before).

### Deprecated

- `CsvExtractor.ReadingExceptionOccurred` and `CsvExtractor.BadDataFound` — use `ErrorPolicy`
  for the skip-vs-abort decision. Both callbacks still fire for observation; parse/type
  failures are now governed by `ErrorPolicy` and bad data remains tolerated
  (`CurrentBadDataCount`).

### Fixed

- `CsvLoader.LoadAsync` now honors a token that is **already cancelled before the first
  record is read** — it reads nothing and throws `OperationCanceledException` immediately,
  matching `CsvExtractor` and the `LoaderBase` cancellation contract (TestKit 0.14).
  Previously it read (and wrote) one record before observing cancellation.


## [0.2.0] - 2026-06-27

Post-0.1.0 polish: governance docs, security infrastructure, real `net462`/`netstandard` deadlock fix in `CsvLoader`, ABI / allocation tracking activated. No public API additions or removals.

### Added

- `docs/adr/` — Architecture Decision Records (with template and `0001-csvhelper-as-internal-parser.md`).
- `docs/migration/` — placeholder for per-major-version migration guides.
- `docs/disaster-recovery.md` — runbook for NuGet / GitHub account / repo compromise scenarios.
- `docs/abi-stability.md` + `scripts/check-api-compat.ps1` — SemVer policy + one-shot ApiCompat diff against the latest published NuGet.
- `docs/license-audit.md` — 2026-06-20 snapshot of transitive dependency licenses (all MIT-compatible).
- `docs/reproducible-build-verification.md` — manual recipe to verify a tagged build reproduces byte-for-byte against the published `.nupkg`.
- `.github/workflows/scorecard.yaml` — OSSF Scorecard automated security-posture analysis.
- `.github/workflows/workflow-security.yaml` — actionlint + zizmor lint of every workflow YAML.
- `.github/workflows/benchmarks.yaml` — already-shipping BDN → `dev/bench/` chart workflow now in main release line.
- `src/Wolfgang.Etl.Csv/PublicAPI.Shipped.txt` populated with the 0.1.0 baseline. `Microsoft.CodeAnalysis.PublicApiAnalyzers` now enforces `RS0016`/`RS0017` against accidental API additions/removals.
- `tests/Wolfgang.Etl.Csv.Tests.Unit/CsvAllocationProfileTests.cs` — `GC.GetAllocatedBytesForCurrentThread` regression guards for the extract / load hot paths.
- `tests/Wolfgang.Etl.Csv.Tests.Unit/CsvCultureInvarianceTests.cs` — `tr-TR` / `de-DE` / `ja-JP` culture matrix.
- `tests/Wolfgang.Etl.Csv.Tests.Unit/CsvXmlDocExampleRotTests.cs` — Roslyn-parses every `<example><code>` block in the generated XML doc, fails on rot.

### Changed

- `CsvLoader.cs` `await using var csvWriter = new CsvWriter(...)` split into construction + explicit `ConfiguredAsyncDisposable`. **Closes a real `SynchronizationContext`-capture deadlock surface on `net462` / `netstandard2.0` consumers using sync-over-async** — the previous `#pragma warning disable CA2007, MA0004` silenced the analyzer but did not eliminate the underlying risk.
- `CsvLogMessages.cs` annotated with the per-category `EventId` numbering scheme and the never-reuse-retired-IDs policy.
- `Wolfgang.Etl.Csv.csproj` — `<AssemblyVersion>` / `<FileVersion>` removed; SDK derives both from `<Version>` so they cannot drift.
- README target frameworks table replaced with the literal 5 TFMs the `.nupkg` ships; prerequisite corrected to `.NET 10.0 SDK`.
- `ETL-Csv.slnx` fully re-synchronized with the working tree (5 stale references removed, 17 missing files added).
- `actions/checkout@v6` → `@v7` standardized across all workflows.

### Removed

- `docs/SECURITY.md` (duplicate of root `SECURITY.md`).



## [0.1.0] - 2026-06-20

Initial release.

### Added

- `CsvExtractor<TRecord>` — async streaming CSV reader implementing `Wolfgang.Etl.Abstractions.ExtractorBase<TRecord, CsvExtractorProgress>`. Yields strongly-typed records over `IAsyncEnumerable<TRecord>` with cancellation, progress reporting (`CurrentItemCount`, `CurrentSkippedItemCount`, `CurrentLineNumber`, `CurrentBadDataCount`), `InitialRecordIndex` / `SkipRecordCount` / `MaxRecordCount` controls, opt-in `BadDataFound` / `ReadingExceptionOccurred` callbacks (library logs nothing by default — PII privacy).
- `CsvLoader<TRecord>` — async streaming CSV writer implementing `LoaderBase<TRecord, CsvLoaderProgress>`. Accepts `IAsyncEnumerable<TRecord>` with cancellation, progress reporting, `SkipRecordCount` / `MaxRecordCount` controls, opt-in `ShouldQuote` callback.
- Parser-agnostic public surface: `CsvTrimOptions`, `CsvBadDataInfo`, `CsvShouldQuoteContext`, `CsvReadingExceptionInfo`, `CsvColumnAttribute`, `CsvIgnoreAttribute`, `CsvColumnMap`, `CsvExtractorProgress`, `CsvLoaderProgress`. No CsvHelper types leak through the public API.
- Compile-time column mapping via `[CsvColumn]` / `[CsvIgnore]` attributes; runtime column mapping via `CsvColumnMap` / `ColumnMaps` property; both cached for repeated use.
- Customizable delimiter, quote, escape, comment, header presence, trim options, encoding (informational — `StreamReader.CurrentEncoding` is authoritative).
- Multi-targets `net462; netstandard2.0; netstandard2.1; net8.0; net10.0`.

### Notes

- `CsvExtractor<T>` and `CsvLoader<T>` are annotated `[RequiresUnreferencedCode]` — the library is not trim/NativeAOT safe.
- See [`docs/abi-stability.md`](docs/abi-stability.md) for the SemVer commitment, [`docs/license-audit.md`](docs/license-audit.md) for the 0.1.0 dependency snapshot, [`docs/reproducible-build-verification.md`](docs/reproducible-build-verification.md) for the build-repro recipe.

[Unreleased]: https://github.com/Chris-Wolfgang/ETL-Csv/compare/v0.13.0...HEAD
[0.13.0]: https://github.com/Chris-Wolfgang/ETL-Csv/compare/v0.12.0...v0.13.0
[0.12.0]: https://github.com/Chris-Wolfgang/ETL-Csv/compare/v0.11.0...v0.12.0
[0.11.0]: https://github.com/Chris-Wolfgang/ETL-Csv/compare/v0.10.0...v0.11.0
[0.10.0]: https://github.com/Chris-Wolfgang/ETL-Csv/compare/v0.9.0...v0.10.0
[0.9.0]: https://github.com/Chris-Wolfgang/ETL-Csv/compare/v0.8.0...v0.9.0
[0.8.0]: https://github.com/Chris-Wolfgang/ETL-Csv/compare/v0.7.1...v0.8.0
[0.7.1]: https://github.com/Chris-Wolfgang/ETL-Csv/compare/v0.7.0...v0.7.1
[0.7.0]: https://github.com/Chris-Wolfgang/ETL-Csv/compare/v0.6.1...v0.7.0
[0.6.1]: https://github.com/Chris-Wolfgang/ETL-Csv/compare/v0.6.0...v0.6.1
[0.6.0]: https://github.com/Chris-Wolfgang/ETL-Csv/compare/v0.5.0...v0.6.0
[0.5.0]: https://github.com/Chris-Wolfgang/ETL-Csv/compare/v0.4.0...v0.5.0
[0.4.0]: https://github.com/Chris-Wolfgang/ETL-Csv/compare/v0.3.0...v0.4.0
[0.3.0]: https://github.com/Chris-Wolfgang/ETL-Csv/compare/v0.2.0...v0.3.0
[0.2.0]: https://github.com/Chris-Wolfgang/ETL-Csv/compare/v0.1.0...v0.2.0
[0.1.0]: https://github.com/Chris-Wolfgang/ETL-Csv/releases/tag/v0.1.0
