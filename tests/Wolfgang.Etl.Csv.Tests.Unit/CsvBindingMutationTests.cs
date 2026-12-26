using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Wolfgang.Etl.Abstractions;
using Xunit;

namespace Wolfgang.Etl.Csv.Tests.Unit;

/// <summary>
/// Pins behaviour of the CsvHelper 34 record binding that Stryker found unpinned (#404): option
/// rules, malformed-field detection, value conversion, binding layout, and the binding reader's
/// error messages and defaults.
/// </summary>
public class CsvBindingMutationTests
{
    private static readonly CultureInfo Invariant = CultureInfo.InvariantCulture;
    private const string Crlf = "\r\n";
    private static readonly UTF8Encoding Utf8NoBom = new(encoderShouldEmitUTF8Identifier: false);



    // ------------------------------------------------------------------
    // CsvOptionRules
    // ------------------------------------------------------------------

    [Fact]
    public void ToSeparator_when_the_delimiter_is_the_last_ASCII_character_returns_it()
    {
        Assert.Equal('\u007f', CsvOptionRules.ToSeparator("\u007f"));
    }



    [Fact]
    public void ToSeparator_when_the_delimiter_is_not_ASCII_names_it_in_the_message()
    {
        var ex = Assert.Throws<ArgumentException>(() => CsvOptionRules.ToSeparator("§"));

        Assert.Contains("'§' is not", ex.Message, StringComparison.Ordinal);
        Assert.Equal("Delimiter", ex.ParamName);
    }



    [Fact]
    public void ToNewLine_when_the_new_line_is_empty_says_it_must_not_be_empty()
    {
        var ex = Assert.Throws<ArgumentException>(() => CsvOptionRules.ToNewLine(string.Empty));

        Assert.Contains("must not be null or empty", ex.Message, StringComparison.Ordinal);
    }



    [Fact]
    public void ToNewLine_when_the_new_line_is_not_supported_lists_the_supported_ones()
    {
        var ex = Assert.Throws<ArgumentException>(() => CsvOptionRules.ToNewLine("\n\r"));

        Assert.Contains("CsvHelper 34 writes no other line ending", ex.Message, StringComparison.Ordinal);
    }



    [Fact]
    public void ToAscii_when_the_value_is_the_last_ASCII_character_returns_it()
    {
        Assert.Equal('\u007f', CsvOptionRules.ToAscii('\u007f', "Quote"));
    }



    [Fact]
    public void ToAscii_when_the_value_is_not_ASCII_names_it_in_the_message()
    {
        var ex = Assert.Throws<ArgumentException>(() => CsvOptionRules.ToAscii('§', "Quote"));

        Assert.Contains("'§' must be an ASCII character", ex.Message, StringComparison.Ordinal);
    }



    // ------------------------------------------------------------------
    // CsvMalformedField
    // ------------------------------------------------------------------

    [Fact]
    public void Find_when_a_quoted_field_holds_an_escaped_quote_finds_no_malformed_field()
    {
        Assert.Equal(-1, CsvMalformedField.Find("\"a\"\"b\",c", ',', '"', out _));
    }



    [Fact]
    public void Find_when_the_last_field_is_quoted_and_closed_finds_no_malformed_field()
    {
        Assert.Equal(-1, CsvMalformedField.Find("a,\"b\"", ',', '"', out _));
    }



    [Fact]
    public void Find_when_the_first_field_is_empty_finds_the_malformed_second_field()
    {
        var index = CsvMalformedField.Find(",a\"b", ',', '"', out var field);

        Assert.Equal(1, index);
        Assert.Equal("a\"b", field);
    }



    // ------------------------------------------------------------------
    // CsvValueConverter
    // ------------------------------------------------------------------

    [Fact]
    public void Parse_when_the_format_is_empty_parses_a_DateTime_with_the_culture()
    {
        Assert.Equal
        (
            new DateTime(2026, 11, 29),
            CsvValueConverter.Parse("2026-11-29", typeof(DateTime), string.Empty, Invariant)
        );
    }



    [Fact]
    public void Parse_when_a_format_is_given_parses_a_DateTimeOffset_the_culture_cannot()
    {
        Assert.Equal
        (
            new DateTimeOffset(2026, 11, 29, 0, 0, 0, TimeSpan.FromHours(2)),
            CsvValueConverter.Parse("29/11/2026 +02:00", typeof(DateTimeOffset), "dd/MM/yyyy zzz", Invariant)
        );
    }



    [Theory]
    [InlineData("Third", typeof(CsvValueConverterTests.Sample), "'Third' is not a value of Sample.")]
    [InlineData("maybe", typeof(bool), "'maybe' is not a valid boolean.")]
    [InlineData("ab", typeof(char), "'ab' is not a single character.")]
    [InlineData("not a point", typeof(CsvValueConverterTests.Point), "'not a point' is not a valid Point.")]
    public void Parse_when_the_text_is_not_a_value_of_the_type_names_the_text_in_the_message(string text, Type type, string expected)
    {
        var ex = Assert.Throws<FormatException>(() => CsvValueConverter.Parse(text, type, format: null, Invariant));

        Assert.Equal(expected, ex.Message);
    }



    [Fact]
    public void Parse_when_the_type_has_no_conversion_from_text_says_so()
    {
        var ex = Assert.Throws<FormatException>
        (
            () => CsvValueConverter.Parse("x", typeof(CsvValueConverterTests.NoTextConversion), format: null, Invariant)
        );

        Assert.Contains("has no conversion from text", ex.Message, StringComparison.Ordinal);
    }



    // ------------------------------------------------------------------
    // CsvRecordBinding
    // ------------------------------------------------------------------

    [Fact]
    public void FromAttributes_numbers_each_member_by_its_place()
    {
        var binding = CsvRecordBinding.FromAttributes(typeof(IndexedRecord));

        Assert.Equal
        (
            new[] { 0, 1, 2 },
            binding.Members.Select(m => m.Position).ToArray()
        );
    }



    [Fact]
    public void FromAttributes_writes_a_member_with_an_explicit_Index_at_that_column()
    {
        var binding = CsvRecordBinding.FromAttributes(typeof(IndexedRecord));

        Assert.Equal
        (
            new[] { nameof(IndexedRecord.A), nameof(IndexedRecord.C), nameof(IndexedRecord.B) },
            binding.WriteMembers.Select(m => m.Property.Name).ToArray()
        );
    }



    [Fact]
    public void FromAttributes_uses_the_attribute_Name_as_the_column_name()
    {
        var binding = CsvRecordBinding.FromAttributes(typeof(NamedRecord));

        Assert.Equal("first_name", Assert.Single(binding.Members).Name);
    }



    [Fact]
    public void FromAttributes_skips_an_indexer()
    {
        var binding = CsvRecordBinding.FromAttributes(typeof(IndexerRecord));

        Assert.Equal(nameof(IndexerRecord.Value), Assert.Single(binding.Members).Name);
    }



    [Fact]
    public void FromColumnMaps_when_Index_is_zero_ignores_the_Name()
    {
        var binding = CsvRecordBinding.FromColumnMaps
        (
            typeof(NamedRecord),
            new[] { new CsvColumnMap(nameof(NamedRecord.FirstName)) { Index = 0, Name = "ignored" } }
        );

        Assert.Equal(nameof(NamedRecord.FirstName), Assert.Single(binding.Members).Name);
    }



    [Fact]
    public void FromColumnMaps_when_Index_is_below_minus_one_stores_minus_one()
    {
        var binding = CsvRecordBinding.FromColumnMaps
        (
            typeof(NamedRecord),
            new[] { new CsvColumnMap(nameof(NamedRecord.FirstName)) { Index = -5 } }
        );

        Assert.Equal(-1, Assert.Single(binding.Members).Index);
    }



    // ------------------------------------------------------------------
    // CsvBindingReader, through CsvExtractor
    // ------------------------------------------------------------------

    [Fact]
    public async Task ExtractAsync_when_a_required_column_is_missing_names_it_and_the_fix()
    {
        var sut = new CsvExtractor<NamedRecord>(ReaderOver("other\r\nx\r\n"));

        var ex = await Assert.ThrowsAnyAsync<Exception>(async () => await ReadAllAsync(sut));

        Assert.Contains("The header has no column named 'first_name', which NamedRecord requires. ", ex.Message, StringComparison.Ordinal);
        Assert.Contains("Mark the member Optional, or map it to a column the file has.", ex.Message, StringComparison.Ordinal);
    }



    [Fact]
    public async Task ExtractAsync_when_several_required_columns_are_missing_lists_each_one()
    {
        var sut = new CsvExtractor<PairRecord>(ReaderOver("other\r\nx\r\n"));

        var ex = await Assert.ThrowsAnyAsync<Exception>(async () => await ReadAllAsync(sut));

        Assert.Contains("no column named 'X', 'Y', which PairRecord requires.", ex.Message, StringComparison.Ordinal);
    }



    [Fact]
    public async Task ExtractAsync_when_the_column_of_a_member_without_attributes_is_missing_throws()
    {
        var sut = new CsvExtractor<CountRecord>(ReaderOver("Other\r\nx\r\n"));

        var ex = await Assert.ThrowsAnyAsync<Exception>(async () => await ReadAllAsync(sut));

        Assert.Contains("no column named 'Count'", ex.Message, StringComparison.Ordinal);
    }



    [Fact]
    public async Task ExtractAsync_when_a_record_has_no_field_at_the_mapped_index_names_the_field_and_member()
    {
        var sut = new CsvExtractor<CountRecord>
        (
            ReaderOver("1\r\n"),
            new CsvExtractorOptions<CountRecord>
            {
                HasHeaderRecord = false,
                ColumnMaps = new[] { new CsvColumnMap(nameof(CountRecord.Count)) { Index = 3 } },
            }
        );

        var ex = await Assert.ThrowsAnyAsync<Exception>(async () => await ReadAllAsync(sut));

        Assert.Contains("has no field 4 for CountRecord.Count.", ex.Message, StringComparison.Ordinal);
    }



    [Fact]
    public async Task ExtractAsync_when_a_field_cannot_be_converted_names_the_field_column_and_member()
    {
        var sut = new CsvExtractor<CountRecord>(ReaderOver("Count\r\nmany\r\n"));

        var ex = await Assert.ThrowsAnyAsync<Exception>(async () => await ReadAllAsync(sut));

        Assert.Contains("the field 'many' of column 'Count' cannot be read as the Int32 of CountRecord.Count.", ex.Message, StringComparison.Ordinal);
    }



    [Fact]
    public async Task ExtractAsync_when_an_optional_member_has_a_Default_and_a_value_reads_the_value()
    {
        var sut = new CsvExtractor<CountRecord>
        (
            ReaderOver("Count\r\n7\r\n"),
            new CsvExtractorOptions<CountRecord>
            {
                ColumnMaps = new[] { new CsvColumnMap(nameof(CountRecord.Count)) { Optional = true, Default = "5" } },
            }
        );

        Assert.Equal(7, Assert.Single(await ReadAllAsync(sut)).Count);
    }



    [Fact]
    public async Task ExtractAsync_when_the_Default_of_an_absent_column_cannot_be_converted_throws_a_format_error()
    {
        var sut = new CsvExtractor<CountRecord>
        (
            ReaderOver("Other\r\nx\r\n"),
            new CsvExtractorOptions<CountRecord>
            {
                ColumnMaps = new[] { new CsvColumnMap(nameof(CountRecord.Count)) { Optional = true, Default = "many" } },
            }
        );

        var ex = await Assert.ThrowsAnyAsync<Exception>(async () => await ReadAllAsync(sut));

        Assert.Contains("the field 'many' of column 'Count'", ex.Message, StringComparison.Ordinal);
    }



    [Fact]
    public async Task ExtractAsync_when_a_reference_type_constructor_parameter_has_no_member_passes_null()
    {
        var rows = await ReadAllAsync(new CsvExtractor<UnmatchedParameterRecord>(ReaderOver("Name\r\nAlice\r\n")));

        var row = Assert.Single(rows);
        Assert.Equal("Alice", row.Name);
        Assert.Null(row.GetExtra());
    }



    // ------------------------------------------------------------------
    // Pipeline builders
    // ------------------------------------------------------------------

    [Fact]
    public void InitialRecordIndex_when_the_index_is_one_accepts_it()
    {
        using var reader = ReaderOver("Count" + Crlf + "1" + Crlf);

        var builder = EtlPipeline
            .Create()
            .CsvExtractor<CountRecord>(reader);

        Assert.Same(builder, builder.InitialRecordIndex(1));
    }



    [Fact]
    public async Task CsvLoader_to_a_path_when_the_loader_rejects_its_options_leaves_no_temporary_file()
    {
        var directory = CreateTempDirectory();
        try
        {
            var target = Path.Combine(directory, "out.csv");
            using var reader = ReaderOver("Count" + Crlf + "1" + Crlf);

            await Assert.ThrowsAnyAsync<ArgumentException>
            (
                async () => await EtlPipeline
                    .Create()
                    .CsvExtractor<CountRecord>(reader)
                    .CsvLoader(target)
                    .Delimiter("ab")
                    .RunAsync()
            );

            Assert.Empty(Directory.GetFiles(directory));
        }
        finally
        {
            Directory.Delete(directory, recursive: true);
        }
    }



    private static string CreateTempDirectory()
    {
        var directory = Path.Combine(Path.GetTempPath(), "etl-csv-binding-mutation-tests", Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(directory);
        return directory;
    }



    private static StreamReader ReaderOver(string content) => new(new MemoryStream(Utf8NoBom.GetBytes(content)), Utf8NoBom);



    private static async Task<List<T>> ReadAllAsync<T>(CsvExtractor<T> sut)
        where T : notnull
    {
        var list = new List<T>();
        await foreach (var item in sut.ExtractAsync())
        {
            list.Add(item);
        }

        return list;
    }



    [ExcludeFromCodeCoverage] // test POCO: only its binding is read
    public sealed class IndexedRecord
    {
        public string A { get; set; } = string.Empty;

        public string B { get; set; } = string.Empty;

        [CsvColumn(Index = 0)]
        public string C { get; set; } = string.Empty;
    }



    [ExcludeFromCodeCoverage] // test POCO
    public sealed class NamedRecord
    {
        [CsvColumn(Name = "first_name")]
        public string FirstName { get; set; } = string.Empty;
    }



    [ExcludeFromCodeCoverage] // test POCO: only its binding is read
    public sealed class IndexerRecord
    {
        public string Value { get; set; } = string.Empty;

        public string this[int index] => Value + index.ToString(CultureInfo.InvariantCulture);
    }



    [ExcludeFromCodeCoverage] // test POCO
    public sealed class CountRecord
    {
        public int Count { get; set; }
    }



    [ExcludeFromCodeCoverage] // test POCO: the file never has its columns
    public sealed class PairRecord
    {
        public string X { get; set; } = string.Empty;

        public string Y { get; set; } = string.Empty;
    }



    [ExcludeFromCodeCoverage] // test POCO
    public sealed class UnmatchedParameterRecord
    {
        private readonly string? _extra;

        // 'extra' matches no member, so the binding passes the parameter's default.
        public UnmatchedParameterRecord(string name, string? extra)
        {
            Name = name;
            _extra = extra;
        }

        public string Name { get; }

        public string? GetExtra() => _extra;
    }
}
