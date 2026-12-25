using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.IO;
using System.Text;
using System.Threading.Tasks;
using Wolfgang.Etl.Csv.Tests.Unit.TestModels;
using Wolfgang.Etl.TestKit;
using Wolfgang.Etl.TestKit.Xunit;
using Xunit;

namespace Wolfgang.Etl.Csv.Tests.Unit;

/// <summary>
/// Pins <see cref="CsvLoaderProgress.CurrentLineNumber"/> to its documented meaning: the 1-based
/// physical line most recently written, or 0 before any line is written (#814).
/// </summary>
public class CsvLoaderLineNumberTests
{
    private static readonly UTF8Encoding Utf8NoBom = new(encoderShouldEmitUTF8Identifier: false);



    private static readonly PersonRecord[] People =
    {
        new() { FirstName = "Alice", LastName = "Smith", Age = 30 },
        new() { FirstName = "Bob", LastName = "Jones", Age = 25 },
        new() { FirstName = "Carol", LastName = "White", Age = 35 },
    };



    [Fact]
    public async Task LoadAsync_reports_the_last_written_line_number()
    {
        var reported = await LoadAndReportAsync(People, hasHeader: true);

        // One header line plus three records.
        Assert.Equal(4, reported);
    }



    [Fact]
    public async Task LoadAsync_when_only_the_header_is_written_reports_line_one()
    {
        var reported = await LoadAndReportAsync(Array.Empty<PersonRecord>(), hasHeader: true);

        Assert.Equal(1, reported);
    }



    [Fact]
    public async Task LoadAsync_when_nothing_is_written_reports_zero()
    {
        var reported = await LoadAndReportAsync(Array.Empty<PersonRecord>(), hasHeader: false);

        Assert.Equal(0, reported);
    }



    [Fact]
    public async Task Without_a_header_the_first_record_is_line_one()
    {
        var reported = await LoadAndReportAsync(new[] { People[0] }, hasHeader: false);

        Assert.Equal(1, reported);
    }



    [Fact]
    public async Task A_line_break_inside_a_field_moves_the_line_number_on()
    {
        // Header (line 1), then "Al\nice" spans lines 2-3, "Bob" line 4, "Ca\r\nrol\rine" lines 5-7.
        var items = new[]
        {
            new PersonRecord { FirstName = "Al\nice", LastName = "Smith", Age = 30 },
            new PersonRecord { FirstName = "Bob", LastName = "Jones", Age = 25 },
            new PersonRecord { FirstName = "Ca\r\nrol", LastName = "Wh\rite", Age = 35 },
        };

        var (reported, output) = await LoadAndCaptureAsync(items, hasHeader: true);

        Assert.Equal(7, reported);
        Assert.Equal
        (
            CountPhysicalLines(output),
            reported
        );
    }



    [Fact]
    public async Task A_line_break_in_a_header_name_counts_too()
    {
        using var stream = new MemoryStream();
        using var writer = new StreamWriter(stream, Utf8NoBom, 1024, leaveOpen: true);
        var timer = new ManualProgressTimerCore();
        var sut = new CsvLoader<LineBreakHeaderRecord>(writer, new CsvLoaderOptions<LineBreakHeaderRecord>());
        sut.WithManualProgressTimer(timer);
        var progress = new SyncProgress<CsvLoaderProgress>();

        await sut.LoadAsync(ThenTick(new[] { new LineBreakHeaderRecord { Value = "x" } }, timer), progress);

        // "Two\nLines" header spans lines 1-2; the record is line 3.
        Assert.Equal(3, progress.LastValue!.CurrentLineNumber);
    }



    [Fact]
    public async Task A_caller_ShouldQuote_still_decides_and_the_lines_are_still_counted()
    {
        using var stream = new MemoryStream();
        using var writer = new StreamWriter(stream, Utf8NoBom, 1024, leaveOpen: true);
        var timer = new ManualProgressTimerCore();
        var asked = new List<string?>();
        var sut = new CsvLoader<PersonRecord>
        (
            writer,
            new CsvLoaderOptions<PersonRecord>
            {
                ShouldQuote = context =>
                {
                    asked.Add(context.Field);
                    return true;
                },
            }
        );
        sut.WithManualProgressTimer(timer);
        var progress = new SyncProgress<CsvLoaderProgress>();

        await sut.LoadAsync(ThenTick(new[] { new PersonRecord { FirstName = "A\nB", LastName = "C", Age = 1 } }, timer), progress);
        await writer.FlushAsync();

        Assert.Equal(3, progress.LastValue!.CurrentLineNumber);
        Assert.Contains("A\nB", asked);
        Assert.StartsWith("\"FirstName\"", Utf8NoBom.GetString(stream.ToArray()));
    }



    [Theory]
    [InlineData(null, 0)]
    [InlineData("", 0)]
    [InlineData("plain", 0)]
    [InlineData("a\nb", 1)]
    [InlineData("a\rb", 1)]
    [InlineData("a\r\nb", 1)]
    [InlineData("\r\n\r\n", 2)]
    [InlineData("\n\r", 2)]
    [InlineData("a\r", 1)]
    public void CountLineBreaks_counts_each_line_ending_once(string? field, int expected)
    {
        Assert.Equal(expected, CsvLoader<PersonRecord>.CountLineBreaks(field));
    }



    private static int CountPhysicalLines(string text)
    {
        // Every line, including the last, ends with the loader's "\r\n" NewLine.
        return CsvLoader<PersonRecord>.CountLineBreaks(text);
    }



    private static async Task<(int Reported, string Output)> LoadAndCaptureAsync(IEnumerable<PersonRecord> items, bool hasHeader)
    {
        using var stream = new MemoryStream();
        using var writer = new StreamWriter(stream, Utf8NoBom, 1024, leaveOpen: true);
        var timer = new ManualProgressTimerCore();
        var sut = new CsvLoader<PersonRecord>
        (
            writer,
            new CsvLoaderOptions<PersonRecord> { HasHeaderRecord = hasHeader }
        );
        sut.WithManualProgressTimer(timer);
        var progress = new SyncProgress<CsvLoaderProgress>();

        await sut.LoadAsync(ThenTick(items, timer), progress);
        await writer.FlushAsync();

        return (progress.LastValue!.CurrentLineNumber, Utf8NoBom.GetString(stream.ToArray()));
    }



    private static async Task<int> LoadAndReportAsync(IEnumerable<PersonRecord> items, bool hasHeader)
    {
        using var stream = new MemoryStream();
        using var writer = new StreamWriter(stream, Utf8NoBom, 1024, leaveOpen: true);
        var timer = new ManualProgressTimerCore();
        var sut = new CsvLoader<PersonRecord>
        (
            writer,
            new CsvLoaderOptions<PersonRecord> { HasHeaderRecord = hasHeader }
        );
        sut.WithManualProgressTimer(timer);
        var progress = new SyncProgress<CsvLoaderProgress>();

        // The loader stops the timer when the load ends, so tick it from the source once the
        // loop has written every record and asks for the next one.
        await sut.LoadAsync(ThenTick(items, timer), progress);

        return progress.LastValue!.CurrentLineNumber;
    }



    private static async IAsyncEnumerable<PersonRecord> ThenTick(IEnumerable<PersonRecord> items, ManualProgressTimerCore timer)
    {
        foreach (var item in items)
        {
            yield return item;
        }

        await Task.Yield();
        timer.Tick();
    }



    private static async IAsyncEnumerable<LineBreakHeaderRecord> ThenTick(IEnumerable<LineBreakHeaderRecord> items, ManualProgressTimerCore timer)
    {
        foreach (var item in items)
        {
            yield return item;
        }

        await Task.Yield();
        timer.Tick();
    }



    [ExcludeFromCodeCoverage]
    public record LineBreakHeaderRecord
    {
        [CsvColumn("Two\nLines")]
        public string Value { get; init; } = string.Empty;
    }
}
