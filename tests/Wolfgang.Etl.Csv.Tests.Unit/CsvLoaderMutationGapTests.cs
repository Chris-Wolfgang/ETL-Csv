using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Threading.Tasks;
using Wolfgang.Etl.Csv.Tests.Unit.TestModels;
using Xunit;

namespace Wolfgang.Etl.Csv.Tests.Unit;

/// <summary>
/// Closes <see cref="CsvLoader{TRecord}"/> gaps that Stryker reported as surviving mutants (#404):
/// the upstream enumerator's disposal and the line number restarting on a reused loader.
/// </summary>
public sealed class CsvLoaderMutationGapTests
{
    private static readonly Encoding Utf8NoBom = new UTF8Encoding(encoderShouldEmitUTF8Identifier: false);



    [Fact]
    public async Task LoadAsync_when_it_stops_early_disposes_the_upstream_enumerator()
    {
        // MaximumItemCount stops the loop while the source is still suspended mid-sequence, so its
        // finally block runs only if the loader disposes the enumerator.
        using var stream = new MemoryStream();
        using var writer = new StreamWriter(stream, Utf8NoBom, 1024, leaveOpen: true);
        var sut = new CsvLoader<PersonRecord>
        (
            writer,
            new CsvLoaderOptions<PersonRecord> { LeaveOpen = true, MaximumItemCount = 1 }
        );
        var source = new TrackingSource(People(3));

        await sut.LoadAsync(source.ItemsAsync());

        Assert.True(source.Disposed);
    }



    [Fact]
    public async Task LoadAsync_when_it_reads_the_whole_source_disposes_the_upstream_enumerator()
    {
        using var stream = new MemoryStream();
        using var writer = new StreamWriter(stream, Utf8NoBom, 1024, leaveOpen: true);
        var sut = new CsvLoader<PersonRecord>
        (
            writer,
            new CsvLoaderOptions<PersonRecord> { LeaveOpen = true }
        );
        var source = new TrackingSource(People(2));

        await sut.LoadAsync(source.ItemsAsync());

        Assert.True(source.Disposed);
    }



    [Fact]
    public async Task LoadAsync_when_the_loader_is_reused_restarts_the_line_number()
    {
        using var stream = new MemoryStream();
        using var writer = new StreamWriter(stream, Utf8NoBom, 1024, leaveOpen: true);
        var sut = new CsvLoader<PersonRecord>
        (
            writer,
            new CsvLoaderOptions<PersonRecord> { LeaveOpen = true, HasHeaderRecord = false }
        );

        await sut.LoadAsync(ToAsync(People(2)));

        // The second run writes nothing, so only the reset can bring the line number back to 0.
        var progress = new SyncProgress<CsvLoaderProgress>();
        await sut.LoadAsync(ToAsync(People(0)), progress);

        Assert.Equal(0, progress.LastValue!.CurrentLineNumber);
    }



    private static List<PersonRecord> People(int count)
    {
        var people = new List<PersonRecord>();
        for (var i = 0; i < count; i++)
        {
            people.Add(new PersonRecord { FirstName = "P" + i, LastName = "L" + i, Age = 20 + i });
        }

        return people;
    }



    private static async IAsyncEnumerable<PersonRecord> ToAsync(IEnumerable<PersonRecord> items)
    {
        foreach (var item in items)
        {
            await Task.Yield();
            yield return item;
        }
    }



    private sealed class TrackingSource
    {
        private readonly IEnumerable<PersonRecord> _items;



        public TrackingSource(IEnumerable<PersonRecord> items)
        {
            _items = items;
        }



        public bool Disposed { get; private set; }



        public async IAsyncEnumerable<PersonRecord> ItemsAsync()
        {
            try
            {
                foreach (var item in _items)
                {
                    await Task.Yield();
                    yield return item;
                }
            }
            finally
            {
                Disposed = true;
            }
        }
    }
}
