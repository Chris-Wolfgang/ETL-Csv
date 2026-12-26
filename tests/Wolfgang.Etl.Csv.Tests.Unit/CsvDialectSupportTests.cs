using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Wolfgang.Etl.Csv.Tests.Unit.TestModels;
using Xunit;

namespace Wolfgang.Etl.Csv.Tests.Unit;

/// <summary>
/// Pins the dialects the library supports beyond single-character RFC 4180: multi-character and
/// non-ASCII delimiters, a custom <c>NewLine</c> on write, and a backslash <c>Escape</c>. Chris
/// decided on 2026-12-26 (#797) to keep them, so a parser change (CsvHelper 34 drops all of them)
/// must not remove them silently.
/// </summary>
public sealed class CsvDialectSupportTests
{
    private static readonly UTF8Encoding Utf8NoBom = new(encoderShouldEmitUTF8Identifier: false);



    [Theory]
    [InlineData("||")]
    [InlineData("::")]
    [InlineData("<->")]
    [InlineData("\u2192")]
    public async Task A_multi_character_or_non_ASCII_delimiter_splits_only_on_the_whole_delimiter(string delimiter)
    {
        var text = string.Join(delimiter, "FirstName", "LastName", "Age") + "\r\n"
            + string.Join(delimiter, "Al|i:c<e", "Smith", "30") + "\r\n";

        var rows = await ReadAsync(text, new CsvExtractorOptions<PersonRecord> { Delimiter = delimiter });

        Assert.Equal
        (
            new[] { new PersonRecord { FirstName = "Al|i:c<e", LastName = "Smith", Age = 30 } },
            rows
        );
    }



    [Fact]
    public async Task A_multi_character_delimiter_is_written_and_a_field_containing_it_is_quoted()
    {
        var text = await WriteAsync
        (
            new CsvLoaderOptions<PersonRecord> { Delimiter = "||" },
            new PersonRecord { FirstName = "Al||ice", LastName = "Smith", Age = 30 }
        );

        Assert.Equal
        (
            "FirstName||LastName||Age\r\n\"Al||ice\"||Smith||30\r\n",
            text
        );
    }



    [Fact]
    public async Task A_multi_character_delimiter_round_trips()
    {
        var people = new[]
        {
            new PersonRecord { FirstName = "Al||ice", LastName = "Sm|ith", Age = 30 },
            new PersonRecord { FirstName = "Bob", LastName = "Jo\"nes", Age = 41 },
        };

        var text = await WriteAsync(new CsvLoaderOptions<PersonRecord> { Delimiter = "||" }, people);
        var rows = await ReadAsync(text, new CsvExtractorOptions<PersonRecord> { Delimiter = "||" });

        Assert.Equal(people, rows);
    }



    [Theory]
    [InlineData("<EOL>")]
    [InlineData("|")]
    [InlineData("\n\n")]
    public async Task A_custom_NewLine_ends_every_written_record(string newLine)
    {
        var text = await WriteAsync
        (
            new CsvLoaderOptions<PersonRecord> { NewLine = newLine },
            new PersonRecord { FirstName = "Alice", LastName = "Smith", Age = 30 }
        );

        Assert.Equal
        (
            "FirstName,LastName,Age" + newLine + "Alice,Smith,30" + newLine,
            text
        );
    }



    [Fact]
    public async Task A_field_containing_a_custom_NewLine_is_quoted()
    {
        var text = await WriteAsync
        (
            new CsvLoaderOptions<PersonRecord> { NewLine = "<EOL>", HasHeaderRecord = false },
            new PersonRecord { FirstName = "Al<EOL>ice", LastName = "Smith", Age = 30 }
        );

        Assert.Equal("\"Al<EOL>ice\",Smith,30<EOL>", text);
    }



    [Fact]
    public async Task A_backslash_Escape_reads_an_escaped_quote_inside_a_quoted_field()
    {
        var rows = await ReadAsync
        (
            "FirstName,LastName,Age\r\n\"Al\\\"ice\",\"Sm,ith\",30\r\n",
            new CsvExtractorOptions<PersonRecord> { Escape = '\\' }
        );

        Assert.Equal
        (
            new[] { new PersonRecord { FirstName = "Al\"ice", LastName = "Sm,ith", Age = 30 } },
            rows
        );
    }



    [Fact]
    public async Task A_backslash_Escape_writes_an_inner_quote_as_backslash_quote()
    {
        var text = await WriteAsync
        (
            new CsvLoaderOptions<PersonRecord> { Escape = '\\', HasHeaderRecord = false },
            new PersonRecord { FirstName = "Al\"ice", LastName = "Smith", Age = 30 }
        );

        Assert.Equal("\"Al\\\"ice\",Smith,30\r\n", text);
    }



    [Fact]
    public async Task A_backslash_Escape_round_trips()
    {
        var people = new[] { new PersonRecord { FirstName = "Al\"ice", LastName = "Sm,ith", Age = 30 } };

        var text = await WriteAsync(new CsvLoaderOptions<PersonRecord> { Escape = '\\' }, people);
        var rows = await ReadAsync(text, new CsvExtractorOptions<PersonRecord> { Escape = '\\' });

        Assert.Equal(people, rows);
    }



    private static async Task<List<PersonRecord>> ReadAsync(string text, CsvExtractorOptions<PersonRecord> options)
    {
        using var reader = new StreamReader(new MemoryStream(Utf8NoBom.GetBytes(text)), Utf8NoBom);
        var sut = new CsvExtractor<PersonRecord>(reader, options);

        return await sut.ExtractAsync().ToListAsync();
    }



    private static async Task<string> WriteAsync(CsvLoaderOptions<PersonRecord> options, params PersonRecord[] people)
    {
        using var stream = new MemoryStream();
        using (var writer = new StreamWriter(stream, Utf8NoBom, 1024, leaveOpen: true))
        {
            var sut = new CsvLoader<PersonRecord>(writer, options);
            await sut.LoadAsync(people.ToAsyncEnumerable());
        }

        return Utf8NoBom.GetString(stream.ToArray());
    }
}
