type: internal

The library's binder no longer names the parser's exception types: the reader and writer now say which exceptions are their own, and an empty layout fails registration with an `InvalidOperationException` (no public path builds one). Every `CsvDataException` a caller sees is unchanged.
