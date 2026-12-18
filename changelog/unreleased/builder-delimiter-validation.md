type: fix

An empty `Delimiter` now fails when a path-based extractor pipeline is composed, and the deprecated `CsvExtractor.Delimiter` setter rejects it at once, instead of failing mid-enumeration.
