type: fix

Rows skipped for an unmapped discriminator value, an unmapped runtime type or a null record now log their own Debug event (EventId 4 `SkippedUnmappedRecord`, EventId 15 `SkippedNullRecord`) instead of `Skipped item N of <SkipItemCount>`, which misreported them as part of the skip window.
