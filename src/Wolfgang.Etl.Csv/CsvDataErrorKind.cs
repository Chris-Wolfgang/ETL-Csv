namespace Wolfgang.Etl.Csv;

/// <summary>
/// Classifies the failure a <see cref="CsvDataException"/> reports.
/// </summary>
/// <remarks>
/// New kinds may be added in later releases. A <c>switch</c> over this enum should keep a default
/// arm; a failure the library cannot classify more precisely is reported as <see cref="Other"/>.
/// </remarks>
public enum CsvDataErrorKind
{
    /// <summary>A failure the library does not classify more precisely.</summary>
    Other = 0,

    /// <summary>A field's text could not be converted to the mapped property's type.</summary>
    Conversion = 1,

    /// <summary>The header record has no column for a mapped, non-optional property.</summary>
    MissingHeader = 2,

    /// <summary>A record has fewer fields than a mapped, non-optional property needs.</summary>
    MissingField = 3,

    /// <summary>A record is not well-formed CSV, for example a field with an unbalanced quote.</summary>
    MalformedRecord = 4,

    /// <summary>A record could not be written, for example because reading a property threw.</summary>
    Write = 5,
}
