type: feature

`CsvLoader<T>` now consults the inherited `ErrorPolicy` for a record that cannot be written: `ItemErrorAction.Skip` drops the record without leaving a half-written row and counts it in the new `CsvLoaderProgress.CurrentErrorItemCount`; the default policy still aborts. A record type with no column layout (one that implements `IEnumerable`) is a setup error: its `InvalidOperationException` aborts the load without consulting the policy.
