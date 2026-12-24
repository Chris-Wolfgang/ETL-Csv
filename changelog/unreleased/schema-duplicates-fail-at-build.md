type: fix

`CsvSchemaBuilder<T>.Build()` and `CsvSchema.For<T>()` now throw `InvalidOperationException` when a property is mapped twice or two columns bind the same index or name. Before, the schema was accepted and the extractor or loader that used it threw `ArgumentException` at its first record.
