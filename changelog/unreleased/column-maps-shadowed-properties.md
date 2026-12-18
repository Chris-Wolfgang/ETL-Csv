type: fix

`ColumnMaps` and `CsvSchema` now bind the most-derived declaration of a `new`-shadowed property and ignore indexers, instead of failing with a bare duplicate-key `ArgumentException`.
