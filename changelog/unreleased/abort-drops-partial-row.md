type: fix

When the default `ErrorPolicy` (Abort) stops a `CsvLoader` because a record cannot be written, the failed record's partial row no longer reaches the destination, so a caller-owned writer holds only the rows written whole.
