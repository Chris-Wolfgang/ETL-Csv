type: internal

Records whose layout binds a collection-typed property or constructor parameter now read and write through the library-owned binder instead of CsvHelper's class maps; they read and write as before, failures included. No run binds records through CsvHelper's class maps any more.
