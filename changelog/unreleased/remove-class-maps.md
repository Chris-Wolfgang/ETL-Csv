type: internal

The library no longer carries the unused CsvHelper class-map binding path; every extract and load already reads and writes records through the library's own binder, so nothing a caller sees changes.
