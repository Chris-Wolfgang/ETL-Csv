type: breaking

`ICsvExtractorBuilder<T>` and `ICsvLoaderBuilder<T>` gain `SkipItemCount(int)` and `MaximumItemCount(int)`, so the loader builder can now set both. On the extractor builder, `SkipRecordCount(int)` and `MaxRecordCount(int)` are deprecated aliases of the new members. Adding members to the two interfaces breaks any type outside this library that implements them.

Deprecated, because each one configures an already-constructed stage through its deprecated setters: the `CsvExtractor(pipeline, extractor)` and `CsvLoader(pipeline, loader)` builder overloads (configure the stage through its options constructor and use `From(extractor)` / `To(loader)`, or use a path or stream overload), the `BadDataFound` / `ReadingExceptionOccurred` builder members (use `ErrorPolicy`), and `ResumeFromCheckpointAsync` (read the count with `ReadCheckpointAsync` and pass it as `SkipItemCount` on `CsvExtractorOptions`).
