type: breaking

Add `CsvColumnMap.IndexNotSet` (`-1`), the index that means "bind by name". `CsvColumnMap.Index` now throws `ArgumentOutOfRangeException` for values below it. A `[CsvColumn]` index below it now fails with `InvalidOperationException` when the record type's layout is built. Before this change, such values were quietly treated as "bind by name".
