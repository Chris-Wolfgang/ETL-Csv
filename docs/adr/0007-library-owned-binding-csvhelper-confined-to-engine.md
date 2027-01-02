# 0007 — Library-owned record binding and value conversion; CsvHelper confined to Engine/ as a runtime-only parser/writer

- **Status:** Accepted
- **Date:** 2027-01-01
- **Decision maker(s):** @Chris-Wolfgang

## Context

[ADR 0001](0001-csvhelper-as-internal-parser.md) chose CsvHelper as the internal parser and kept its types off the public surface. It also counted two things as benefits: CsvHelper's type converters, and its class maps (`ClassMap<T>`) reused inside an internal `CsvClassMapFactory`. [ADR 0003](0003-trim-and-native-aot-annotations.md) then placed the trim- and AOT-unsafe reflection in CsvHelper ("The reflection is real and it is in a dependency").

Keeping CsvHelper's types out of public signatures did not keep CsvHelper from reaching consumers. The audit in [#797](https://github.com/Chris-Wolfgang/ETL-Csv/issues/797) found these couplings:

- **Exceptions.** CsvHelper's exception types reached callers through `ErrorPolicy` and `CsvReadingExceptionInfo.Exception`. CsvHelper 34 removes several of them.
- **Trim annotations.** The `[DynamicallyAccessedMembers]` annotations on the record type followed CsvHelper's reflection needs. An earlier attempt to move to a new mapping engine (#763) needed them widened, which is a public change.
- **Behaviour.** Conversion rules, header matching, quoting and column order were CsvHelper 33's. The library did not specify them, so a parser upgrade could change them without notice.
- **Compile-time exposure.** CsvHelper was an ordinary package dependency, so consumers compiled against it. Under CsvHelper 34 the names `CsvColumnAttribute`, `CsvIgnoreAttribute` and `CsvValidationException` clash with this library's types.

CsvHelper 34 also drops dialects that this library supports and pins with tests: multi-character delimiters, a custom write `NewLine`, and backslash escape inside quoted fields (#514, #934). The library stays on CsvHelper 33 for now. A later swap, to CsvHelper 34 or to another parser, must not reach consumers.

## Decision

We will own record binding and value conversion in the library, and confine CsvHelper to `src/Wolfgang.Etl.Csv/Engine/` as a parser and writer that consumers get at run time only.

- **Binding and conversion are the library's.** `src/Wolfgang.Etl.Csv/Binding/` builds a `CsvRecordBinding` for each record type from attributes, `ColumnMaps`, schemas and a default convention (`CsvBindingBuilder`, `CsvBindingRegistry`). `CsvRecordBinder` reads records and `CsvRecordWriterBinder` writes them. `CsvValueConverter` and `CsvCollectionConverter` convert field values to and from text. These types reproduce CsvHelper 33's rules so that files read and write as before. The parity suites (#933) check this against CsvHelper, failures included. No `ClassMap`, `MemberMap`, CsvHelper type converter, `GetRecord` or `WriteRecord` is used any more, and `CsvClassMapFactory` is gone (#931, in nine slices; the dormant class-map path was removed in #966).
- **CsvHelper is behind an internal engine seam.** The extractor reads through `ICsvRecordReader` and the loader writes through `ICsvRecordWriter` (#930). `CsvHelperRecordReader` and `CsvHelperRecordWriter` are the only implementations. The engine raises the library's own `CsvDataException`, not CsvHelper's exceptions (#932, #943).
- **Only `Engine/` may reference CsvHelper.** `CsvHelperStaysInEngineTests` fails if any other source file names the `CsvHelper` namespace. `CsvHelperIsNotPublicTests` fails if any public or protected member takes, returns, inherits, implements or is annotated with a CsvHelper type.
- **CsvHelper is runtime-only for consumers.** The package reference carries `PrivateAssets="compile;contentfiles;analyzers;build"`. The package still depends on CsvHelper and ships it, but no CsvHelper type is visible to a consumer's compilation (#942). This was a breaking change for a project that used `CsvHelper.*` types only through this package.

The reasoning: with the seam and the binder in place, the parser is a component that reads and writes fields. Its behaviour, exceptions and reflection no longer decide the library's public contract. An upgrade or a replacement (#934) then changes only `Engine/`.

## Consequences

**Positive:**

- A parser swap or a CsvHelper major upgrade changes `Engine/` only. The parity suites show whether the behaviour stayed the same.
- Conversion, header matching and column order are now the library's own documented rules, not inherited from a dependency.
- Callers catch `CsvDataException` only. The exception types no longer depend on the parser.
- The trim and AOT annotations describe the library's own binder, so they do not move when the parser changes.

**Negative:**

- The library now maintains a binder and converters that CsvHelper used to provide. They reproduce CsvHelper 33's rules and its exception text word for word, and the code carries parity comments and suppressions to do so.
- The reflection that makes the library unsafe under trimming and Native AOT is now in this library's binder, not only in a dependency. The record type, discriminator-mapped types and runtime record types are reflected over. Collection types are created at run time (`[RequiresDynamicCode]` on `CsvCollectionConverter` and `CsvRecordBinder`). This corrects the placement in ADR 0003. ADR 0003's decision (annotate the entry points, do not claim trim safety) stands, and the `[RequiresUnreferencedCode]` messages on the entry points now describe the binder (#992).
- A project that used CsvHelper types only through this package needs its own `CsvHelper` package reference.

**Neutral:**

- CsvHelper 33 is still a run-time dependency. Replacing it, with an own parser/writer or another library behind the seam, is open as [#934](https://github.com/Chris-Wolfgang/ETL-Csv/issues/934).
- A compile-time binding (#5, source generator) would now replace the library's binder reflection, not a CsvHelper class map.

## Alternatives considered

- **Keep CsvHelper's class maps and type converters (ADR 0001 as written).** Rejected: the trim annotations, conversion rules and exception types stay tied to CsvHelper 33, and a CsvHelper 34 upgrade would reach consumers (#797).
- **Upgrade to CsvHelper 34 and keep binding through it.** Rejected: 34 drops multi-character delimiters, a custom write `NewLine` and backslash escape, which the library supports and tests (#514, #934). It also changes the exception types that callers caught.
- **Replace CsvHelper outright in one step.** Deferred: it is the last step of #797, open as #934, and was blocked until the seam (#930), the binder (#931), the library's own exceptions (#932) and the parity suite (#933) existed. Owning binding first means the replacement only has to parse and write fields.
- **Port the #763 binding layer unchanged.** Not taken as-is: #931 rebuilt the binding model, converters and binders in slices on top of the seam, each checked by the parity suite, and reused #763's shape where it fit.

## Related

- [ADR 0001](0001-csvhelper-as-internal-parser.md): partly superseded. CsvHelper is still the parser, but its class maps and type converters are no longer used.
- [ADR 0003](0003-trim-and-native-aot-annotations.md): partly superseded. The unsafe reflection is now in the library's binder; the annotation policy stands.
- [#797](https://github.com/Chris-Wolfgang/ETL-Csv/issues/797) (isolate CsvHelper), #930 (engine seam), [#931](https://github.com/Chris-Wolfgang/ETL-Csv/issues/931) (library-owned binding), [#932](https://github.com/Chris-Wolfgang/ETL-Csv/issues/932) (library-owned failures), #933 (parity suite), [#934](https://github.com/Chris-Wolfgang/ETL-Csv/issues/934) (replace CsvHelper, open).
- Recorded after the fact ([#997](https://github.com/Chris-Wolfgang/ETL-Csv/issues/997)): the binder, the seam, the confinement test and the runtime-only reference were already on `develop` when this ADR was written.
