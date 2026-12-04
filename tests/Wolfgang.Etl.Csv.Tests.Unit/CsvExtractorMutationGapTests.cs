using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Threading.Tasks;
using Wolfgang.Etl.Abstractions;
using Wolfgang.Etl.Csv.Tests.Unit.TestModels;
using Xunit;

// The deprecated BadDataFound / ReadingExceptionOccurred observation callbacks still fire; these
// tests pin what they report.
#pragma warning disable CS0618

namespace Wolfgang.Etl.Csv.Tests.Unit;

/// <summary>
/// Closes <see cref="CsvExtractor{TRecord}"/> gaps that Stryker reported as surviving mutants (#404):
/// line numbers after a skipped preamble, the reading-exception column lookup, and the bad-data count
/// restarting on a reused extractor.
/// </summary>
public sealed class CsvExtractorMutationGapTests
{
    [Fact]
    public async Task ExtractAsync_when_a_preamble_is_skipped_progress_reports_the_physical_line_number()
    {
        var csv = "banner one\nbanner two\nFirstName,LastName,Age\nAnn,Lee,1\nBob,Ray,2\n";
        var sut = new CsvExtractor<PersonRecord>
        (
            Reader(csv),
            new CsvExtractorOptions<PersonRecord> { InitialRecordIndex = 3 }
        );
        var progress = new SyncProgress<CsvExtractorProgress>();

        await DrainAsync(sut, progress);

        Assert.Equal(5, progress.LastValue!.CurrentLineNumber);
    }



    [Fact]
    public async Task ExtractAsync_when_a_preamble_is_skipped_ErrorPolicy_sees_the_physical_line_number()
    {
        var csv = "banner one\nbanner two\nFirstName,LastName,Age\nAnn,Lee,1\nBob,Ray,x\n";
        var itemNumbers = new List<long>();
        var sut = new CsvExtractor<PersonRecord>
        (
            Reader(csv),
            new CsvExtractorOptions<PersonRecord> { InitialRecordIndex = 3 }
        )
        {
            ErrorPolicy = context =>
            {
                itemNumbers.Add(context.ItemNumber);
                return ItemErrorAction.Skip;
            },
        };

        await DrainAsync(sut);

        Assert.Equal(new long[] { 5 }, itemNumbers);
    }



    [Fact]
    public async Task ExtractAsync_when_a_preamble_is_skipped_BadDataFound_reports_the_physical_line_number()
    {
        var csv = "banner\nFirstName,LastName,Age\nAl\"ice,Smith,30\n";
        var lines = new List<int>();
        var sut = new CsvExtractor<PersonRecord>
        (
            Reader(csv),
            new CsvExtractorOptions<PersonRecord> { InitialRecordIndex = 2 }
        )
        {
            BadDataFound = info => lines.Add(info.LineNumber),
        };

        await DrainAsync(sut);

        Assert.Equal(new[] { 3 }, lines);
    }



    [Fact]
    public async Task ExtractAsync_when_a_row_is_missing_a_field_reports_no_value_for_the_missing_column()
    {
        // The failing column index (2) is past the end of the two-field row, so the value lookup
        // must be bounds-checked instead of throwing from inside the callback.
        var csv = "FirstName,LastName,Age\nAnn,Lee\n";
        var reported = new List<CsvReadingExceptionInfo>();
        var sut = new CsvExtractor<PersonRecord>(Reader(csv))
        {
            ErrorPolicy = _ => ItemErrorAction.Skip,
            ReadingExceptionOccurred = reported.Add,
        };

        await DrainAsync(sut);

        var info = Assert.Single(reported);
        Assert.Equal("Age", info.ColumnName);
        Assert.Null(info.ColumnValue);
    }



    [Fact]
    public async Task ExtractAsync_when_the_extractor_is_reused_restarts_the_bad_data_count()
    {
        var sut = new CsvExtractor<PersonRecord>(Reader("FirstName,LastName,Age\nAl\"ice,Smith,30\n"));
        await DrainAsync(sut);

        // The reader is exhausted, so the second run reads nothing; only the reset brings the count to 0.
        var progress = new SyncProgress<CsvExtractorProgress>();
        await DrainAsync(sut, progress);

        Assert.Equal(0, progress.LastValue!.CurrentBadDataCount);
    }



    private static StreamReader Reader(string csv) =>
        new(new MemoryStream(Encoding.UTF8.GetBytes(csv)), Encoding.UTF8);



    private static async Task DrainAsync(CsvExtractor<PersonRecord> sut, IProgress<CsvExtractorProgress>? progress = null)
    {
        var items = progress is null ? sut.ExtractAsync() : sut.ExtractAsync(progress);
        await foreach (var _ in items)
        {
        }
    }
}
