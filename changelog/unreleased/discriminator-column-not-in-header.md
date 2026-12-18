type: fix

A name-based `Discriminator` whose column is missing from the header now fails with a "column not found" error instead of treating every row as an unknown discriminator value, and a negative `ColumnIndex` is rejected when the extractor is constructed.
