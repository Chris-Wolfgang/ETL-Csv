using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.IO;
using System.Text;
using System.Threading.Tasks;
using Wolfgang.Etl.Abstractions;
using Wolfgang.Etl.Csv.Engine;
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
    public async Task A_failure_the_reading_exception_handler_rethrows_bypasses_a_skip_policy()
    {
        // Line 2 fails to convert and the handler lets it through, so the Skip policy drops it. On line 3
        // the handler throws the exception it was handed: that throw is the caller's own, not a row the
        // engine failed to read, so the policy must not swallow it and the run fails on line 3.
        var skippedLines = new List<long>();
        var sut = new CsvExtractor<PersonRecord>(Reader("FirstName,LastName,Age\nAnn,Lee,x\nBo,Ray,y\n"))
        {
            ErrorPolicy = context =>
            {
                skippedLines.Add(context.ItemNumber);
                return ItemErrorAction.Skip;
            },
            ReadingExceptionOccurred = info =>
            {
                if (info.LineNumber == 3)
                {
                    throw info.Exception;
                }
            },
        };

        var ex = await Assert.ThrowsAsync<CsvDataException>(() => DrainAsync(sut));

        Assert.Equal
        (
            (3, 2L),
            (ex.LineNumber, Assert.Single(skippedLines))
        );
    }



    [Fact]
    public async Task ExtractAsync_when_the_file_ends_inside_the_preamble_counts_only_the_lines_read()
    {
        // Two lines exist but InitialRecordIndex asks to skip four: the preamble loop must stop at
        // the end of the file instead of counting lines that are not there.
        var sut = new CsvExtractor<PersonRecord>
        (
            Reader("banner one\nbanner two\n"),
            new CsvExtractorOptions<PersonRecord> { InitialRecordIndex = 5 }
        );
        var progress = new SyncProgress<CsvExtractorProgress>();

        await DrainAsync(sut, progress);

        Assert.Equal(2, progress.LastValue!.CurrentLineNumber);
    }



    [Fact]
    public async Task ExtractAsync_when_SkipItemCount_exceeds_the_rows_skips_only_the_rows_present()
    {
        // One data row exists but SkipItemCount is 5: the skip loop must stop at the end of the
        // file instead of counting rows that are not there.
        var sut = new CsvExtractor<PersonRecord>
        (
            Reader("FirstName,LastName,Age\nAnn,Lee,1\n"),
            new CsvExtractorOptions<PersonRecord> { SkipItemCount = 5 }
        );
        var progress = new SyncProgress<CsvExtractorProgress>();

        await DrainAsync(sut, progress);

        Assert.Equal(1, progress.LastValue!.CurrentSkippedItemCount);
    }



    [Fact]
    public async Task ExtractAsync_when_the_record_constructor_throws_reports_no_column()
    {
        // The constructor runs before any field is read, so CsvHelper's CurrentIndex is still -1:
        // the info must report column -1 with no name or value instead of indexing the row at -1.
        var reported = new List<CsvReadingExceptionInfo>();
        var sut = new CsvExtractor<ThrowingConstructorRecord>(Reader("Name\nAnn\n"))
        {
            ErrorPolicy = _ => ItemErrorAction.Skip,
            ReadingExceptionOccurred = reported.Add,
        };

        await foreach (var _ in sut.ExtractAsync())
        {
        }

        var info = Assert.Single(reported);
        Assert.Equal
        (
            (-1, (string?)null, (string?)null),
            (info.ColumnNumber, info.ColumnName, info.ColumnValue)
        );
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



    [Fact]
    public async Task ExtractAsync_when_the_BadDataFound_callback_throws_twice_in_one_row_rethrows_the_first()
    {
        var calls = 0;
        var sut = new CsvExtractor<PersonRecord>(Reader("FirstName,LastName,Age\nAl\"ice,Sm\"ith,30\n"))
        {
            BadDataFound = _ => throw new InvalidOperationException(++calls == 1 ? "first" : "second"),
        };

        var ex = await Assert.ThrowsAsync<InvalidOperationException>(() => DrainAsync(sut));

        Assert.Equal(("first", 2), (ex.Message, calls));
    }



    [Fact]
    public async Task ExtractAsync_when_the_BadDataFound_callback_throws_on_the_header_rethrows_before_header_validation()
    {
        // The bad quote leaves the header as First"Name, so header validation would fail next; the
        // callback's exception must surface instead of a HeaderValidationException.
        var sut = new CsvExtractor<PersonRecord>(Reader("First\"Name,LastName,Age\nAnn,Lee,1\n"))
        {
            BadDataFound = _ => throw new InvalidOperationException("header"),
        };

        var ex = await Assert.ThrowsAsync<InvalidOperationException>(() => DrainAsync(sut));

        Assert.Equal("header", ex.Message);
    }



    [Theory]
    [InlineData(0)]
    [InlineData(1)]
    [InlineData(2)]
    public void A_reading_exception_without_a_context_reports_no_line_and_no_column(int constructor)
    {
        var exception = constructor switch
        {
            0 => new ContextlessCsvHelperException(),
            1 => new ContextlessCsvHelperException("no context"),
            _ => new ContextlessCsvHelperException("no context", new InvalidOperationException("inner")),
        };

        var info = CsvHelperRecordReader.ToCsvReadingExceptionInfo
        (
            exception.Context,
            0,
            CsvParserErrors.FromRead(exception, 0)
        );

        Assert.Equal
        (
            (-1, -1, (string?)null, (string?)null),
            (info.LineNumber, info.ColumnNumber, info.ColumnName, info.ColumnValue)
        );
    }



    // CsvHelperException's message-only constructor is protected; this leaves Context null, which
    // CsvHelper itself never does but CsvHelperRecordReader.ToCsvReadingExceptionInfo guards against.
    [SuppressMessage("Design", "RCS1194:Implement exception constructors", Justification = "A test double with one shape: it exists only to throw a CsvHelperException whose Context is null.")]
    private sealed class ContextlessCsvHelperException : CsvHelper.CsvHelperException
    {
        public ContextlessCsvHelperException()
            : base("no context")
        {
        }



        public ContextlessCsvHelperException(string message)
            : base(message)
        {
        }



        public ContextlessCsvHelperException(string message, Exception innerException)
            : base(message, innerException)
        {
        }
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



    [ExcludeFromCodeCoverage]
    private sealed class ThrowingConstructorRecord
    {
        public ThrowingConstructorRecord()
        {
            throw new InvalidOperationException("constructor failure");
        }



        public string Name { get; set; } = string.Empty;
    }
}
