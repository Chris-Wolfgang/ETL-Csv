type: fix

A discriminator type mapped without a layout of its own (no `[CsvColumn]` attributes and no per-type column maps) now reads and writes with its own convention layout. It used to borrow the base type's layout, as CsvHelper 33 did, which silently dropped the derived type's own columns on read and write, and failed to construct a derived type whose base is read through its constructor (#984). A collection-typed discriminator type still binds through its base type's layout, since it has no convention layout.
