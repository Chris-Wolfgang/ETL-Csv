using System;
using System.Globalization;
using System.IO;
using CsvHelper;
using CsvHelper.Configuration;
using CsvHelper.TypeConversion;
using Wolfgang.Etl.Csv.Binding;
using Wolfgang.Etl.Csv.Engine;
using Xunit;

namespace Wolfgang.Etl.Csv.Tests.Unit;

/// <summary>
/// Tests for the internal translation of the parser's exceptions into <see cref="CsvDataException"/>
/// (#797), and for the public exception type itself.
/// </summary>
public sealed class CsvParserErrorsTests
{
    private static readonly CsvContext Context = new(new CsvConfiguration(CultureInfo.InvariantCulture));



    [Fact]
    public void Each_parser_exception_type_maps_to_its_kind()
    {
        Assert.Equal
        (
            new[]
            {
                CsvDataErrorKind.Conversion,
                CsvDataErrorKind.MissingHeader,
                CsvDataErrorKind.MissingField,
                CsvDataErrorKind.MalformedRecord,
                CsvDataErrorKind.MalformedRecord,
                CsvDataErrorKind.Write,
                CsvDataErrorKind.Other,
            },
            new[]
            {
                CsvParserErrors.Classify(new TypeConverterException(new Int32Converter(), memberMapData: null!, text: "x", Context)),
                CsvParserErrors.Classify(new HeaderValidationException(Context, Array.Empty<InvalidHeader>())),
                CsvParserErrors.Classify(new CsvHelper.MissingFieldException(Context)),
                CsvParserErrors.Classify(new BadDataException("f", "r", Context)),
                CsvParserErrors.Classify(new ParserException(Context)),
                CsvParserErrors.Classify(new WriterException(Context)),
                CsvParserErrors.Classify(new ReaderException(Context)),
            }
        );
    }



    [Fact]
    public void A_read_failure_without_a_parser_context_has_no_location()
    {
        var ex = CsvParserErrors.FromRead(new ReaderException(Context), preambleLineCount: 0);

        Assert.Equal
        (
            (CsvDataErrorKind.Other, -1, -1, (string?)null, (string?)null, "The record could not be read."),
            (ex.Kind, ex.LineNumber, ex.ColumnNumber, ex.ColumnName, ex.RawRecord, ex.Message)
        );
    }



    [Fact]
    public void A_header_failure_with_no_named_columns_falls_back_to_a_general_message()
    {
        var ex = CsvParserErrors.FromRead(new HeaderValidationException(Context, Array.Empty<InvalidHeader>()), preambleLineCount: 0);

        Assert.Equal
        (
            (CsvDataErrorKind.MissingHeader, (string?)null, "The header record has no column for a mapped property."),
            (ex.Kind, ex.ColumnName, ex.Message)
        );
    }



    [Fact]
    public void A_malformed_record_reads_as_malformed()
    {
        var ex = CsvParserErrors.FromRead(new BadDataException("f", "r", Context), preambleLineCount: 0);

        Assert.Equal("The record is not well-formed CSV.", ex.Message);
    }



    [Fact]
    public void A_read_failure_wrapping_the_callers_exception_keeps_it_and_names_it()
    {
        var callers = new InvalidOperationException("ctor failed");

        var ex = CsvParserErrors.FromRead(new ReaderException(Context, "parser text", callers), preambleLineCount: 0);

        Assert.Same(callers, ex.InnerException);
        Assert.Equal("The record could not be read: ctor failed", ex.Message);
    }



    [Fact]
    public void A_write_failure_without_the_callers_exception_has_no_inner_exception()
    {
        var ex = CsvParserErrors.FromWrite(new WriterException(Context), lineNumber: 3);

        Assert.Equal
        (
            (CsvDataErrorKind.Write, 3, (Exception?)null, "A record could not be written. (line 3)"),
            (ex.Kind, ex.LineNumber, ex.InnerException, ex.Message)
        );
    }



    [Fact]
    public void A_read_failure_counts_the_preamble_lines_into_its_line_number()
    {
        using var parser = new CsvParser(new StringReader("a,b\n"), new CsvConfiguration(CultureInfo.InvariantCulture));
        _ = parser.Read();

        var ex = CsvParserErrors.FromRead(new ReaderException(parser.Context), preambleLineCount: 2);

        Assert.Equal(3, ex.LineNumber);
    }



    [Fact]
    public void A_missing_field_reads_as_missing()
    {
        var ex = CsvParserErrors.FromRead(new CsvHelper.MissingFieldException(Context), preambleLineCount: 0);

        Assert.Equal("The record has no field for a mapped property.", ex.Message);
    }



    [Fact]
    public void A_binder_write_failure_is_located_at_its_field_and_names_the_callers_exception()
    {
        var callers = new InvalidOperationException("getter failed");

        var ex = CsvParserErrors.FromWriteFailure(new CsvWriteFailure("binder text", callers), lineNumber: 0, columnIndex: 0);

        Assert.Equal
        (
            (CsvDataErrorKind.Write, 0, 1, (Exception?)callers, "A record could not be written: getter failed (line 0, column 1)"),
            (ex.Kind, ex.LineNumber, ex.ColumnNumber, ex.InnerException, ex.Message)
        );
    }



    [Fact]
    public void A_binder_write_failure_finds_the_callers_exception_past_a_parser_exception()
    {
        var callers = new FormatException("bad");

        var ex = CsvParserErrors.FromWriteFailure(new CsvWriteFailure("binder text", new ReaderException(Context, "parser", callers)), lineNumber: 2, columnIndex: -1);

        Assert.Equal
        (
            (-1, (Exception?)callers),
            (ex.ColumnNumber, ex.InnerException)
        );
    }



    [Fact]
    public void The_callers_exception_is_found_past_a_nested_parser_exception()
    {
        var callers = new FormatException("bad");
        var nested = new ReaderException(Context, "inner parser", callers);

        Assert.Same(callers, CsvParserErrors.CallerException(new WriterException(Context, "outer", nested)));
    }



    [Fact]
    public void A_chain_of_only_parser_exceptions_has_no_callers_exception()
    {
        var nested = new ReaderException(Context, "inner parser", new ParserException(Context));

        Assert.Null(CsvParserErrors.CallerException(new WriterException(Context, "outer", nested)));
    }



    [Fact]
    public void The_message_only_constructors_leave_the_location_unknown()
    {
        var inner = new InvalidOperationException();
        var all = new[] { new CsvDataException(), new CsvDataException("m"), new CsvDataException("m", inner) };

        Assert.All
        (
            all,
            ex => Assert.Equal
            (
                (CsvDataErrorKind.Other, -1, -1, (string?)null, (string?)null),
                (ex.Kind, ex.LineNumber, ex.ColumnNumber, ex.ColumnName, ex.RawRecord)
            )
        );
        Assert.Same(inner, all[2].InnerException);
    }



    [Fact]
    public void The_full_constructor_keeps_every_value()
    {
        var inner = new InvalidOperationException();

        var ex = new CsvDataException(CsvDataErrorKind.MissingField, "m", 4, 2, "Name", "a,b", inner);

        Assert.Equal
        (
            (CsvDataErrorKind.MissingField, "m", 4, 2, (string?)"Name", (string?)"a,b", (Exception?)inner),
            (ex.Kind, ex.Message, ex.LineNumber, ex.ColumnNumber, ex.ColumnName, ex.RawRecord, ex.InnerException)
        );
    }
}
