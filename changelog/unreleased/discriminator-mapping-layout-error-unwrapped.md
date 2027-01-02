type: breaking

A `CsvDiscriminator` whose `Mapping` is set directly (not through `CsvDiscriminatorBuilder`) no longer wraps a mapped type's column-layout error in `TargetInvocationException`: the first extract or load now throws the layout's own exception (for example `InvalidOperationException` for a type that implements `IEnumerable` or binds the same column twice), the same one `CsvDiscriminatorBuilder.Map` and the record type's own options throw. Code that caught `TargetInvocationException` and read its `InnerException` should catch that exception instead.
