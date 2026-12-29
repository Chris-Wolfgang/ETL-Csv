type: internal

Rows read as `object` and dictionary or dynamic records written now go through the library-owned binder instead of CsvHelper; they read and write as before, failures included. A row read as `object` is now a `Wolfgang.Etl.Csv.Binding.FastDynamicObject` rather than CsvHelper's `FastDynamicObject` (same `GetType().Name`, interfaces and behaviour; only its namespace and assembly differ).
