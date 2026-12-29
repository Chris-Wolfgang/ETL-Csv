using System;
using System.Globalization;
using System.Text;

namespace Wolfgang.Etl.Csv.Engine;

/// <summary>
/// The dialect settings the loader hands the CSV engine, in library terms (#930).
/// </summary>
/// <param name="Culture">The culture used to format values.</param>
/// <param name="Delimiter">The field delimiter.</param>
/// <param name="Escape">The character that escapes a quote inside a quoted field.</param>
/// <param name="Encoding">The encoding the engine is told the destination uses.</param>
/// <param name="NewLine">The row terminator.</param>
/// <param name="Quote">The quote character.</param>
/// <param name="TrimOptions">How fields are trimmed.</param>
/// <param name="ShouldQuote">
/// Decides, for each field's final text and its member type, whether the field is quoted. It sees every
/// field just before it is written, header names included.
/// </param>
internal sealed record CsvWriteSettings
(
    CultureInfo Culture,
    string Delimiter,
    char Escape,
    Encoding Encoding,
    string NewLine,
    char Quote,
    CsvTrimOptions TrimOptions,
    Func<string?, Type, bool> ShouldQuote
);
