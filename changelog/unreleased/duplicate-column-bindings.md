type: fix

Two `[CsvColumn]` properties bound to the same index or name, and two `ColumnMaps` entries with the same `Name`, are now rejected instead of silently reading the same field.
