type: fix

CsvLoader reads and formats value-type members of class records through typed getters, so writing them no longer boxes each value.
