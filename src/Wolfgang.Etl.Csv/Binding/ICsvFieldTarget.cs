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



    /// <summary>
    /// Writes a field converted from a value of <paramref name="fieldType"/>. A <see langword="null"/> field
    /// writes nothing, but <paramref name="fieldType"/> stays the type of the next field written as text
    /// (see <see cref="WriteField"/>).
    /// </summary>
    /// <param name="text">The field, or <see langword="null"/> when the value wrote its own fields.</param>
    /// <param name="fieldType">The type of the value the field was converted from.</param>
    void WriteConvertedField(string? text, Type fieldType);



    /// <summary>
    /// Writes a field of text: its type is the one left by a <see langword="null"/> converted field just
    /// before it, else <see cref="string"/>.
    /// </summary>
    /// <param name="text">The field.</param>
    void WriteField(string? text);



    /// <summary>
    /// Returns whether <paramref name="exception"/> is of a type the writer itself raises. The binder lets
    /// such an exception propagate unchanged, even from the record type's own code, so the writer reports
    /// it as its own; any other exception becomes a <see cref="CsvWriteFailure"/>.
    /// </summary>
    /// <param name="exception">The exception.</param>
    /// <returns><see langword="true"/> when the writer reports the exception itself.</returns>
    bool IsTargetFailure(Exception exception);
}
