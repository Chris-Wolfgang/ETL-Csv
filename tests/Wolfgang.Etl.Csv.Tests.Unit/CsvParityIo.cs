using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Xunit;

namespace Wolfgang.Etl.Csv.Tests.Unit;

/// <summary>
/// Reading and writing helpers for the engine parity suite (#933). They go through the public
/// <see cref="CsvExtractor{TRecord}"/> and <see cref="CsvLoader{TRecord}"/> only, so the suite can gate
/// a change of the CSV engine behind them.
/// </summary>
internal static class CsvParityIo
{
    internal static readonly UTF8Encoding Utf8NoBom = new(encoderShouldEmitUTF8Identifier: false);



    internal static StreamReader Reader(string text) => Reader(Utf8NoBom.GetBytes(text));



    internal static StreamReader Reader(byte[] bytes) => new(new MemoryStream(bytes), Utf8NoBom);



    internal static async Task<List<T>> ReadAsync<T>(string text, CsvExtractorOptions<T>? options = null)
        where T : notnull
    {
        using var reader = Reader(text);
        var sut = new CsvExtractor<T>(reader, options ?? new CsvExtractorOptions<T>());

        return await sut.ExtractAsync().ToListAsync();
    }



    internal static async Task<CsvDataException> ReadFailureAsync<T>(string text, CsvExtractorOptions<T>? options = null)
        where T : notnull
    {
        return await Assert.ThrowsAsync<CsvDataException>(() => ReadAsync(text, options));
    }



    internal static async Task<string> WriteAsync<T>(CsvLoaderOptions<T>? options, params T[] items)
        where T : notnull
    {
        using var stream = new MemoryStream();
        using (var writer = new StreamWriter(stream, Utf8NoBom, 1024, leaveOpen: true))
        {
            var sut = new CsvLoader<T>(writer, options ?? new CsvLoaderOptions<T>());
            await sut.LoadAsync(items.ToAsyncEnumerable());
        }

        return Utf8NoBom.GetString(stream.ToArray());
    }



    internal static async Task<T> RoundTripAsync<T>(T item, CsvLoaderOptions<T>? write = null, CsvExtractorOptions<T>? read = null)
        where T : notnull
    {
        var text = await WriteAsync(write, item);

        return Assert.Single(await ReadAsync(text, read));
    }
}
