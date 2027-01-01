using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Wolfgang.Etl.Csv.Engine;
using Wolfgang.Etl.Csv.Tests.Unit.TestModels;
using Xunit;

// The deprecated setters are the path under test: they bypass the options constructor's validation.
#pragma warning disable CS0618

namespace Wolfgang.Etl.Csv.Tests.Unit;

// Regression tests for #987: the reader seam's HasColumn / GetField raise the library's exception, and a
// configuration the options constructor rejects cannot reach the engine through the deprecated setters.
public sealed class CsvEngineSeamTranslationTests
{
    private static StreamReader Source(string csv) =>
        new(new MemoryStream(Encoding.UTF8.GetBytes(csv)), Encoding.UTF8);



    private static CsvHelperRecordReader CreateReader(string csv, bool hasHeaderRecord, bool isPolymorphic) =>
        new
        (
            Source(csv),
            new CsvReadSettings
            (
                CultureInfo.InvariantCulture,
                AllowComments: false,
                Comment: '#',
                Delimiter: ",",
                Escape: '"',
                Encoding: Encoding.UTF8,
                HasHeaderRecord: hasHeaderRecord,
                IgnoreBlankLines: true,
                Quote: '"',
                TrimOptions: CsvTrimOptions.None,
                IsPolymorphic: isPolymorphic
            ),
            leaveOpen: false,
            preambleLineCount: 0,
            // These tests never reach a record-binding failure, so nothing is reported. List.Add
            // keeps the callbacks free of a lambda body that no test here could cover.
            onBadData: new List<CsvBadDataInfo>().Add,
            onReadingException: new List<CsvReadingExceptionInfo>().Add
        );



    private static CsvDiscriminator<CsvExtractorDiscriminatorTests.LedgerRow> ByName() =>
        new()
        {
            ColumnName = "RecordType",
            Mapping = new Dictionary<string, Type>(StringComparer.Ordinal)
            {
                ["PMT"] = typeof(CsvExtractorDiscriminatorTests.PaymentRow),
            },
        };



    private static async Task DrainAsync<T>(CsvExtractor<T> sut)
        where T : notnull =>
        await sut.ExtractAsync().ToListAsync();



    [Fact]
    public async Task HasColumn_without_a_header_record_raises_the_library_exception()
    {
        using var sut = CreateReader("PMT,ACC1,100\n", hasHeaderRecord: false, isPolymorphic: true);
        Assert.True(await sut.ReadAsync());

        var ex = Assert.Throws<CsvDataException>(() => sut.HasColumn("RecordType"));

        Assert.True(sut.Raised(ex));
    }



    [Fact]
    public async Task GetField_by_name_without_a_header_record_raises_the_library_exception()
    {
        using var sut = CreateReader("PMT,ACC1,100\n", hasHeaderRecord: false, isPolymorphic: true);
        Assert.True(await sut.ReadAsync());

        var ex = Assert.Throws<CsvDataException>(() => sut.GetField("RecordType"));

        Assert.Equal
        (
            (CsvDataErrorKind.Other, 1, true),
            (ex.Kind, ex.LineNumber, sut.Raised(ex))
        );
    }



    [Fact]
    public async Task GetField_by_index_past_the_record_raises_the_library_exception_across_the_seam()
    {
        using var sut = CreateReader("PMT,ACC1\n", hasHeaderRecord: false, isPolymorphic: false);
        ICsvRecordReader seam = sut;
        Assert.True(await seam.ReadAsync());

        var ex = Assert.Throws<CsvDataException>(() => seam.GetField(5));

        Assert.Equal
        (
            (CsvDataErrorKind.MissingField, 1, true),
            (ex.Kind, ex.LineNumber, sut.Raised(ex))
        );
    }



    [Fact]
    public async Task GetField_by_index_within_the_record_returns_the_field_across_the_seam()
    {
        using var sut = CreateReader("PMT,ACC1\n", hasHeaderRecord: false, isPolymorphic: false);
        ICsvRecordReader seam = sut;
        Assert.True(await seam.ReadAsync());

        Assert.Equal("ACC1", seam.GetField(1));
    }



    [Fact]
    public async Task A_name_based_Discriminator_set_without_a_header_record_fails_the_run_before_reading()
    {
        var reader = Source("PMT,ACC1,100\n");
        var sut = new CsvExtractor<CsvExtractorDiscriminatorTests.LedgerRow>(reader)
        {
            HasHeaderRecord = false,
            Discriminator = ByName(),
        };

        var ex = await Assert.ThrowsAsync<InvalidOperationException>(() => DrainAsync(sut));

        Assert.Equal
        (
            "A Discriminator that selects its column by ColumnName requires HasHeaderRecord = true; use ColumnIndex without a header row.",
            ex.Message
        );
        Assert.Equal("PMT,ACC1,100", await reader.ReadLineAsync());
    }



    [Fact]
    public async Task A_Discriminator_with_a_negative_ColumnIndex_set_through_the_setter_fails_the_run_before_reading()
    {
        var reader = Source("PMT,ACC1,100\n");
        var sut = new CsvExtractor<CsvExtractorDiscriminatorTests.LedgerRow>(reader)
        {
            HasHeaderRecord = false,
            Discriminator = new CsvDiscriminator<CsvExtractorDiscriminatorTests.LedgerRow> { ColumnIndex = -1 },
        };

        var ex = await Assert.ThrowsAsync<InvalidOperationException>(() => DrainAsync(sut));

        Assert.Equal
        (
            "A Discriminator that selects its column by ColumnIndex requires a non-negative ColumnIndex.",
            ex.Message
        );
        Assert.Equal("PMT,ACC1,100", await reader.ReadLineAsync());
    }



    [Theory]
    [InlineData(null)]
    [InlineData("")]
    public void Setting_a_null_or_empty_Delimiter_on_a_loader_fails_immediately(string? value)
    {
        var sut = new CsvLoader<PersonRecord>(new StreamWriter(new MemoryStream()));

        var ex = Assert.Throws<ArgumentException>(() => sut.Delimiter = value!);

        Assert.Equal
        (
            ("value", true, ","),
            (ex.ParamName, ex.Message.StartsWith("Delimiter must not be null or empty.", StringComparison.Ordinal), sut.Delimiter)
        );
    }



    [Theory]
    [InlineData(null)]
    [InlineData("")]
    public void Setting_a_null_or_empty_NewLine_on_a_loader_fails_immediately(string? value)
    {
        var sut = new CsvLoader<PersonRecord>(new StreamWriter(new MemoryStream()));

        var ex = Assert.Throws<ArgumentException>(() => sut.NewLine = value!);

        Assert.Equal
        (
            ("value", true, "\r\n"),
            (ex.ParamName, ex.Message.StartsWith("NewLine must not be null or empty.", StringComparison.Ordinal), sut.NewLine)
        );
    }



    [Fact]
    public void Setting_a_non_empty_Delimiter_and_NewLine_on_a_loader_keeps_them()
    {
        var sut = new CsvLoader<PersonRecord>(new StreamWriter(new MemoryStream()))
        {
            Delimiter = "|",
            NewLine = "\n",
        };

        Assert.Equal(("|", "\n"), (sut.Delimiter, sut.NewLine));
    }
}
