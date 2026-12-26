type: feature

`CsvExtractorOptions<TRecord>.Culture` and `CsvLoaderOptions<TRecord>.Culture` choose the culture used to parse and format numbers and dates. Unset, the host's current culture is used as before; set `CultureInfo.InvariantCulture` for files exchanged between systems, so that `9.99` is not read as `999` on a de-DE host.
