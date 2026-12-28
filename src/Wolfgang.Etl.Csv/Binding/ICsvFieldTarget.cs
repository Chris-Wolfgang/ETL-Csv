using System;
using System.Globalization;

namespace Wolfgang.Etl.Csv.Binding;

/// <summary>
/// The fields of the record being written, as the binder writes them (#931). Implemented by the writer
/// that formats the file, which trims, quotes and escapes each field.
/// </summary>
internal interface ICsvFieldTarget
{
    /// <summary>Gets the culture of the run.</summary>
    CultureInfo Culture { get; }



    /// <summary>Writes a header name.</summary>
    /// <param name="name">The name.</param>
    void WriteHeaderField(string name);



    /// <summary>Writes a field converted from a value of <paramref name="fieldType"/>.</summary>
    /// <param name="text">The field.</param>
    /// <param name="fieldType">The type of the value the field was converted from.</param>
    void WriteConvertedField(string text, Type fieldType);
}
