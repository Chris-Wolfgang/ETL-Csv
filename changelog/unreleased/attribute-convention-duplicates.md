type: breaking

A `[CsvColumn]` name that is another property's name (for example `[CsvColumn(Name = "B")] string A` next to a plain `string B`), or a `[CsvColumn]` index that is the position an unattributed property takes by convention, now throws `InvalidOperationException` when the extractor or loader sets up the record type, instead of writing a duplicate header and binding one column into two properties.
