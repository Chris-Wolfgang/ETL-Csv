type: fix

A discriminator or dialect set through the deprecated `CsvExtractor` / `CsvLoader` setters no longer reaches the parser unchecked: a name-based `Discriminator` without `HasHeaderRecord`, or a negative `ColumnIndex`, now fails extraction with `InvalidOperationException` before anything is read, the loader's `Delimiter` and `NewLine` setters reject a null or empty value with `ArgumentException`, and a failed discriminator-column lookup raises `CsvDataException` instead of a CsvHelper exception.
