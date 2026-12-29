using System.Globalization;
using System.Text;

namespace Wolfgang.Etl.Csv.Engine;

/// <summary>
/// The dialect and binding settings the extractor hands the CSV engine, in library terms (#930).
/// </summary>
/// <param name="Culture">The culture used to parse values.</param>
/// <param name="AllowComments">Whether lines that start with <paramref name="Comment"/> are skipped.</param>
/// <param name="Comment">The comment character.</param>
/// <param name="Delimiter">The field delimiter.</param>
/// <param name="Escape">The character that escapes a quote inside a quoted field.</param>
/// <param name="Encoding">The encoding the engine is told the source uses.</param>
/// <param name="HasHeaderRecord">Whether the first record is a header.</param>
/// <param name="IgnoreBlankLines">Whether blank lines are skipped.</param>
/// <param name="Quote">The quote character.</param>
/// <param name="TrimOptions">How fields are trimmed.</param>
/// <param name="IsPolymorphic">
/// Whether rows bind to different concrete types (a discriminator is set): the header is then not
/// validated against the base type, and a row narrower than its type's mapping is tolerated.
/// </param>
internal sealed record CsvReadSettings
(
    CultureInfo Culture,
    bool AllowComments,
    char Comment,
    string Delimiter,
    char Escape,
    Encoding Encoding,
    bool HasHeaderRecord,
    bool IgnoreBlankLines,
    char Quote,
    CsvTrimOptions TrimOptions,
    bool IsPolymorphic
);
