namespace Wolfgang.Etl.Csv.Binding;

/// <summary>
/// The kind of value conversion a member type has, which decides how a convention layout binds a
/// property of that type (#931).
/// </summary>
internal enum CsvConverterKind
{
    /// <summary>The type has no conversion: a property of it binds to the columns of its own members.</summary>
    None,

    /// <summary>The type converts to and from one field.</summary>
    Value,

    /// <summary>The type is a collection: a property of it is left out of a layout matched by header.</summary>
    Collection,
}
