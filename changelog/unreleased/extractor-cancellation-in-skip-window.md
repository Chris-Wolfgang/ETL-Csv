type: fix

`CsvExtractor` now observes cancellation before it reads the preamble, the header and the `SkipItemCount` window, so a cancelled run stops without consuming the skipped rows.
