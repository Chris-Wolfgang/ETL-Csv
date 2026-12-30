using System;
using System.Collections.Generic;
using System.Globalization;

namespace Wolfgang.Etl.Csv.Binding;

/// <summary>
/// The raw fields of the current record, as the binder reads them (#931). Implemented by the reader
/// that parses the file; failures the parser raises (a missing field, malformed data) propagate as its
/// own exceptions.
/// </summary>
internal interface ICsvFieldSource
{
    /// <summary>Gets a value indicating whether the file has a header record.</summary>
    bool HasHeaderRecord { get; }



    /// <summary>Gets the culture of the run.</summary>
    CultureInfo Culture { get; }



    /// <summary>Gets the names of the header record, or <see langword="null"/> when the file has none.</summary>
    IReadOnlyList<string>? HeaderRecord { get; }



    /// <summary>Gets the number of fields in the current record.</summary>
    int FieldCount { get; }



    /// <summary>
    /// Returns the 0-based index of the header column named <paramref name="name"/>, or -1: the first such
    /// column when <paramref name="index"/> is 0, the second when it is 1, and so on.
    /// </summary>
    /// <param name="name">The column name; <see langword="null"/> is looked up as the parser looks it up.</param>
    /// <param name="index">Which of the columns of that name, 0 for the first.</param>
    /// <param name="isTryGet">Whether a missing column is expected, so it is never reported.</param>
    /// <param name="isOptional">Whether the column is optional, so a missing one is not reported.</param>
    /// <returns>The index, or -1 when the header has no such column.</returns>
    /// <remarks>A file with no header record fails as the parser does.</remarks>
    int GetFieldIndex(string? name, int index, bool isTryGet, bool isOptional);



    /// <summary>
    /// Returns the field at <paramref name="index"/> and makes it the current field. A field past the end
    /// of the record is reported as missing, or read as <see langword="null"/> when missing fields are
    /// tolerated.
    /// </summary>
    /// <param name="index">The 0-based index.</param>
    /// <returns>The field, or <see langword="null"/>.</returns>
    string? GetField(int index);



    /// <summary>
    /// Reads the field at <paramref name="index"/> as text, making it the current field, without reporting
    /// a field past the end of the record.
    /// </summary>
    /// <param name="index">The 0-based index.</param>
    /// <param name="field">The field, or <see langword="null"/> when it could not be read.</param>
    /// <returns><see langword="true"/> when the field was read.</returns>
    bool TryGetField(int index, out string? field);



    /// <summary>
    /// Returns whether <paramref name="exception"/> is of a type the parser itself raises. The binder lets
    /// such an exception propagate unchanged, even from the record type's own code, so the reader reports
    /// it as the parser's; any other exception becomes a <see cref="CsvReadFailure"/>.
    /// </summary>
    /// <param name="exception">The exception.</param>
    /// <returns><see langword="true"/> when the reader reports the exception as the parser's.</returns>
    bool IsSourceFailure(Exception exception);
}
