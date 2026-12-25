type: fix

`CsvLoaderProgress.CurrentLineNumber` is now the physical line of the output file: a line break inside a quoted field (or a header name) moves it on, where it used to count rows. A loader validation failure (`CsvValidationException.LineNumber`, `CsvInvalidRecord.LineNumber`) now reports the output line the record would have started on - with a header, the first record is line 2 - instead of the record's position in the input. The record count stays `CurrentItemCount`.
