type: feature

`CsvLoader<T>` now consults the inherited `ErrorPolicy` for a record that cannot be written: `ItemErrorAction.Skip` drops the record without leaving a half-written row and counts it in the new `CsvLoaderProgress.CurrentErrorItemCount`; the default policy still aborts.
