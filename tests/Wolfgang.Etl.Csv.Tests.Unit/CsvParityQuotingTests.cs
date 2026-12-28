using System;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Wolfgang.Etl.Csv.Tests.Unit.TestModels;
using Xunit;

namespace Wolfgang.Etl.Csv.Tests.Unit;

/// <summary>
/// Engine parity (#933): quoted fields with line breaks and doubled quotes in both directions, blank
/// lines, the final line ending, a byte order mark, and the trim options. Every expectation is what the
/// library does today.
/// </summary>
public sealed class CsvParityQuotingTests
{
    [Theory]
    [InlineData("a\rb")]
    [InlineData("a\nb")]
    [InlineData("a\r\nb")]
    [InlineData("a\"b")]
    [InlineData("\"\"")]
    [InlineData("a,\r\n\"b\"\n,c\r")]
    public async Task A_field_with_line_breaks_or_quotes_round_trips(string value)
    {
        var row = new TextRow { Text = value, Tail = "end" };

        var read = await CsvParityIo.RoundTripAsync(row);

        Assert.Equal(row, read);
    }



    [Theory]
    [InlineData("a\r\nb", "\"a\r\nb\"")]
    [InlineData("a\"\"b", "\"a\"\"\"\"b\"")]
    [InlineData("\r\n", "\"\r\n\"")]
    public async Task A_field_that_needs_quoting_is_written_with_its_line_breaks_verbatim_and_its_quotes_doubled(string value, string expected)
    {
        var text = await CsvParityIo.WriteAsync
        (
            new CsvLoaderOptions<TextRow> { HasHeaderRecord = false },
            new TextRow { Text = value, Tail = "end" }
        );

        Assert.Equal(expected + ",end\r\n", text);
    }



    [Theory]
    [InlineData("\"a\rb\"", "a\rb")]
    [InlineData("\"a\nb\"", "a\nb")]
    [InlineData("\"a\r\nb\"", "a\r\nb")]
    [InlineData("\"a\"\"b\"", "a\"b")]
    [InlineData("\"\"\"\"", "\"")]
    [InlineData("\"\"", "")]
    [InlineData("\"a,b\"", "a,b")]
    public async Task A_quoted_field_is_read_with_its_line_breaks_kept_and_its_doubled_quotes_undoubled(string field, string expected)
    {
        var rows = await CsvParityIo.ReadAsync<TextRow>("Text,Tail\r\n" + field + ",end\r\n");

        Assert.Equal(new TextRow { Text = expected, Tail = "end" }, Assert.Single(rows));
    }



    [Fact]
    public async Task Records_may_end_with_LF_CR_or_CRLF_in_the_same_file()
    {
        var rows = await CsvParityIo.ReadAsync<TextRow>("Text,Tail\na,1\rb,2\r\nc,3\n");

        Assert.Equal
        (
            new[] { "a", "b", "c" },
            rows.Select(r => r.Text)
        );
    }



    [Fact]
    public async Task A_quote_inside_an_unquoted_field_is_kept_and_counted_as_bad_data()
    {
        using var reader = CsvParityIo.Reader("Text,Tail\r\na\"b,end\r\n");
        var sut = new CsvExtractor<TextRow>(reader);
        var progress = new SyncProgress<CsvExtractorProgress>();

        var rows = await sut.ExtractAsync(progress).ToListAsync();

        Assert.Equal(new TextRow { Text = "a\"b", Tail = "end" }, Assert.Single(rows));
        Assert.Equal(1, progress.LastValue!.CurrentBadDataCount);
    }



    [Fact]
    public async Task Text_after_a_closing_quote_is_kept_and_counted_as_bad_data()
    {
        using var reader = CsvParityIo.Reader("Text,Tail\r\n\"ab\"c,end\r\n");
        var sut = new CsvExtractor<TextRow>(reader);
        var progress = new SyncProgress<CsvExtractorProgress>();

        var rows = await sut.ExtractAsync(progress).ToListAsync();

        Assert.Equal(new TextRow { Text = "abc", Tail = "end" }, Assert.Single(rows));
        Assert.Equal(1, progress.LastValue!.CurrentBadDataCount);
    }



    [Fact]
    public async Task A_quote_left_open_at_the_end_of_the_file_takes_the_rest_of_the_file_as_the_field()
    {
        using var reader = CsvParityIo.Reader("Text,Tail\r\nx,1\r\n\"open,2\r\ny,3\r\n");
        var sut = new CsvExtractor<TextRow>(reader);

        var error = await Assert.ThrowsAsync<CsvDataException>(() => sut.ExtractAsync().ToListAsync().AsTask());

        Assert.Equal(CsvDataErrorKind.MissingField, error.Kind);
    }



    [Theory]
    [InlineData("Text,Tail\r\na,1\r\n\r\nb,2\r\n")]
    [InlineData("Text,Tail\r\n\r\na,1\r\n\r\n\r\nb,2\r\n\r\n")]
    [InlineData("Text,Tail\na,1\n\nb,2\n")]
    public async Task Blank_lines_are_skipped_by_default(string text)
    {
        var rows = await CsvParityIo.ReadAsync<TextRow>(text);

        Assert.Equal
        (
            new[] { "a", "b" },
            rows.Select(r => r.Text)
        );
    }



    [Fact]
    public async Task A_line_of_only_spaces_is_not_blank()
    {
        var rows = await CsvParityIo.ReadAsync<SingleRow>("Text\r\na\r\n   \r\nb\r\n");

        Assert.Equal
        (
            new[] { "a", "   ", "b" },
            rows.Select(r => r.Text)
        );
    }



    [Fact]
    public async Task With_IgnoreBlankLines_off_a_blank_line_is_a_record_with_one_empty_field()
    {
        var rows = await CsvParityIo.ReadAsync
        (
            "Text\r\na\r\n\r\nb\r\n",
            new CsvExtractorOptions<SingleRow> { IgnoreBlankLines = false }
        );

        Assert.Equal
        (
            new[] { "a", string.Empty, "b" },
            rows.Select(r => r.Text)
        );
    }



    [Fact]
    public async Task With_IgnoreBlankLines_off_a_blank_line_is_missing_the_second_field()
    {
        var error = await CsvParityIo.ReadFailureAsync
        (
            "Text,Tail\r\na,1\r\n\r\nb,2\r\n",
            new CsvExtractorOptions<TextRow> { IgnoreBlankLines = false }
        );

        Assert.Equal(CsvDataErrorKind.MissingField, error.Kind);
        Assert.Equal(3, error.LineNumber);
    }



    [Theory]
    [InlineData("Text,Tail\r\na,1\r\nb,2\r\n")]
    [InlineData("Text,Tail\r\na,1\r\nb,2")]
    [InlineData("Text,Tail\na,1\nb,2")]
    [InlineData("Text,Tail\r\na,1\r\n\"b\",\"2\"")]
    public async Task The_last_record_reads_the_same_with_or_without_a_final_line_ending(string text)
    {
        var rows = await CsvParityIo.ReadAsync<TextRow>(text);

        Assert.Equal
        (
            new[] { new TextRow { Text = "a", Tail = "1" }, new TextRow { Text = "b", Tail = "2" } },
            rows
        );
    }



    [Fact]
    public async Task The_loader_ends_the_last_record_with_a_line_ending()
    {
        var text = await CsvParityIo.WriteAsync<TextRow>(null, new TextRow { Text = "a", Tail = "1" });

        Assert.EndsWith("a,1\r\n", text, StringComparison.Ordinal);
    }



    [Fact]
    public async Task A_UTF8_byte_order_mark_is_not_part_of_the_first_header_name()
    {
        var bytes = new UTF8Encoding(encoderShouldEmitUTF8Identifier: true)
            .GetPreamble()
            .Concat(CsvParityIo.Utf8NoBom.GetBytes("Text,Tail\r\na,1\r\n"))
            .ToArray();
        using var reader = CsvParityIo.Reader(bytes);
        var sut = new CsvExtractor<TextRow>(reader);

        var rows = await sut.ExtractAsync().ToListAsync();

        Assert.Equal(new TextRow { Text = "a", Tail = "1" }, Assert.Single(rows));
    }



    [Fact]
    public async Task Without_a_byte_order_mark_the_file_reads_the_same()
    {
        var rows = await CsvParityIo.ReadAsync<TextRow>("Text,Tail\r\na,1\r\n");

        Assert.Equal(new TextRow { Text = "a", Tail = "1" }, Assert.Single(rows));
    }



    [Theory]
    [InlineData(CsvTrimOptions.None, "  a  ", "  \" b \"  ")]
    [InlineData(CsvTrimOptions.Trim, "a", " b ")]
    [InlineData(CsvTrimOptions.InsideQuotes, "  a  ", "  \" b \"  ")]
    [InlineData(CsvTrimOptions.Trim | CsvTrimOptions.InsideQuotes, "a", "b")]
    public async Task TrimOptions_on_read_decide_whether_spaces_around_a_quoted_field_keep_its_quotes_literal(CsvTrimOptions trim, string unquoted, string quoted)
    {
        var rows = await CsvParityIo.ReadAsync
        (
            "Text,Tail\r\n  a  ,  \" b \"  \r\n",
            new CsvExtractorOptions<TextRow> { TrimOptions = trim }
        );

        Assert.Equal(new TextRow { Text = unquoted, Tail = quoted }, Assert.Single(rows));
    }



    [Theory]
    [InlineData(CsvTrimOptions.None, "\"  a  \",b\r\n")]
    [InlineData(CsvTrimOptions.Trim, "a,b\r\n")]
    [InlineData(CsvTrimOptions.InsideQuotes, "\"  a  \",b\r\n")]
    public async Task TrimOptions_on_write_trim_only_with_Trim(CsvTrimOptions trim, string expected)
    {
        var text = await CsvParityIo.WriteAsync
        (
            new CsvLoaderOptions<TextRow> { HasHeaderRecord = false, TrimOptions = trim },
            new TextRow { Text = "  a  ", Tail = "b" }
        );

        Assert.Equal(expected, text);
    }



    [ExcludeFromCodeCoverage]
    public sealed record TextRow
    {
        public string Text { get; init; } = string.Empty;



        public string Tail { get; init; } = string.Empty;
    }



    [ExcludeFromCodeCoverage]
    public sealed record SingleRow
    {
        public string Text { get; init; } = string.Empty;
    }
}
