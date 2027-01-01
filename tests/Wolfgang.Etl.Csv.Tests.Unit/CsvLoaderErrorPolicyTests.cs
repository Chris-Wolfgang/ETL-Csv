using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Wolfgang.Etl.Abstractions;
using Wolfgang.Etl.Csv.Binding;
using Wolfgang.Etl.Csv.Engine;
using Wolfgang.Etl.Csv.Tests.Unit.TestModels;
using Wolfgang.Etl.TestKit;
using Xunit;

namespace Wolfgang.Etl.Csv.Tests.Unit;

/// <summary>
/// Pins how <see cref="CsvLoader{TRecord}"/> applies the inherited <c>ErrorPolicy</c> to a record that
/// cannot be written (#938): each row is formatted into a buffer first, so a skipped record leaves
/// nothing in the output, while the default policy, a record type without a column layout and destination
/// failures abort.
/// </summary>
public class CsvLoaderErrorPolicyTests
{
    private const string Header = "Id,Name,Tail\r\n";

    private static readonly UTF8Encoding Utf8NoBom = new(encoderShouldEmitUTF8Identifier: false);



    [Fact]
    public async Task A_Skip_policy_drops_a_record_that_fails_to_write_and_leaves_no_partial_row()
    {
        var run = await LoadAsync
        (
            new CsvLoaderOptions<FragileRecord> { ErrorPolicy = _ => ItemErrorAction.Skip },
            Good(1),
            Bad(2),
            Good(3)
        );

        Assert.Equal
        (
            (Header + "1,a1,t\r\n3,a3,t\r\n", 2, 1, 0),
            (run.Output, run.Sut.CurrentItemCount, run.Sut.CurrentErrorItemCount, run.Sut.CurrentSkippedItemCount)
        );
    }



    [Fact]
    public async Task The_default_policy_aborts_with_the_write_failure_and_drops_the_partial_row()
    {
        var run = await LoadAsync(new CsvLoaderOptions<FragileRecord>(), Good(1), Bad(2), Good(3));

        var error = Assert.IsType<CsvDataException>(run.Error);
        Assert.Equal
        (
            (CsvDataErrorKind.Write, "A record could not be written: bad 2 (line 3, column 3)", 3, 3, (string?)"bad 2"),
            (error.Kind, error.Message, error.LineNumber, error.ColumnNumber, error.InnerException?.Message)
        );

        // The fields formatted before the failure are withdrawn, so disposing the writer leaves only the
        // rows that were written whole (#990).
        Assert.Equal
        (
            (Header + "1,a1,t\r\n", 1, 0),
            (run.Output, run.Sut.CurrentItemCount, run.Sut.CurrentErrorItemCount)
        );
    }



    [Fact]
    public async Task An_Abort_policy_aborts_with_the_exception_it_was_shown()
    {
        var seen = new List<ItemErrorContext>();
        var run = await LoadAsync
        (
            new CsvLoaderOptions<FragileRecord>
            {
                ErrorPolicy = context =>
                {
                    seen.Add(context);
                    return ItemErrorAction.Abort;
                },
            },
            Bad(1),
            Good(2)
        );

        Assert.Same
        (
            Assert.Single(seen).Exception,
            run.Error
        );
        Assert.Equal(0, run.Sut.CurrentErrorItemCount);
    }



    [Fact]
    public async Task The_policy_sees_the_write_failure_and_the_record_position_in_the_input()
    {
        var seen = new List<ItemErrorContext>();
        var run = await LoadAsync
        (
            new CsvLoaderOptions<FragileRecord>
            {
                SkipItemCount = 1,
                ErrorPolicy = RecordAndSkip(seen),
            },
            Good(1),
            Good(2),
            Bad(3),
            Good(4),
            Bad(5)
        );

        // Positions count every record pulled from the input, the one in the skip window included. Each
        // failure's line is the output line its row would have started on: the header is line 1, record 2
        // line 2, failed record 3 would have been line 3, record 4 is line 3, failed record 5 line 4.
        Assert.Equal
        (
            new[]
            {
                (3L, CsvDataErrorKind.Write, 3, (string?)"bad 3", false),
                (5L, CsvDataErrorKind.Write, 4, (string?)"bad 5", false),
            },
            seen.Select
            (
                context =>
                {
                    var error = Assert.IsType<CsvDataException>(context.Exception);
                    return (context.ItemNumber, error.Kind, error.LineNumber, error.InnerException?.Message, context.RawContent is not null);
                }
            )
        );
        Assert.Equal(Header + "2,a2,t\r\n4,a4,t\r\n", run.Output);
    }



    [Fact]
    public async Task A_failure_after_a_skipped_record_reports_the_line_of_the_rows_actually_written()
    {
        var calls = 0;
        var run = await LoadAsync
        (
            new CsvLoaderOptions<FragileRecord>
            {
                ErrorPolicy = _ => ++calls == 1 ? ItemErrorAction.Skip : ItemErrorAction.Abort,
            },
            Good(1),
            Bad(2),
            Good(3),
            Bad(4)
        );

        var error = Assert.IsType<CsvDataException>(run.Error);
        Assert.Equal
        (
            (4, 2, 1),
            (error.LineNumber, run.Sut.CurrentItemCount, run.Sut.CurrentErrorItemCount)
        );
    }



    [Fact]
    public async Task A_skipped_record_with_a_line_break_in_a_field_does_not_move_the_line_number()
    {
        var timer = new ManualProgressTimerCore();
        var progress = new SyncProgress<CsvLoaderProgress>();

        var run = await LoadAsync
        (
            new CsvLoaderOptions<FragileRecord> { ErrorPolicy = _ => ItemErrorAction.Skip },
            sut => sut.WithManualProgressTimer(timer),
            progress,
            ThenTick(new[] { new FragileRecord { Id = 1, Name = "!x\ny" }, Good(2) }, timer)
        );

        Assert.Equal
        (
            (Header + "2,a2,t\r\n", 2),
            (run.Output, progress.LastValue!.CurrentLineNumber)
        );
    }



    [Fact]
    public async Task The_progress_report_counts_the_records_the_policy_skipped()
    {
        var timer = new ManualProgressTimerCore();
        var progress = new SyncProgress<CsvLoaderProgress>();

        await LoadAsync
        (
            new CsvLoaderOptions<FragileRecord> { ErrorPolicy = _ => ItemErrorAction.Skip },
            sut => sut.WithManualProgressTimer(timer),
            progress,
            ThenTick(new[] { Bad(1), Good(2), Bad(3), Good(4) }, timer)
        );

        var report = progress.LastValue!;
        Assert.Equal
        (
            (2, 2, 0, 0, 3),
            (report.CurrentItemCount, report.CurrentErrorItemCount, report.CurrentSkippedItemCount, report.CurrentInvalidItemCount, report.CurrentLineNumber)
        );
    }



    [Fact]
    public void A_progress_report_built_without_an_error_count_reports_zero()
    {
        var report = new CsvLoaderProgress(1, 2, 3, 4);

        Assert.Equal
        (
            (1, 2, 3, 4, 0),
            (report.CurrentItemCount, report.CurrentSkippedItemCount, report.CurrentLineNumber, report.CurrentInvalidItemCount, report.CurrentErrorItemCount)
        );
    }



    [Fact]
    public async Task A_dry_run_formats_nothing_so_a_record_that_would_fail_is_counted_as_loaded()
    {
        var seen = new List<ItemErrorContext>();
        var run = await LoadAsync
        (
            new CsvLoaderOptions<FragileRecord>
            {
                IsDryRun = true,
                ErrorPolicy = RecordAndSkip(seen),
            },
            Good(1),
            Bad(2)
        );

        Assert.Equal
        (
            (string.Empty, 2, 0, 0),
            (run.Output, run.Sut.CurrentItemCount, run.Sut.CurrentErrorItemCount, seen.Count)
        );
    }



    [Fact]
    public async Task A_skipped_record_counts_toward_neither_the_skip_window_nor_the_maximum()
    {
        var pulled = 0;
        var items = new[] { Good(1), Good(2), Bad(3), Good(4), Good(5) };

        var run = await LoadAsync
        (
            new CsvLoaderOptions<FragileRecord>
            {
                SkipItemCount = 1,
                MaximumItemCount = 2,
                ErrorPolicy = _ => ItemErrorAction.Skip,
            },
            configure: null,
            progress: null,
            items.ToAsyncEnumerable().Select
            (
                item =>
                {
                    pulled++;
                    return item;
                }
            )
        );

        Assert.Equal
        (
            (Header + "2,a2,t\r\n4,a4,t\r\n", 2, 1, 1, 4),
            (run.Output, run.Sut.CurrentItemCount, run.Sut.CurrentSkippedItemCount, run.Sut.CurrentErrorItemCount, pulled)
        );
    }



    [Fact]
    public async Task A_reused_loader_numbers_the_failed_records_from_one_again()
    {
        var seen = new List<ItemErrorContext>();
        using var stream = new MemoryStream();
        using var writer = new StreamWriter(stream, Utf8NoBom, 1024, leaveOpen: true);
        var sut = new CsvLoader<FragileRecord>
        (
            writer,
            new CsvLoaderOptions<FragileRecord>
            {
                HasHeaderRecord = false,
                ErrorPolicy = RecordAndSkip(seen),
            }
        );

        await sut.LoadAsync(new[] { Good(1), Bad(2) }.ToAsyncEnumerable());
        await sut.LoadAsync(new[] { Good(1), Bad(2) }.ToAsyncEnumerable());

        Assert.Equal
        (
            new[] { 2L, 2L },
            seen.Select(context => context.ItemNumber)
        );
    }



    [Fact]
    public async Task A_row_longer_than_the_reused_copy_buffer_is_written_whole()
    {
        var longName = new string('x', 2000);
        var middle = new string('y', 400);

        var run = await LoadAsync
        (
            new CsvLoaderOptions<FragileRecord> { HasHeaderRecord = false },
            new FragileRecord { Id = 1, Name = middle },
            new FragileRecord { Id = 2, Name = longName },
            Good(3)
        );

        Assert.Equal
        (
            "1," + middle + ",t\r\n2," + longName + ",t\r\n3,a3,t\r\n",
            run.Output
        );
    }



    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public async Task A_record_type_without_a_column_layout_aborts_without_consulting_the_policy(bool hasHeaderRecord)
    {
        // A setup error (#932), not a record that cannot be written: raised at the header, or at the first
        // record before any of its fields, so nothing is written and nothing is counted.
        var seen = new List<ItemErrorContext>();
        using var stream = new MemoryStream();
        using (var writer = new StreamWriter(stream, Utf8NoBom, 1024, leaveOpen: true))
        {
            var sut = new CsvLoader<Cells>
            (
                writer,
                new CsvLoaderOptions<Cells>
                {
                    HasHeaderRecord = hasHeaderRecord,
                    ErrorPolicy = RecordAndSkip(seen),
                }
            );

            var exception = await Assert.ThrowsAsync<InvalidOperationException>
            (
                () => sut.LoadAsync(new[] { new Cells { "a" }, new Cells { "b" } }.ToAsyncEnumerable())
            );

            Assert.Equal
            (
                ("The type Cells cannot be mapped to columns because it implements IEnumerable.", 0, 0, 0),
                (exception.Message, seen.Count, sut.CurrentItemCount, sut.CurrentErrorItemCount)
            );
        }

        Assert.Empty(stream.ToArray());
    }



    [Fact]
    public async Task A_destination_failure_is_not_routed_through_the_policy()
    {
        var seen = new List<ItemErrorContext>();

        // A fixed-size stream cannot grow, so the destination fails when the rows are flushed to it.
        using var stream = new MemoryStream(new byte[4], writable: true);
        using var writer = new StreamWriter(stream, Utf8NoBom, 1024, leaveOpen: true);
        var sut = new CsvLoader<FragileRecord>
        (
            writer,
            new CsvLoaderOptions<FragileRecord> { ErrorPolicy = RecordAndSkip(seen) }
        );

        _ = await Assert.ThrowsAsync<NotSupportedException>(() => sut.LoadAsync(new[] { Good(1) }.ToAsyncEnumerable()));

        Assert.Equal
        (
            (0, 0),
            (seen.Count, sut.CurrentErrorItemCount)
        );
    }



    [Fact]
    public async Task A_policy_skipped_record_written_as_its_runtime_type_leaves_no_partial_row()
    {
        var discriminator = new CsvDiscriminatorBuilder<FragileRecord>("Id")
            .Map<FragileRecord>("1")
            .Build();

        var run = await LoadAsync
        (
            new CsvLoaderOptions<FragileRecord>
            {
                Discriminator = discriminator,
                ErrorPolicy = _ => ItemErrorAction.Skip,
            },
            Good(1),
            Bad(2),
            Good(3)
        );

        Assert.Equal
        (
            ("1,a1,t\r\n3,a3,t\r\n", 1),
            (run.Output, run.Sut.CurrentErrorItemCount)
        );
    }



    [Fact]
    public async Task An_aborted_load_leaves_what_it_wrote_flushed_to_the_stream()
    {
        using var stream = new MemoryStream();
        using var writer = new StreamWriter(stream, Utf8NoBom, 1024, leaveOpen: true);
        var sut = new CsvLoader<FragileRecord>(writer, new CsvLoaderOptions<FragileRecord>());

        _ = await Assert.ThrowsAsync<CsvDataException>(() => sut.LoadAsync(new[] { Good(1), Bad(2) }.ToAsyncEnumerable()));

        // Read before the StreamWriter is disposed: the loader itself flushed it, without the failed
        // record's partial row (#990).
        Assert.Equal
        (
            Header + "1,a1,t\r\n",
            Utf8NoBom.GetString(stream.ToArray())
        );
    }



    [Fact]
    public async Task An_aborted_load_leaves_no_partial_row_in_a_caller_owned_writer()
    {
        // The record's second member throws while its row is being formatted, after the first member has
        // been written into the row buffer (#990).
        using var stream = new MemoryStream();
        using var writer = new StreamWriter(stream, Utf8NoBom, 1024, leaveOpen: true);
        var sut = new CsvLoader<SecondColumnRecord>(writer, new CsvLoaderOptions<SecondColumnRecord>());

        var exception = await Assert.ThrowsAsync<CsvDataException>
        (
            () => sut.LoadAsync
            (
                new[]
                {
                    new SecondColumnRecord { A = "a1", B = "b" },
                    new SecondColumnRecord { A = "a2", B = "!" },
                    new SecondColumnRecord { A = "a3", B = "b" },
                }.ToAsyncEnumerable()
            )
        );

        Assert.Equal
        (
            (CsvDataErrorKind.Write, 3, 2, "A,B\r\na1,b\r\n", 1),
            (exception.Kind, exception.LineNumber, exception.ColumnNumber, Utf8NoBom.GetString(stream.ToArray()), sut.CurrentItemCount)
        );
    }



    [Fact]
    public async Task The_engine_writer_flushes_the_fields_of_an_unfinished_row_to_the_destination()
    {
        using var stream = new MemoryStream();
        using var destination = new StreamWriter(stream, Utf8NoBom, 1024, leaveOpen: true);
        var settings = new CsvWriteSettings
        (
            CultureInfo.InvariantCulture,
            Delimiter: ",",
            Escape: '"',
            Encoding: Utf8NoBom,
            NewLine: "\r\n",
            Quote: '"',
            TrimOptions: CsvTrimOptions.None,
            ShouldQuote: (_, _) => false
        );

        await using var sut = new CsvHelperRecordWriter<FragileRecord>(destination, settings, leaveOpen: true, () => 1);
        sut.RegisterBindings(CsvRecordBindings.For(typeof(FragileRecord), columnMaps: null), Array.Empty<KeyValuePair<Type, CsvRecordBinding?>>());
        sut.WriteRecord(Good(1));
        await sut.NextRecordAsync();
        sut.WriteRecord(Good(2));
        await sut.FlushAsync();

        // Read before the StreamWriter is disposed: FlushAsync flushed it.
        Assert.Equal
        (
            "1,a1,t\r\n2,a2,t",
            Utf8NoBom.GetString(stream.ToArray())
        );
    }



    // A policy that records every failure it is shown and skips it.
    private static Func<ItemErrorContext, ItemErrorAction> RecordAndSkip(List<ItemErrorContext> seen) =>
        context =>
        {
            seen.Add(context);
            return ItemErrorAction.Skip;
        };



    private static FragileRecord Good(int id) => new() { Id = id, Name = "a" + id };



    private static FragileRecord Bad(int id) => new() { Id = id, Name = "!a" + id };



    private static Task<Run> LoadAsync(CsvLoaderOptions<FragileRecord> options, params FragileRecord[] items) =>
        LoadAsync(options, configure: null, progress: null, items.ToAsyncEnumerable());



    private static async Task<Run> LoadAsync
    (
        CsvLoaderOptions<FragileRecord> options,
        Action<CsvLoader<FragileRecord>>? configure,
        IProgress<CsvLoaderProgress>? progress,
        IAsyncEnumerable<FragileRecord> items
    )
    {
        using var stream = new MemoryStream();
        CsvLoader<FragileRecord> sut;
        Exception? error;
        using (var writer = new StreamWriter(stream, Utf8NoBom, 1024, leaveOpen: true))
        {
            sut = new CsvLoader<FragileRecord>(writer, options);
            configure?.Invoke(sut);

            error = progress is null
                ? await Record.ExceptionAsync(() => sut.LoadAsync(items))
                : await Record.ExceptionAsync(() => sut.LoadAsync(items, progress));
        }

        return new Run(sut, Utf8NoBom.GetString(stream.ToArray()), error);
    }



    private static async IAsyncEnumerable<FragileRecord> ThenTick(IEnumerable<FragileRecord> items, ManualProgressTimerCore timer)
    {
        foreach (var item in items)
        {
            yield return item;
        }

        await Task.Yield();
        timer.Tick();
    }



    [ExcludeFromCodeCoverage]
    private sealed record Run(CsvLoader<FragileRecord> Sut, string Output, Exception? Error);



    /// <summary>
    /// A record whose <see cref="Tail"/> column throws while it is written when <see cref="Name"/>
    /// starts with <c>!</c>, after <see cref="Id"/> and <see cref="Name"/> have already been formatted.
    /// </summary>
    [ExcludeFromCodeCoverage]
    public sealed record FragileRecord
    {
        public int Id { get; init; }

        public string Name { get; init; } = string.Empty;

        public string Tail => Name.StartsWith("!", StringComparison.Ordinal)
            ? throw new InvalidOperationException("bad " + Id)
            : "t";
    }



    /// <summary>
    /// A record whose second column, <see cref="B"/>, throws while it is written when its value is <c>!</c>,
    /// after <see cref="A"/> has already been formatted.
    /// </summary>
    [ExcludeFromCodeCoverage]
    public sealed record SecondColumnRecord
    {
        private readonly string _b = string.Empty;

        public string A { get; init; } = string.Empty;

        public string B
        {
            get => string.Equals(_b, "!", StringComparison.Ordinal) ? throw new InvalidOperationException("bad B") : _b;
            init => _b = value;
        }
    }



    /// <summary>A collection record type, which the loader cannot lay out as columns.</summary>
    [ExcludeFromCodeCoverage]
    public sealed class Cells : List<string>
    {
    }
}
