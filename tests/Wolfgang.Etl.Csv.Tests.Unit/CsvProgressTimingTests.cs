using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Threading.Tasks;
using Wolfgang.Etl.Csv.Tests.Unit.TestModels;
using Wolfgang.Etl.TestKit;
using Wolfgang.Etl.TestKit.Xunit;
using Xunit;

namespace Wolfgang.Etl.Csv.Tests.Unit;

/// <summary>
/// The extractor and loader progress reports carry the base class's <c>StartedAt</c> and
/// <c>Elapsed</c>, so a consumer's <c>ItemsPerSecond</c> / <c>EstimatedRemaining</c> are not stuck
/// at 0 / null for the whole run (#806).
/// </summary>
public class CsvProgressTimingTests
{
    private static readonly UTF8Encoding Utf8NoBom = new(encoderShouldEmitUTF8Identifier: false);



    [Fact]
    public async Task Extractor_progress_report_carries_StartedAt_and_Elapsed()
    {
        using var reader = new StreamReader
        (
            new MemoryStream(Utf8NoBom.GetBytes("FirstName,LastName,Age\r\nAlice,Smith,30\r\nBob,Jones,25\r\n")),
            Utf8NoBom
        );
        var timer = new ManualProgressTimerCore();
        var sut = new CsvExtractor<PersonRecord>(reader);
        sut.WithManualProgressTimer(timer);
        var progress = new SyncProgress<CsvExtractorProgress>();
        var before = DateTimeOffset.UtcNow;

        await foreach (var _ in sut.ExtractAsync(progress))
        {
            await Task.Delay(20);
            timer.Tick();
        }

        var report = progress.LastValue!;
        Assert.NotNull(report.StartedAt);
        Assert.InRange(report.StartedAt!.Value, before.AddSeconds(-1), DateTimeOffset.UtcNow.AddSeconds(1));
        Assert.True(report.Elapsed > TimeSpan.Zero, $"Elapsed was {report.Elapsed}");
    }



    [Fact]
    public async Task Loader_progress_report_carries_StartedAt_and_Elapsed()
    {
        using var stream = new MemoryStream();
        using var writer = new StreamWriter(stream, Utf8NoBom, 1024, leaveOpen: true);
        var timer = new ManualProgressTimerCore();
        var sut = new CsvLoader<PersonRecord>(writer);
        sut.WithManualProgressTimer(timer);
        var progress = new SyncProgress<CsvLoaderProgress>();
        var before = DateTimeOffset.UtcNow;

        await sut.LoadAsync(TickAfterFirst(timer), progress);

        var report = progress.LastValue!;
        Assert.NotNull(report.StartedAt);
        Assert.InRange(report.StartedAt!.Value, before.AddSeconds(-1), DateTimeOffset.UtcNow.AddSeconds(1));
        Assert.True(report.Elapsed > TimeSpan.Zero, $"Elapsed was {report.Elapsed}");
    }



    // The loader stops its timer when the load ends, so tick from the source while the loop is
    // still running: after the first record has been written and counted.
    private static async IAsyncEnumerable<PersonRecord> TickAfterFirst(ManualProgressTimerCore timer)
    {
        yield return new PersonRecord { FirstName = "Alice", LastName = "Smith", Age = 30 };

        await Task.Delay(20);
        timer.Tick();

        yield return new PersonRecord { FirstName = "Bob", LastName = "Jones", Age = 25 };
    }
}
