using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Wolfgang.Etl.Csv.Tests.Unit.TestModels;
using Xunit;

namespace Wolfgang.Etl.Csv.Tests.Unit;

/// <summary>
/// Verifies CSV extract / load operations are stable across cultures that
/// historically break naive .NET string handling:
///
/// - <c>tr-TR</c> (Turkish I/i casing) — distinguishes between dotted-i and
///   dotless-I; <c>"FIRST".ToLower()</c> in tr-TR is <c>"fırst"</c>, not
///   <c>"first"</c>. Catches column-name binding and value handling that
///   rely on culture-sensitive casing.
/// - <c>de-DE</c> (decimal comma) — <c>1234.56.ToString()</c> in de-DE is
///   <c>"1234,56"</c>, breaking pipelines that round-trip numbers through
///   strings without an explicit culture.
/// - <c>ja-JP</c> (Japanese calendar / date format) — short-date formats
///   default to Japanese era notation in some configurations. Catches
///   date parsing that omits an explicit format string.
///
/// Each test sets <see cref="CultureInfo.CurrentCulture"/> and
/// <see cref="CultureInfo.CurrentUICulture"/> on its own thread for the
/// duration of the test only; restored in <c>finally</c>.
/// </summary>
public class CsvCultureInvarianceTests
{
    private static StreamReader Reader(string csv) =>
        new(new MemoryStream(Encoding.UTF8.GetBytes(csv)), Encoding.UTF8);



    private static async Task RunUnderCulture(string cultureName, Func<Task> action) =>
        _ = await RunUnderCulture
        (
            cultureName,
            async () =>
            {
                await action().ConfigureAwait(false);
                return new List<bool>();
            }
        ).ConfigureAwait(false);



    private static async Task<List<T>> RunUnderCulture<T>(string cultureName, Func<Task<List<T>>> action)
    {
        var originalCulture = CultureInfo.CurrentCulture;
        var originalUICulture = CultureInfo.CurrentUICulture;
        try
        {
            var target = new CultureInfo(cultureName);
            CultureInfo.CurrentCulture = target;
            CultureInfo.CurrentUICulture = target;
            return await action().ConfigureAwait(false);
        }
        finally
        {
            CultureInfo.CurrentCulture = originalCulture;
            CultureInfo.CurrentUICulture = originalUICulture;
        }
    }



    [Fact]
    public async Task ExtractAsync_when_culture_is_tr_TR_binds_attribute_named_headers_and_keeps_capital_I_values()
    {
        // Every AttributedPersonRecord column is bound by an explicit lowercase
        // [CsvColumn(Name=...)], so this pins that attribute-named headers still bind
        // (and capital-I values round-trip) when the current culture is tr-TR, whose
        // dotted/dotless I rules break culture-sensitive casing. Header names match
        // ordinally and case-sensitively, and the library offers no case-insensitive
        // header matching, so there is no case-insensitive match to exercise here.
        var csv = "first_name,last_name,age\r\nIlhan,Yilmaz,30\r\n";
        var results = await RunUnderCulture("tr-TR", async () =>
        {
            var sut = new CsvExtractor<AttributedPersonRecord>(Reader(csv));
            var list = new List<AttributedPersonRecord>();
            await foreach (var item in sut.ExtractAsync())
            {
                list.Add(item);
            }
            return list;
        });

        Assert.Single(results);
        Assert.Equal("Ilhan", results[0].FirstName);
        Assert.Equal("Yilmaz", results[0].LastName);
        Assert.Equal(30, results[0].Age);
    }



    [Fact]
    public async Task ExtractAsync_when_culture_is_de_DE_parses_integer_columns_correctly()
    {
        // Age=30 should parse the same regardless of decimal-separator
        // culture. The risk is a numeric-style mis-parse — e.g. if a parser
        // treats "30" under de-DE as something other than the integer 30.
        var csv = "first_name,last_name,age\r\nKlaus,Müller,30\r\n";
        var results = await RunUnderCulture("de-DE", async () =>
        {
            var sut = new CsvExtractor<AttributedPersonRecord>(Reader(csv));
            var list = new List<AttributedPersonRecord>();
            await foreach (var item in sut.ExtractAsync())
            {
                list.Add(item);
            }
            return list;
        });

        Assert.Single(results);
        Assert.Equal("Müller", results[0].LastName);
        Assert.Equal(30, results[0].Age);
    }



    [Fact]
    public async Task LoadAsync_when_culture_is_ja_JP_writes_integers_in_invariant_form()
    {
        // Writing a record with an integer column under ja-JP should yield
        // standard "30" — not Japanese-era notation or full-width digits.
        var stream = new MemoryStream();
        var writer = new StreamWriter(stream, new UTF8Encoding(encoderShouldEmitUTF8Identifier: false), 1024, leaveOpen: true);

        await RunUnderCulture("ja-JP", async () =>
        {
            var sut = new CsvLoader<AttributedPersonRecord>
            (
                writer,
                new CsvLoaderOptions<AttributedPersonRecord>
                {
                    LeaveOpen = true,
                }
            );
            var items = new List<AttributedPersonRecord>
            {
                new() { FirstName = "Alice", LastName = "Smith", Age = 30 },
            };
            await sut.LoadAsync(items.ToAsyncEnumerable()).ConfigureAwait(false);
            await writer.FlushAsync().ConfigureAwait(false);
        });

        stream.Position = 0;
        using var reader = new StreamReader(stream, Encoding.UTF8);
        var text = await reader.ReadToEndAsync();

        Assert.Contains("Alice,Smith,30", text, StringComparison.Ordinal);
        // Defensive: explicitly verify no full-width digits ended up in the output.
        Assert.DoesNotContain("０", text, StringComparison.Ordinal); // U+FF10 fullwidth 0
        Assert.DoesNotContain("３", text, StringComparison.Ordinal); // U+FF13 fullwidth 3
    }


    // #467: Culture lets the caller choose. The default (null) still follows the host culture; these
    // first two tests pin that default until #467 decides whether it should become invariant.
    [Fact]
    public async Task ExtractAsync_under_de_DE_without_Culture_follows_the_host_culture()
    {
        var results = await RunUnderCulture("de-DE", () => ExtractPricesAsync("Name,Price\r\nWidget,9.99\r\n", culture: null));

        Assert.Equal(999m, results.Single().Price);
    }



    [Fact]
    public async Task LoadAsync_under_de_DE_without_Culture_follows_the_host_culture()
    {
        var text = await RunUnderCulture("de-DE", () => LoadPricesAsync(culture: null));

        Assert.Equal("Name,Price\r\nWidget,\"9,99\"\r\n", text.Single());
    }



    [Fact]
    public async Task ExtractAsync_under_de_DE_with_invariant_Culture_parses_a_decimal_point()
    {
        var results = await RunUnderCulture
        (
            "de-DE",
            () => ExtractPricesAsync("Name,Price\r\nWidget,9.99\r\n", CultureInfo.InvariantCulture)
        );

        Assert.Equal(9.99m, results.Single().Price);
    }



    [Fact]
    public async Task LoadAsync_under_de_DE_with_invariant_Culture_writes_a_decimal_point()
    {
        var text = await RunUnderCulture("de-DE", () => LoadPricesAsync(CultureInfo.InvariantCulture));

        Assert.Equal("Name,Price\r\nWidget,9.99\r\n", text.Single());
    }



    [Fact]
    public async Task ExtractAsync_with_de_DE_Culture_parses_a_decimal_comma_on_an_invariant_host()
    {
        var results = await RunUnderCulture
        (
            CultureInfo.InvariantCulture.Name,
            () => ExtractPricesAsync("Name,Price\r\nWidget,\"9,99\"\r\n", new CultureInfo("de-DE"))
        );

        Assert.Equal(9.99m, results.Single().Price);
    }



    private static async Task<List<PriceRow>> ExtractPricesAsync(string csv, CultureInfo? culture)
    {
        var sut = new CsvExtractor<PriceRow>(Reader(csv), new CsvExtractorOptions<PriceRow> { Culture = culture });
        var list = new List<PriceRow>();
        await foreach (var item in sut.ExtractAsync().ConfigureAwait(false))
        {
            list.Add(item);
        }

        return list;
    }



    private static async Task<List<string>> LoadPricesAsync(CultureInfo? culture)
    {
        using var stream = new MemoryStream();
        using (var writer = new StreamWriter(stream, new UTF8Encoding(encoderShouldEmitUTF8Identifier: false), 1024, leaveOpen: true))
        {
            var sut = new CsvLoader<PriceRow>
            (
                writer,
                new CsvLoaderOptions<PriceRow> { LeaveOpen = true, Culture = culture }
            );
            var items = new List<PriceRow> { new() { Name = "Widget", Price = 9.99m } };
            await sut.LoadAsync(items.ToAsyncEnumerable()).ConfigureAwait(false);
            await writer.FlushAsync().ConfigureAwait(false);
        }

        return new List<string> { Encoding.UTF8.GetString(stream.ToArray()) };
    }



    [ExcludeFromCodeCoverage]
    public sealed record PriceRow
    {
        public string Name { get; set; } = string.Empty;



        public decimal Price { get; set; }
    }
}
