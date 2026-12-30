using System;
using System.Globalization;
using System.Linq;
using CsvHelper;
using CsvHelper.TypeConversion;
using Wolfgang.Etl.Csv.Binding;

namespace Wolfgang.Etl.Csv.Engine;

/// <summary>
/// Turns the parser's exceptions, and the binder's <see cref="CsvReadFailure"/> and
/// <see cref="CsvWriteFailure"/>, into <see cref="CsvDataException"/> (#797, #932), so no CsvHelper type
/// reaches a caller. Only the engine's reader and writer use it: they raise the library's exception where
/// the failure happens. The parser's exception is not kept: its details are copied, and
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
        CsvReadFailure failure,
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



    internal static CsvDataException FromWrite(CsvHelperException exception, int lineNumber) =>
        Write(lineNumber, exception.Context?.Writer?.Index ?? -1, CallerException(exception));



    // A failure the library's own binder raised while writing (#931), located at the field being written.
    // Its message is not shown: the caller sees the same text as for the parser's write failures.
    internal static CsvDataException FromWriteFailure(CsvWriteFailure failure, int lineNumber, int columnIndex) =>
        Write(lineNumber, columnIndex, FirstCallerException(failure.InnerException));



    // A collection record type's failure (#932) where the read path reports it as the record's: exactly
    // as it reported CsvHelper's ConfigurationException, which carried no location and no caller exception.
    internal static CsvDataException FromRecordTypeRead() =>
        new
        (
            CsvDataErrorKind.Other,
            "The record could not be read.",
            lineNumber: -1,
            columnNumber: -1,
            columnName: null,
            rawRecord: null,
            innerException: null
        );



    // The same on the write path: located at the line being written, as the parser's write failures are.
    internal static CsvDataException FromRecordTypeWrite(int lineNumber) =>
        Write(lineNumber, columnIndex: -1, inner: null);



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
    internal static Exception? CallerException(Exception exception) => FirstCallerException(exception.InnerException);



    // A write failure at the given line and field, carrying the caller's exception that caused it, if any.
    private static CsvDataException Write(int lineNumber, int columnIndex, Exception? inner)
    {
        var columnNumber = columnIndex >= 0 ? columnIndex + 1 : -1;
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



    // The first exception from start down its chain that did not come from the parser.
    private static Exception? FirstCallerException(Exception? start)
    {
        for (var current = start; current is not null; current = current.InnerException)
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
