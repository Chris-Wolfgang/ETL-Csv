using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Wolfgang.Etl.Abstractions;
using Wolfgang.Etl.Csv.Tests.Unit.TestModels;
using Xunit;

namespace Wolfgang.Etl.Csv.Tests.Unit;

/// <summary>
/// Pins that a dialect the engine cannot read or write fails at construction with the library's
/// <see cref="ArgumentException"/> naming the option, and that one combined through the deprecated
/// setters fails with the library's <see cref="InvalidOperationException"/>, never with CsvHelper's
/// <c>ConfigurationException</c> (#986).
/// </summary>
public sealed class CsvDialectValidationTests : IDisposable
{
    private static readonly UTF8Encoding Utf8NoBom = new(encoderShouldEmitUTF8Identifier: false);

    private readonly string _tempDir;



    public CsvDialectValidationTests()
    {
        _tempDir = Path.Combine(Path.GetTempPath(), "etl-csv-dialect-tests", Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(_tempDir);
    }



    public void Dispose()
    {
        Directory.Delete(_tempDir, recursive: true);
    }



    // Delimiter, Quote, Escape, and a fragment of the expected message.
    public static TheoryData<string, char, char, string> RejectedDialects => new()
    {
        { ",", ',', '"', "Delimiter must not contain the Quote character ','" },
        { "|\"", '"', '"', "Delimiter must not contain the Quote character '\"'" },
        { "\\", '"', '\\', "Delimiter must not contain the Escape character '\\'" },
        { " ", '"', '"', "Delimiter must not consist only of spaces" },
        { "   ", '"', '"', "Delimiter must not consist only of spaces" },
        { "\n", '"', '"', "Delimiter must not contain a line ending" },
        { "\r\n", '"', '"', "Delimiter must not contain a line ending" },
        { ";\r", '"', '"', "Delimiter must not contain a line ending" },
        { ",", '\n', '"', "Quote must not be a line ending" },
        { ",", ' ', '"', "Quote must not be a line ending ('\\r' or '\\n') or a space" },
        { ",", '"', '\r', "Escape must not be a line ending" },
    };



    [Theory]
    [MemberData(nameof(RejectedDialects))]
    public void An_extractor_rejects_a_dialect_the_engine_cannot_parse_at_construction(string delimiter, char quote, char escape, string expected)
    {
        var options = new CsvExtractorOptions<PersonRecord> { Delimiter = delimiter, Quote = quote, Escape = escape };

        var ex = Assert.Throws<ArgumentException>(() => new CsvExtractor<PersonRecord>(NewReader(), options));

        Assert.Equal("options", ex.ParamName);
        Assert.StartsWith(expected, ex.Message, StringComparison.Ordinal);
    }



    [Theory]
    [MemberData(nameof(RejectedDialects))]
    public void A_loader_rejects_a_dialect_the_engine_cannot_write_at_construction(string delimiter, char quote, char escape, string expected)
    {
        var options = new CsvLoaderOptions<PersonRecord> { Delimiter = delimiter, Quote = quote, Escape = escape };

        var ex = Assert.Throws<ArgumentException>(() => new CsvLoader<PersonRecord>(NewWriter(), options));

        Assert.Equal("options", ex.ParamName);
        Assert.StartsWith(expected, ex.Message, StringComparison.Ordinal);
    }



    [Theory]
    [InlineData("|", '"', '"', "|", "Delimiter and NewLine must not be the same.")]
    [InlineData(",", '~', '"', "~", "Quote and NewLine must not be the same.")]
    [InlineData(",", '"', '~', "~", "Escape and NewLine must not be the same.")]
    public void A_loader_rejects_a_NewLine_that_collides_with_the_dialect(string delimiter, char quote, char escape, string newLine, string expected)
    {
        var options = new CsvLoaderOptions<PersonRecord> { Delimiter = delimiter, Quote = quote, Escape = escape, NewLine = newLine };

        var ex = Assert.Throws<ArgumentException>(() => new CsvLoader<PersonRecord>(NewWriter(), options));

        Assert.Equal("options", ex.ParamName);
        Assert.StartsWith(expected, ex.Message, StringComparison.Ordinal);
    }



    [Fact]
    public async Task A_tab_delimiter_is_still_accepted_for_reading_and_writing()
    {
        var people = new[] { new PersonRecord { FirstName = "Alice", LastName = "Smith", Age = 30 } };

        string text;
        using (var stream = new MemoryStream())
        {
            using (var writer = new StreamWriter(stream, Utf8NoBom, 1024, leaveOpen: true))
            {
                var loader = new CsvLoader<PersonRecord>(writer, new CsvLoaderOptions<PersonRecord> { Delimiter = "\t" });
                await loader.LoadAsync(people.ToAsyncEnumerable());
            }

            text = Utf8NoBom.GetString(stream.ToArray());
        }

        using var reader = new StreamReader(new MemoryStream(Utf8NoBom.GetBytes(text)), Utf8NoBom);
        var extractor = new CsvExtractor<PersonRecord>(reader, new CsvExtractorOptions<PersonRecord> { Delimiter = "\t" });

        Assert.Equal
        (
            people,
            await extractor.ExtractAsync().ToListAsync()
        );
    }



    [Fact]
    public void A_path_based_extractor_pipeline_rejects_a_conflicting_dialect_when_it_is_composed()
    {
        var source = Path.Combine(_tempDir, "never-opened.csv");

        var ex = Assert.Throws<ArgumentException>
        (
            () => EtlPipeline
                .Create()
                .CsvExtractor<PersonRecord>(source)
                .Quote(',')
                .AsAsyncEnumerable()
        );

        Assert.StartsWith("Delimiter must not contain the Quote character ','", ex.Message, StringComparison.Ordinal);
    }



    [Fact]
    public async Task A_path_based_loader_that_rejects_a_conflicting_dialect_leaves_no_file_behind()
    {
        using var sourceReader = new StreamReader(new MemoryStream(Utf8NoBom.GetBytes("FirstName,LastName,Age\r\nAlice,Smith,30\r\n")), Utf8NoBom);
        var target = Path.Combine(_tempDir, "rejected-out.csv");

        var ex = await Assert.ThrowsAsync<ArgumentException>
        (
            async () => await EtlPipeline
                .Create()
                .From(new CsvExtractor<PersonRecord>(sourceReader))
                .CsvLoader(target)
                .Quote(',')
                .RunAsync()
        );

        Assert.Equal("options", ex.ParamName);
        Assert.Empty(Directory.GetFiles(_tempDir));
    }



#pragma warning disable CS0618 // The deprecated setters are the remaining way to combine a dialect the options reject.
    [Fact]
    public async Task An_extractor_whose_setters_combine_a_conflicting_dialect_fails_with_the_library_exception()
    {
        var sut = new CsvExtractor<PersonRecord>(NewReader());
        sut.Quote = ',';

        var ex = await Assert.ThrowsAsync<InvalidOperationException>
        (
            async () => await sut.ExtractAsync().ToListAsync()
        );

        Assert.StartsWith("The CSV dialect is not valid: ", ex.Message, StringComparison.Ordinal);
        Assert.Null(ex.InnerException);
    }



    [Fact]
    public async Task A_loader_whose_setters_combine_a_conflicting_dialect_fails_with_the_library_exception()
    {
        var sut = new CsvLoader<PersonRecord>(NewWriter());
        sut.Quote = ',';

        var ex = await Assert.ThrowsAsync<InvalidOperationException>
        (
            async () => await sut.LoadAsync(new[] { new PersonRecord() }.ToAsyncEnumerable())
        );

        Assert.StartsWith("The CSV dialect is not valid: ", ex.Message, StringComparison.Ordinal);
        Assert.Null(ex.InnerException);
    }
#pragma warning restore CS0618



    private static StreamReader NewReader() => new(new MemoryStream(Encoding.UTF8.GetBytes("FirstName,LastName,Age\nAlice,Smith,30\n")));



    private static StreamWriter NewWriter() => new(new MemoryStream());
}
