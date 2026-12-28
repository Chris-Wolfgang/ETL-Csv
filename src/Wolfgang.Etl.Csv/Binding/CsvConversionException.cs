using System;

namespace Wolfgang.Etl.Csv.Binding;

/// <summary>
/// Thrown by a <see cref="CsvValueConverter"/> when a field's text is not a valid value of the member's
/// type, or when the type cannot be converted at all (#931). The read and write paths turn it into a
/// <see cref="CsvDataException"/> of kind <see cref="CsvDataErrorKind.Conversion"/> or
/// <see cref="CsvDataErrorKind.Write"/>.
/// </summary>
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
