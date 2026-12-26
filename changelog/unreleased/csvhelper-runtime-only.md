type: breaking

CsvHelper is no longer visible to your compilation: the package still depends on it and ships it at run time, but a project that referenced `CsvHelper.*` types only through Wolfgang.Etl.Csv now needs its own `CsvHelper` package reference. CsvHelper is an implementation detail and may be upgraded or replaced without notice; a test now fails if any public signature exposes one of its types.
