using System;
using System.Globalization;
using System.Linq;
using CsvHelper;
using CsvHelper.TypeConversion;

namespace Wolfgang.Etl.Csv;

/// <summary>
/// Turns the parser's exceptions into <see cref="CsvDataException"/> (#797), so no CsvHelper type
/// reaches a caller. The parser's exception is not kept: its details are copied, and
/// <see cref="Exception.InnerException"/> is set only to an exception from the caller's own code
/// that the parser wrapped.
/// </summary>
internal static class CsvParserErrors
{
    internal static CsvDataException FromRead(CsvHelperException exception, int preambleLineCount)
    {
        var context = exception.Context;
        var parser = context?.Parser;
        var lineNumber = parser is not null ? parser.RawRow + preambleLineCount : -1;
        var kind = Classify(exception);

        string? columnName;
        int columnNumber;
        if (exception is HeaderValidationException header)
        {
            // The failure is the header as a whole: name what it lacks, not the reader's cursor.
            var missing = header.InvalidHeaders.SelectMany(h => h.Names).ToArray();
            columnName = missing.Length > 0 ? string.Join(", ", missing) : null;
            columnNumber = -1;
        }
        else
        {
            var columnIndex = context?.Reader?.CurrentIndex ?? -1;
            var headerRecord = context?.Reader?.HeaderRecord;
            columnName = headerRecord is not null && columnIndex >= 0 && columnIndex < headerRecord.Length
                ? headerRecord[columnIndex]
                : null;
            columnNumber = columnIndex >= 0 ? columnIndex + 1 : -1;
        }

        return new CsvDataException
        (
            kind,
            BuildMessage(kind, Detail(exception), lineNumber, columnNumber, columnName),
            lineNumber,
            columnNumber,
            columnName,
            parser?.RawRecord,
            CallerException(exception)
        );
    }



    // A failure the library's own binder raised (#931), located like the parser's: the line, the current
    // field and its header name, and the raw record. A header check names the missing columns instead.
    internal static CsvDataException FromFailure
    (
        Binding.CsvReadFailure failure,
        int lineNumber,
        int columnIndex,
        string[]? headerRecord,
        string? rawRecord
    )
    {
        string? columnName;
        int columnNumber;
        if (failure.MissingHeaders is { } missing)
        {
            columnName = missing.Count > 0 ? string.Join(", ", missing) : null;
            columnNumber = -1;
        }
        else
        {
            columnName = headerRecord is not null && columnIndex >= 0 && columnIndex < headerRecord.Length
                ? headerRecord[columnIndex]
                : null;
            columnNumber = columnIndex >= 0 ? columnIndex + 1 : -1;
        }

        return new CsvDataException
        (
            failure.Kind,
            BuildMessage(failure.Kind, failure.Detail, lineNumber, columnNumber, columnName),
            lineNumber,
            columnNumber,
            columnName,
            rawRecord,
            failure.Caller
        );
    }



    internal static CsvDataException FromWrite(CsvHelperException exception, int lineNumber)
    {
        var columnIndex = exception.Context?.Writer?.Index ?? -1;
        var columnNumber = columnIndex >= 0 ? columnIndex + 1 : -1;
        var inner = CallerException(exception);
        var detail = inner is not null
            ? "A record could not be written: " + inner.Message
            : "A record could not be written.";

        return new CsvDataException
        (
            CsvDataErrorKind.Write,
            BuildMessage(CsvDataErrorKind.Write, detail, lineNumber, columnNumber, columnName: null),
            lineNumber,
            columnNumber,
            columnName: null,
            rawRecord: null,
            inner
        );
    }



    internal static CsvDataErrorKind Classify(CsvHelperException exception) => exception switch
    {
        TypeConverterException => CsvDataErrorKind.Conversion,
        HeaderValidationException => CsvDataErrorKind.MissingHeader,
        CsvHelper.MissingFieldException => CsvDataErrorKind.MissingField,
        BadDataException or ParserException => CsvDataErrorKind.MalformedRecord,
        WriterException => CsvDataErrorKind.Write,
        _ => CsvDataErrorKind.Other,
    };



    // The first exception in the chain that did not come from the parser: one thrown by the caller's
    // own code (a property getter, a constructor, a converter it registered) that the parser wrapped.
    internal static Exception? CallerException(Exception exception)
    {
        for (var current = exception.InnerException; current is not null; current = current.InnerException)
        {
            if (current.GetType().Assembly != typeof(CsvHelperException).Assembly)
            {
                return current;
            }
        }

        return null;
    }



    private static string Detail(CsvHelperException exception) => exception switch
    {
        TypeConverterException conversion => string.Format
        (
            CultureInfo.InvariantCulture,
            "The value '{0}' could not be converted to {1}.",
            conversion.Text,
            conversion.MemberMapData.Type.Name
        ),
        HeaderValidationException header => header.InvalidHeaders.SelectMany(h => h.Names).ToArray() is { Length: > 0 } names
            ? "The header record has no column named " + string.Join(", ", names.Select(n => $"'{n}'")) + "."
            : "The header record has no column for a mapped property.",
        CsvHelper.MissingFieldException => "The record has no field for a mapped property.",
        BadDataException or ParserException => "The record is not well-formed CSV.",
        _ => CallerException(exception) is { } inner
            ? "The record could not be read: " + inner.Message
            : "The record could not be read.",
    };



    // "<detail> (line 4, column 3 'Age')" — the location part lists only what is known.
    private static string BuildMessage(CsvDataErrorKind kind, string detail, int lineNumber, int columnNumber, string? columnName)
    {
        var parts = new System.Collections.Generic.List<string>(3);
        if (lineNumber >= 0)
        {
            parts.Add(string.Format(CultureInfo.InvariantCulture, "line {0}", lineNumber));
        }

        if (columnNumber >= 0)
        {
            parts.Add(string.Format(CultureInfo.InvariantCulture, "column {0}", columnNumber));
        }

        if (columnName is not null && kind != CsvDataErrorKind.MissingHeader)
        {
            parts.Add($"'{columnName}'");
        }

        return parts.Count == 0
            ? detail
            : $"{detail} ({string.Join(", ", parts)})";
    }
}
