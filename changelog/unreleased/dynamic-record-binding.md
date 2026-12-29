type: internal

Rows read as `object` and dictionary or dynamic records written now go through the library-owned binder instead of CsvHelper; they read and write exactly as before, failures included.
