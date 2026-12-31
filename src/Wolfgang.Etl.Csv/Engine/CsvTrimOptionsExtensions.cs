using CsvHelperTrimOptions = CsvHelper.Configuration.TrimOptions;

namespace Wolfgang.Etl.Csv.Engine;

/// <summary>
/// Translation helpers between the public <see cref="CsvTrimOptions"/> and the
/// underlying CsvHelper flag set.
/// </summary>
internal static class CsvTrimOptionsExtensions
{
    /// <summary>
    /// Translates a <see cref="CsvTrimOptions"/> value into the underlying CsvHelper
    /// flag set. Done by explicit flag-by-flag mapping so the public enum is not
    /// coupled to CsvHelper's numeric values; either enum can change independently
    /// without silently corrupting the other.
    /// </summary>
    public static CsvHelperTrimOptions ToCsvHelper(this CsvTrimOptions options)
    {
        var result = CsvHelperTrimOptions.None;

        if ((options & CsvTrimOptions.Trim) == CsvTrimOptions.Trim)
        {
            // Stryker disable once Assignment : each flag is OR-ed at most once into a value that starts at None, so ^= gives the same result as |=
            result |= CsvHelperTrimOptions.Trim;
        }

        if ((options & CsvTrimOptions.InsideQuotes) == CsvTrimOptions.InsideQuotes)
        {
            // Stryker disable once Assignment : each flag is OR-ed at most once into a value that starts at None, so ^= gives the same result as |=
            result |= CsvHelperTrimOptions.InsideQuotes;
        }

        return result;
    }
}
