using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Threading.Tasks;
using Wolfgang.Etl.Csv.Tests.Unit.TestModels;
using Xunit;

// These files still configure via the deprecated property setters in places where the value is
// applied after construction, so it cannot travel through the options constructor without
// restructuring the test. They keep exercising the setter path until the setters are removed.
#pragma warning disable CS0618

namespace Wolfgang.Etl.Csv.Tests.Unit;

public class CsvExtractorValidationTests
{
    private const string Csv =
        "OrderNumber,Quantity,Notes\n" +
        "A1,5,ok\n" +
        "A2,0,bad\n" +   // Quantity 0 -> invalid
        "A3,3,fine\n";



    private static CsvExtractor<Order> CreateExtractor(string csv)
    {
        var stream = new MemoryStream(Encoding.UTF8.GetBytes(csv));
        return new CsvExtractor<Order>(new StreamReader(stream, Encoding.UTF8))
        {
            Validators = new[] { CsvValidator.GreaterThan<Order>(o => o.Quantity, 0, "Quantity") },
        };
    }



    private static async Task<List<Order>> ReadAllAsync(CsvExtractor<Order> sut, IProgress<CsvExtractorProgress>? progress = null)
    {
        var list = new List<Order>();
        var stream = progress is null ? sut.ExtractAsync() : sut.ExtractAsync(progress);
        await foreach (var item in stream)
        {
            list.Add(item);
        }

        return list;
    }



    [Fact]
    public async Task ExtractAsync_with_no_validators_yields_every_record()
    {
        var stream = new MemoryStream(Encoding.UTF8.GetBytes(Csv));
        var sut = new CsvExtractor<Order>(new StreamReader(stream, Encoding.UTF8));

        var rows = await ReadAllAsync(sut);

        Assert.Equal(3, rows.Count);
    }



    // The prior "tolerates a validator that returns null failures" test is gone: the
    // CsvValidationResult ctors (both the recommended two-arg pair and the legacy positional
    // one, now marked [Obsolete]) all throw on null / empty / mismatched failures at
    // construction. A validator returning `new CsvValidationResult(false, null!)` throws
    // inside the validator delegate before the extractor sees a result. See
    // CsvValidatorTests for the ctor-guard tests.



    [Fact]
    public async Task ExtractAsync_when_the_extractor_is_reused_restarts_the_line_and_invalid_counts()
    {
        using var stream = new MemoryStream(Encoding.UTF8.GetBytes(Csv));
        using var reader = new StreamReader(stream, Encoding.UTF8, detectEncodingFromByteOrderMarks: true, bufferSize: 1024, leaveOpen: true);
        var sut = new CsvExtractor<Order>(reader)
        {
            LeaveOpen = true,
            OnValidationFailure = CsvValidationFailureAction.Skip,
            Validators = new[] { CsvValidator.GreaterThan<Order>(o => o.Quantity, 0, "Quantity") },
        };

        var first = new SyncProgress<CsvExtractorProgress>();
        await ReadAllAsync(sut, first);

        stream.Position = 0;
        reader.DiscardBufferedData();

        var second = new SyncProgress<CsvExtractorProgress>();
        await ReadAllAsync(sut, second);

        Assert.Equal(1, second.LastValue!.CurrentInvalidItemCount);
        Assert.Equal
        (
            first.LastValue!.CurrentLineNumber,
            second.LastValue.CurrentLineNumber
        );
    }



    [Fact]
    public async Task ExtractAsync_when_OnValidationFailure_is_Skip_drops_invalid_records()
    {
        CsvInvalidRecord<Order>? captured = null;
        var sut = CreateExtractor(Csv);
        sut.OnValidationFailure = CsvValidationFailureAction.Skip;
        sut.InvalidRecordHandler = invalid => captured = invalid;

        var progress = new SyncProgress<CsvExtractorProgress>();
        var rows = await ReadAllAsync(sut, progress);

        Assert.Equal(new[] { "A1", "A3" }, rows.ConvertAll(o => o.OrderNumber));
        Assert.Equal(1, progress.LastValue!.CurrentInvalidItemCount);
        Assert.NotNull(captured);
        Assert.Equal("A2", captured.Record.OrderNumber);
        Assert.Contains("Quantity", Assert.Single(captured.Failures));
    }



    [Fact]
    public async Task ExtractAsync_when_OnValidationFailure_is_Continue_yields_invalid_records_but_still_counts_them()
    {
        var handlerCalls = 0;
        var sut = CreateExtractor(Csv);
        sut.OnValidationFailure = CsvValidationFailureAction.Continue;
        sut.InvalidRecordHandler = _ => handlerCalls++;

        var progress = new SyncProgress<CsvExtractorProgress>();
        var rows = await ReadAllAsync(sut, progress);

        Assert.Equal(3, rows.Count);
        Assert.Equal(1, handlerCalls);
        Assert.Equal(1, progress.LastValue!.CurrentInvalidItemCount);
    }



    [Fact]
    public async Task ExtractAsync_when_OnValidationFailure_is_Stop_throws_after_invoking_the_handler()
    {
        var handlerCalls = 0;
        var sut = CreateExtractor(Csv);          // Stop is the default
        sut.InvalidRecordHandler = _ => handlerCalls++;

        var ex = await Assert.ThrowsAsync<CsvValidationException>(async () => await ReadAllAsync(sut));

        Assert.Equal(1, handlerCalls);
        Assert.Contains("Quantity", Assert.Single(ex.Failures));
    }



    [Fact]
    public async Task ExtractAsync_aggregates_failures_from_every_validator()
    {
        CsvInvalidRecord<Order>? captured = null;
        var stream = new MemoryStream(Encoding.UTF8.GetBytes("OrderNumber,Quantity,Notes\n,0,toolong\n"));
        var sut = new CsvExtractor<Order>(new StreamReader(stream, Encoding.UTF8))
        {
            OnValidationFailure = CsvValidationFailureAction.Skip,
            Validators = new[]
            {
                CsvValidator.NotNullOrEmpty<Order>(o => o.OrderNumber, "OrderNumber"),
                CsvValidator.GreaterThan<Order>(o => o.Quantity, 0, "Quantity"),
                CsvValidator.MaxLength<Order>(o => o.Notes, 3, "Notes"),
            },
            InvalidRecordHandler = invalid => captured = invalid,
        };

        var rows = await ReadAllAsync(sut);

        Assert.Empty(rows);
        Assert.NotNull(captured);
        Assert.Equal(3, captured.Failures.Count);
    }



    [Theory]
    [InlineData("OrderNumber,Quantity,Notes\nA1,5,ok\nA2,0,bad\n", 1, 3)]
    [InlineData("# export\n# 2026-12-31\nOrderNumber,Quantity,Notes\nA1,5,ok\nA2,0,bad\n", 3, 5)]
    [InlineData("OrderNumber,Quantity,Notes\nA1,5,ok\nA2,0,\"two\nlines\"\n", 1, 4)]
    public async Task An_invalid_record_carries_the_physical_line_it_ends_on_to_the_handler_and_the_exception
    (
        string csv,
        int initialRecordIndex,
        int expectedLine
    )
    {
        // Rows: a plain file; two preamble lines skipped by InitialRecordIndex (they still count);
        // a record whose quoted Notes field spans two physical lines (the record ends on the second).
        CsvInvalidRecord<Order>? captured = null;
        var sut = new CsvExtractor<Order>
        (
            new StreamReader(new MemoryStream(Encoding.UTF8.GetBytes(csv)), Encoding.UTF8),
            new CsvExtractorOptions<Order>
            {
                InitialRecordIndex = initialRecordIndex,
                Validators = new[] { CsvValidator.GreaterThan<Order>(o => o.Quantity, 0, "Quantity") },
                InvalidRecordHandler = invalid => captured = invalid,
            }
        );

        var ex = await Assert.ThrowsAsync<CsvValidationException>(async () => await ReadAllAsync(sut));

        Assert.Equal
        (
            (expectedLine, expectedLine),
            (captured!.LineNumber, ex.LineNumber)
        );
    }



    public record Order
    {
        public string OrderNumber { get; set; } = string.Empty;



        public int Quantity { get; set; }



        public string Notes { get; set; } = string.Empty;
    }
}
