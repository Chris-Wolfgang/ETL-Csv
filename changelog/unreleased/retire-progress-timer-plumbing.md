type: internal

`CsvExtractor` and `CsvLoader` drop their internal progress-timer injection constructor and `CreateProgressTimer` override and inherit the base progress timer unchanged; tests now drive progress ticks through TestKit's `ManualProgressTimerCore`. No behaviour change for consumers.
