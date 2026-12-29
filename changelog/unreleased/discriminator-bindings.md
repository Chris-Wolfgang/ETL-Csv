type: internal

`CsvDiscriminatorBuilder` no longer builds a CsvHelper class map and write delegate for each mapped type; a discriminator now carries only the library's own layouts, which every extract and load already binds through.
