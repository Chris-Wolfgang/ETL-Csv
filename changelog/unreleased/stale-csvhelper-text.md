type: fix

The `[RequiresUnreferencedCode]` messages, the "skipped unmapped record" log text and several comments no longer describe CsvHelper class maps and reflection: they name the library's own binder and discriminator mappings (#992).
