type: internal

The engine's reader and writer now raise the library's `CsvDataException` themselves, from the parser's exceptions and from the binder's failures alike, and the translation lives with them; no code outside the engine handles a CsvHelper exception. Every `CsvDataException` a caller sees is unchanged.
