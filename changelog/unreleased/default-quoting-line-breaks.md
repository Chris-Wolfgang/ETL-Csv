type: fix

`CsvLoader` now quotes a field that contains a lone carriage return or line feed. The default quoting rule only looked for the whole `NewLine` string (`\r\n` by default), so a field holding just `\n` or `\r` was written unquoted and a reader split its record in two. The default rule is now the library's own and documented on `CsvLoaderOptions.ShouldQuote`: a field is quoted when it contains the quote character, the delimiter, the `NewLine` string, a carriage return or a line feed, or starts or ends with a space. A custom `ShouldQuote` is unaffected.
