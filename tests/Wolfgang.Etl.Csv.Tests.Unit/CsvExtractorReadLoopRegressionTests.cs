using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.IO;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using Wolfgang.Etl.Abstractions;
using Wolfgang.Etl.Csv.Tests.Unit.TestModels;
using Xunit;

// BadDataFound is the deprecated observation callback; these tests exercise its documented abort path.
#pragma warning disable CS0618

namespace Wolfgang.Etl.Csv.Tests.Unit;

// Regression tests for the thorough-review findings on the extractor read loop (#803, #804, #805).
public class CsvExtractorReadLoopRegressionTests
{
    private static StreamReader Reader(string csv) =>
        new(new MemoryStream(Encoding.UTF8.GetBytes(csv)), Encoding.UTF8);



    private static async Task<List<T>> DrainAsync<T>(CsvExtractor<T> sut, CancellationToken token = default)
        where T : notnull
    {
        var list = new List<T>();
        await foreach (var item in sut.ExtractAsync(token))
        {
            list.Add(item);
        }

        return list;
    }



    [Fact]
    public async Task Throwing_from_BadDataFound_under_a_Skip_policy_aborts_with_the_callers_exception()
    {
        // Row 2 fails type conversion (an ordinary error the Skip policy absorbs); row 3 has bad data and the
        // callback aborts.
        const string csv = "FirstName,LastName,Age\nBob,Ray,x\nAl\"ice,Smith,30\nCarol,Day,50\n";
        var sut = new CsvExtractor<PersonRecord>(Reader(csv))
        {
            ErrorPolicy = _ => ItemErrorAction.Skip,
            BadDataFound = _ => throw new InvalidDataException("abort"),
        };

        var ex = await Assert.ThrowsAsync<InvalidDataException>(() => DrainAsync(sut));

        Assert.Equal("abort", ex.Message);
        Assert.Equal(1, sut.CurrentErrorItemCount);
    }



    [Fact]
    public async Task Throwing_from_BadDataFound_under_the_default_policy_surfaces_the_callers_exception_unwrapped()
    {
        const string csv = "FirstName,LastName,Age\nAl\"ice,Smith,30\n";
        var sut = new CsvExtractor<PersonRecord>(Reader(csv))
        {
            BadDataFound = _ => throw new InvalidDataException("abort"),
        };

        await Assert.ThrowsAsync<InvalidDataException>(() => DrainAsync(sut));
    }



    [Fact]
    public async Task A_BadDataFound_callback_that_returns_normally_lets_extraction_continue()
    {
        const string csv = "FirstName,LastName,Age\nAl\"ice,Smith,30\nBob,Ray,40\n";
        var calls = 0;
        var sut = new CsvExtractor<PersonRecord>(Reader(csv))
        {
            BadDataFound = _ => calls++,
        };

        var rows = await DrainAsync(sut);

        Assert.Equal(2, rows.Count);
        Assert.Equal(1, calls);
    }



    [Fact]
    public async Task A_name_based_discriminator_column_missing_from_the_header_is_reported_as_not_found()
    {
        const string csv = "Kind,Account,Amount\nPMT,ACC1,100\n";
        var discriminator = new CsvDiscriminatorBuilder<CsvExtractorDiscriminatorTests.LedgerRow>("RecType")
            .Map<CsvExtractorDiscriminatorTests.PaymentRow>
            (
                "PMT",
                new[]
                {
                    new CsvColumnMap(nameof(CsvExtractorDiscriminatorTests.PaymentRow.Account)) { Name = "Account" },
                }
            )
            .OnUnknown(CsvDiscriminatorAction.Skip)
            .Build();
        var sut = new CsvExtractor<CsvExtractorDiscriminatorTests.LedgerRow>
        (
            Reader(csv),
            new CsvExtractorOptions<CsvExtractorDiscriminatorTests.LedgerRow> { Discriminator = discriminator }
        );

        var ex = await Assert.ThrowsAsync<InvalidOperationException>(() => DrainAsync(sut));

        Assert.Contains("'RecType'", ex.Message, StringComparison.Ordinal);
        Assert.Contains("not found in the header", ex.Message, StringComparison.Ordinal);
    }



    [Fact]
    public void A_discriminator_with_a_negative_ColumnIndex_is_rejected_by_the_options_constructor()
    {
        var options = new CsvExtractorOptions<CsvExtractorDiscriminatorTests.LedgerRow>
        {
            Discriminator = new CsvDiscriminator<CsvExtractorDiscriminatorTests.LedgerRow> { ColumnIndex = -1 },
            HasHeaderRecord = false,
        };

        var ex = Assert.Throws<ArgumentException>
        (
            () => new CsvExtractor<CsvExtractorDiscriminatorTests.LedgerRow>(Reader("PMT,ACC1\n"), options)
        );

        Assert.Equal("options", ex.ParamName);
        Assert.StartsWith
        (
            "A Discriminator that selects its column by ColumnIndex requires a non-negative ColumnIndex.",
            ex.Message,
            StringComparison.Ordinal
        );
    }



    [Fact]
    public async Task A_pre_cancelled_token_consumes_nothing_from_the_reader()
    {
        const string csv = "banner\nFirstName,LastName,Age\nAnn,Lee,1\nBob,Ray,2\n";
        var reader = Reader(csv);
        var sut = new CsvExtractor<PersonRecord>
        (
            reader,
            new CsvExtractorOptions<PersonRecord> { InitialRecordIndex = 2, SkipItemCount = 1 }
        );
        using var cts = new CancellationTokenSource();
        cts.Cancel();

        await Assert.ThrowsAnyAsync<OperationCanceledException>(() => DrainAsync(sut, cts.Token));

        Assert.Equal("banner", await reader.ReadLineAsync());
        Assert.Equal(0, sut.CurrentSkippedItemCount);
    }



    [Fact]
    public async Task Cancelling_inside_the_skip_window_stops_skipping()
    {
        var csv = new StringBuilder("FirstName,LastName,Age\n");
        for (var i = 0; i < 50; i++)
        {
            csv.Append("Ann,Lee,").Append(i).Append('\n');
        }

        using var cts = new CancellationTokenSource();
        var sut = new CsvExtractor<PersonRecord>
        (
            Reader(csv.ToString()),
            new CsvExtractorOptions<PersonRecord> { SkipItemCount = 40 },
            new CancelOnSkipLogger(cts, cancelAfter: 3)
        );

        await Assert.ThrowsAnyAsync<OperationCanceledException>(() => DrainAsync(sut, cts.Token));

        Assert.True(sut.CurrentSkippedItemCount < 40, $"skipped {sut.CurrentSkippedItemCount}");
    }



    // Cancels the token once the extractor has logged the given number of skipped items.
    private sealed class CancelOnSkipLogger : ILogger<CsvExtractor<PersonRecord>>
    {
        private readonly CancellationTokenSource _cts;
        private readonly int _cancelAfter;
        private int _skipped;



        public CancelOnSkipLogger(CancellationTokenSource cts, int cancelAfter)
        {
            _cts = cts;
            _cancelAfter = cancelAfter;
        }



        // Required by ILogger; the extractor never opens a scope.
        [ExcludeFromCodeCoverage]
        public IDisposable? BeginScope<TState>(TState state)
            where TState : notnull => null;



        public bool IsEnabled(LogLevel logLevel) => true;



        public void Log<TState>(LogLevel logLevel, EventId eventId, TState state, Exception? exception, Func<TState, Exception?, string> formatter)
        {
            if (eventId.Id == 2 && ++_skipped == _cancelAfter)
            {
                _cts.Cancel();
            }
        }
    }
}
