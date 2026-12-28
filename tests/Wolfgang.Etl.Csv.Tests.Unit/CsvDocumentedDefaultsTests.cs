using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Wolfgang.Etl.Csv.Tests.Unit.TestModels;
using Xunit;

namespace Wolfgang.Etl.Csv.Tests.Unit;

/// <summary>
/// Pins default behaviour the public docs state as the library's own rules (#797), so replacing the
/// internal parser cannot change it silently.
/// </summary>
public sealed class CsvDocumentedDefaultsTests
{
    private static readonly UTF8Encoding Utf8NoBom = new(encoderShouldEmitUTF8Identifier: false);



    [Theory]
    [InlineData("plain", "plain")]
    [InlineData("has,comma", "\"has,comma\"")]
    [InlineData("has\"quote", "\"has\"\"quote\"")]
    [InlineData("has\rreturn", "\"has\rreturn\"")]
    [InlineData("has\nfeed", "\"has\nfeed\"")]
    [InlineData(" leading", "\" leading\"")]
    [InlineData("trailing ", "\"trailing \"")]
    [InlineData("in side", "in side")]
    [InlineData("", "")]
    public async Task The_default_quoting_rule_quotes_only_fields_that_need_it(string value, string expected)
    {
        using var stream = new MemoryStream();
        using (var writer = new StreamWriter(stream, Utf8NoBom, 1024, leaveOpen: true))
        {
            var sut = new CsvLoader<PersonRecord>
            (
                writer,
                new CsvLoaderOptions<PersonRecord> { HasHeaderRecord = false }
            );

            await sut.LoadAsync(new[] { new PersonRecord { FirstName = value, LastName = "x", Age = 1 } }.ToAsyncEnumerable());
        }

        Assert.Equal
        (
            expected + ",x,1\r\n",
            Utf8NoBom.GetString(stream.ToArray())
        );
    }



    [Theory]
    [InlineData("a|b", true)]
    [InlineData("a;b", false)]
    [InlineData(null, false)]
    public void The_default_quoting_rule_also_quotes_a_custom_NewLine(string? value, bool expected)
    {
        Assert.Equal(expected, CsvLoader<PersonRecord>.ShouldQuoteByDefault(value, ",", '"', "|"));
    }



    [Theory]
    [InlineData("\rb")]
    [InlineData("\nb")]
    [InlineData("|b")]
    public void A_line_break_or_NewLine_at_the_start_of_a_field_is_quoted(string value)
    {
        Assert.True(CsvLoader<PersonRecord>.ShouldQuoteByDefault(value, ",", '"', "|"));
    }



    [Fact]
    public async Task Unattributed_properties_bind_to_header_columns_by_exact_case_sensitive_name()
    {
        using var reader = new StreamReader(new MemoryStream(Utf8NoBom.GetBytes("firstname,LastName,Age\r\nAlice,Smith,30\r\n")), Utf8NoBom);
        var sut = new CsvExtractor<PersonRecord>(reader);

        var ex = await Assert.ThrowsAsync<CsvDataException>(async () => await sut.ExtractAsync().ToListAsync());

        Assert.Equal
        (
            (CsvDataErrorKind.MissingHeader, (string?)"FirstName"),
            (ex.Kind, ex.ColumnName)
        );
    }
}
