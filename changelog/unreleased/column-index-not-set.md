type: breaking

Add `CsvColumnMap.IndexNotSet` (`-1`), the index that means "bind by name". `CsvColumnMap.Index` now throws `ArgumentOutOfRangeException` for values below it. `CsvColumnAttribute.Index` does the same; when the attribute is declared on a property, reading the record type's layout (or `CsvSchema.For<T>()`) fails with `InvalidOperationException` naming the property and type. Before this change, such values were quietly treated as "bind by name".
