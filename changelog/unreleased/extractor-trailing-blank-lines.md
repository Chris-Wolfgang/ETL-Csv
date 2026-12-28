type: fix

`CsvExtractorProgress.CurrentLineNumber` now counts blank lines at the end of the source, as its documentation says (every physical line counts). Before, the final report stopped at the last record or comment, so a file ending in blank lines reported fewer lines than it has.
