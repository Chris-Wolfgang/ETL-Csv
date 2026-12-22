type: fix

`CsvExtractorProgress` and `CsvLoaderProgress` now carry `StartedAt` and `Elapsed`, so `ItemsPerSecond` and `EstimatedRemaining` report real values instead of 0 and null for the whole run.
