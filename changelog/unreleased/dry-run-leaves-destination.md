type: fix

A dry run through the path-based loader builder (`.CsvLoader(path).IsDryRun(true)`) no longer touches the destination. It used to commit its empty temporary file, which replaced an existing destination with an empty file, or created an empty file where none existed.
