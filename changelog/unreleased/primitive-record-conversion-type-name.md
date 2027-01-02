type: fix

A primitive record type (such as `CsvExtractor<int>`) whose field does not convert now names its own type in the `CsvDataException` message (`could not be converted to Int32`), not `String`.
