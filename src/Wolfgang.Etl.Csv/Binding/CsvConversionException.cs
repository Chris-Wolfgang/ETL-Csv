using System;
using System.Diagnostics.CodeAnalysis;

namespace Wolfgang.Etl.Csv.Binding;

/// <summary>
/// Thrown by a <see cref="CsvValueConverter"/> when a field's text is not a valid value of the member's
/// type, or when the type cannot be converted at all (#931). The read and write paths turn it into a
/// <see cref="CsvDataException"/> of kind <see cref="CsvDataErrorKind.Conversion"/> or
/// <see cref="CsvDataErrorKind.Write"/>.
/// </summary>
[SuppressMessage("Design", "RCS1194:Implement exception constructors", Justification = "An internal signal between a converter and the read/write paths; it is always built from the field text and never escapes the library.")]
[SuppressMessage("Major Code Smell", "S3871:Exception types should be \"public\"", Justification = "Never escapes the library: the read and write paths turn it into a CsvDataException.")]
internal sealed class CsvConversionException : Exception
{
    /// <summary>
    /// Initializes a new instance of the <see cref="CsvConversionException"/> class.
    /// </summary>
    /// <param name="text">The text that could not be converted; <see langword="null"/> is kept as empty.</param>
    internal CsvConversionException(string? text)
        : base("The conversion cannot be performed.")
    {
        Text = text ?? string.Empty;
    }



    /// <summary>Gets the text that could not be converted.</summary>
    public string Text { get; }
}
