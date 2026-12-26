using System;
using System.Globalization;
using CsvHelper;

namespace Wolfgang.Etl.Csv;

/// <summary>
/// Writes records of one <see cref="CsvRecordBinding"/> to a CsvHelper 34 writer.
/// </summary>
internal static class CsvBindingWriter
{
    /// <summary>Writes the header of <paramref name="binding"/>, without ending the record.</summary>
    public static void WriteHeader(CsvWriter writer, CsvRecordBinding binding)
    {
        foreach (var member in binding.WriteMembers)
        {
            writer.WriteField(member.Name);
        }
    }



    /// <summary>Writes the fields of <paramref name="record"/>, without ending the record.</summary>
    public static void WriteFields
    (
        CsvWriter writer,
        CsvRecordBinding binding,
        object record,
        CultureInfo culture,
        bool trim,
        Func<CsvShouldQuoteContext, bool>? shouldQuote
    )
    {
        foreach (var member in binding.WriteMembers)
        {
            var text = member.Formatter.Format(record, member.Format, culture);
            if (trim)
            {
                text = text.Trim();
            }

            var quoting = shouldQuote is not null && shouldQuote(new CsvShouldQuoteContext(text, member.Type))
                ? CsvQuoting.Always
                : CsvQuoting.WhenNeededOrWhitespace;

            writer.WriteField(text, quoting);
        }
    }
}
