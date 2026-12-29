using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Wolfgang.Etl.Abstractions;
using Wolfgang.Etl.Csv.Tests.Unit.TestModels;
using Wolfgang.Etl.TestKit;
using Xunit;

namespace Wolfgang.Etl.Csv.Tests.Unit;

/// <summary>
/// Engine parity (#933): which <see cref="CsvDataErrorKind"/> each bad row raises and where it is
/// located, how the extractor's <c>ErrorPolicy</c> routes it (default fail-fast or Skip), and the line
/// numbers the extractor and the loader report (#814). Every expectation is what the library does today.
/// </summary>
public sealed class CsvParityErrorRoutingTests
{
    private static readonly Func<ItemErrorContext, ItemErrorAction> SkipEvery = _ => ItemErrorAction.Skip;



    [Theory]
    [InlineData("Name,Count\r\na,1\r\nb,x\r\n", CsvDataErrorKind.Conversion, 3, 2, "Count")]
    [InlineData("Name,Count\r\na,1\r\nb\r\n", CsvDataErrorKind.MissingField, 3, 2, "Count")]
    [InlineData("Name,Count\r\n\"a\r\nb\",x\r\n", CsvDataErrorKind.Conversion, 3, 2, "Count")]
    [InlineData("Name,Count\r\n# c\r\na,x\r\n", CsvDataErrorKind.MissingField, 2, 2, "Count")]
    [InlineData("Name,Count\r\n\r\n\r\na,x\r\n", CsvDataErrorKind.Conversion, 4, 2, "Count")]
    public async Task By_default_the_first_bad_row_aborts_with_its_kind_and_location
    (
        string text,
        CsvDataErrorKind kind,
        int lineNumber,
        int columnNumber,
        string columnName
    )
    {
        var error = await CsvParityIo.ReadFailureAsync<Row>(text);

        Assert.Equal(kind, error.Kind);
        Assert.Equal(lineNumber, error.LineNumber);
        Assert.Equal(columnNumber, error.ColumnNumber);
        Assert.Equal(columnName, error.ColumnName);
    }



    [Fact]
    public async Task The_exception_carries_the_raw_record_of_the_bad_row()
    {
        var error = await CsvParityIo.ReadFailureAsync<Row>("Name,Count\r\na,1\r\nb,x\r\n");

        Assert.Equal("b,x\r\n", error.RawRecord);
    }



    [Fact]
    public async Task Skip_drops_each_bad_row_counts_it_and_hands_the_policy_the_library_exception()
    {
        var seen = new List<ItemErrorContext>();
        using var reader = CsvParityIo.Reader("Name,Count\r\na,1\r\nb,x\r\nc\r\nd,4\r\n");
        var sut = new CsvExtractor<Row>
        (
            reader,
            new CsvExtractorOptions<Row>
            {
                ErrorPolicy = context =>
                {
                    seen.Add(context);
                    return ItemErrorAction.Skip;
                },
            }
        );
        var progress = new SyncProgress<CsvExtractorProgress>();

        var rows = await sut.ExtractAsync(progress).ToListAsync();

        Assert.Equal
        (
            new[] { new Row { Name = "a", Count = 1 }, new Row { Name = "d", Count = 4 } },
            rows
        );
        Assert.Equal(2, progress.LastValue!.CurrentErrorItemCount);
        Assert.Equal(2, progress.LastValue.CurrentItemCount);
        Assert.Equal
        (
            new long[] { 3, 4 },
            seen.Select(c => c.ItemNumber)
        );
        Assert.Equal
        (
            new[] { CsvDataErrorKind.Conversion, CsvDataErrorKind.MissingField },
            seen.Select(c => Assert.IsType<CsvDataException>(c.Exception).Kind)
        );
    }



    [Fact]
    public async Task Skip_does_not_excuse_a_missing_header_column()
    {
        var error = await CsvParityIo.ReadFailureAsync
        (
            "Name\r\na\r\n",
            new CsvExtractorOptions<Row> { ErrorPolicy = SkipEvery }
        );

        Assert.Equal(CsvDataErrorKind.MissingHeader, error.Kind);
    }



    [Fact]
    public async Task Bad_data_is_tolerated_and_counted_rather_than_routed_to_the_policy()
    {
        // Line 2 is bad data (a quote in an unquoted field) and is kept; line 3 fails conversion and
        // is the only row the policy skips.
        using var reader = CsvParityIo.Reader("Name,Count\r\na\"b,1\r\nc,x\r\n");
        var sut = new CsvExtractor<Row>(reader, new CsvExtractorOptions<Row> { ErrorPolicy = SkipEvery });
        var progress = new SyncProgress<CsvExtractorProgress>();

        var rows = await sut.ExtractAsync(progress).ToListAsync();

        Assert.Equal(new Row { Name = "a\"b", Count = 1 }, Assert.Single(rows));
        Assert.Equal(1, progress.LastValue!.CurrentBadDataCount);
        Assert.Equal(1, progress.LastValue.CurrentErrorItemCount);
    }



    [Theory]
    [InlineData("Name,Count\r\na,1\r\nb,2\r\n", 3)]
    [InlineData("Name,Count\r\na,1\r\nb,2", 3)]
    [InlineData("Name,Count\r\n\"a\r\nx\",1\r\nb,2\r\n", 4)]
    [InlineData("Name,Count\r\na,1\r\n\r\n\r\nb,2\r\n", 5)]
    [InlineData("Name,Count\r\na,1\r\nb,2\r\n\r\n\r\n", 5)]
    [InlineData("Name,Count\r\n", 1)]
    [InlineData("", 0)]
    public async Task The_extractor_reports_the_last_physical_line_it_read_trailing_blank_lines_included(string text, int expected)
    {
        using var reader = CsvParityIo.Reader(text);
        var sut = new CsvExtractor<Row>(reader);
        var progress = new SyncProgress<CsvExtractorProgress>();

        _ = await sut.ExtractAsync(progress).ToListAsync();

        Assert.Equal(expected, progress.LastValue!.CurrentLineNumber);
    }



    [Fact]
    public async Task A_comment_line_is_counted_as_a_physical_line()
    {
        using var reader = CsvParityIo.Reader("Name,Count\r\n# note\r\na,1\r\n");
        var sut = new CsvExtractor<Row>(reader, new CsvExtractorOptions<Row> { AllowComments = true });
        var progress = new SyncProgress<CsvExtractorProgress>();

        var rows = await sut.ExtractAsync(progress).ToListAsync();

        Assert.Single(rows);
        Assert.Equal(3, progress.LastValue!.CurrentLineNumber);
    }



    [Fact]
    public async Task The_loader_and_the_extractor_agree_on_the_line_count_of_records_with_line_breaks()
    {
        var items = new[]
        {
            new Row { Name = "a\r\nb", Count = 1 },
            new Row { Name = "c\nd\re", Count = 2 },
            new Row { Name = "f", Count = 3 },
        };
        using var stream = new MemoryStream();
        using var writer = new StreamWriter(stream, CsvParityIo.Utf8NoBom, 1024, leaveOpen: true);
        var timer = new ManualProgressTimerCore();
        var loader = new CsvLoader<Row>(writer, new CsvLoaderOptions<Row>());
        loader.WithManualProgressTimer(timer);
        var written = new SyncProgress<CsvLoaderProgress>();

        await loader.LoadAsync(ThenTick(items, timer), written);
        await writer.FlushAsync();

        using var reader = CsvParityIo.Reader(stream.ToArray());
        var extractor = new CsvExtractor<Row>(reader);
        var read = new SyncProgress<CsvExtractorProgress>();
        var rows = await extractor.ExtractAsync(read).ToListAsync();

        Assert.Equal(items, rows);
        Assert.Equal(7, written.LastValue!.CurrentLineNumber);
        Assert.Equal(written.LastValue.CurrentLineNumber, read.LastValue!.CurrentLineNumber);
    }



    private static async IAsyncEnumerable<Row> ThenTick(IEnumerable<Row> items, ManualProgressTimerCore timer)
    {
        foreach (var item in items)
        {
            yield return item;
        }

        await Task.Yield();
        timer.Tick();
    }



    [ExcludeFromCodeCoverage]
    public sealed record Row
    {
        public string Name { get; init; } = string.Empty;



        public int Count { get; init; }
    }
}
