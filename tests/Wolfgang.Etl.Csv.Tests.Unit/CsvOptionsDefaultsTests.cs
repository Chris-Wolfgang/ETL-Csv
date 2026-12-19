using System;
using System.IO;
using System.Text;
using Wolfgang.Etl.Abstractions;
using Wolfgang.Etl.Csv.Tests.Unit.TestModels;
using Xunit;

namespace Wolfgang.Etl.Csv.Tests.Unit;

/// <summary>
/// Guards the options records' defaults against the base-class defaults they inherit.
/// </summary>
/// <remarks>
/// <see cref="CsvExtractorOptions{TRecord}.MaxRecordCount"/> and
/// <see cref="CsvLoaderOptions{TRecord}.MaxRecordCount"/> are deprecated aliases that forward to
/// <c>MaximumItemCount</c> on the <see cref="ExtractorOptions"/> / <see cref="LoaderOptions"/> base
/// records; the CSV records declare no default of their own. These tests compare a constructed stage
/// against a fresh base record, so a changed default in Wolfgang.Etl.Abstractions passes, and a default
/// restated on the CSV side that drifts from the base fails.
/// </remarks>
public class CsvOptionsDefaultsTests
{
    private static StreamReader Reader() => new(new MemoryStream(Encoding.UTF8.GetBytes("A,B\r\n1,2\r\n")));


    private static StreamWriter Writer() => new(new MemoryStream());


    [Fact]
    public void Extractor_constructed_with_empty_options_keeps_the_base_defaults()
    {
        using var reader = Reader();

        var defaults = new ExtractorOptions();

        var sut = new CsvExtractor<PersonRecord>(reader, new CsvExtractorOptions<PersonRecord>());

        Assert.Equal(defaults.MaximumItemCount, sut.MaximumItemCount);
        Assert.Equal(defaults.SkipItemCount, sut.SkipItemCount);
        Assert.Equal(defaults.ReportingInterval, sut.ReportingInterval);
        Assert.Equal(1, sut.InitialRecordIndex);
    }


    [Fact]
    public void Loader_constructed_with_empty_options_keeps_the_base_defaults()
    {
        using var writer = Writer();

        var defaults = new LoaderOptions();

        var sut = new CsvLoader<PersonRecord>(writer, new CsvLoaderOptions<PersonRecord>());

        Assert.Equal(defaults.MaximumItemCount, sut.MaximumItemCount);
        Assert.Equal(defaults.SkipItemCount, sut.SkipItemCount);
        Assert.Equal(defaults.ReportingInterval, sut.ReportingInterval);
    }


    [Fact]
    public void Loader_constructed_without_options_keeps_the_base_defaults()
    {
        using var writer = Writer();
        var defaults = new LoaderOptions();

        var sut = new CsvLoader<PersonRecord>(writer);

        Assert.Equal(defaults.MaximumItemCount, sut.MaximumItemCount);
        Assert.Equal(defaults.SkipItemCount, sut.SkipItemCount);
        Assert.Equal(defaults.ReportingInterval, sut.ReportingInterval);
    }


    [Fact]
    public void Extractor_constructed_without_options_keeps_the_base_defaults()
    {
        using var reader = Reader();

        var defaults = new ExtractorOptions();

        var sut = new CsvExtractor<PersonRecord>(reader);

        Assert.Equal(defaults.MaximumItemCount, sut.MaximumItemCount);
        Assert.Equal(defaults.SkipItemCount, sut.SkipItemCount);
        Assert.Equal(defaults.ReportingInterval, sut.ReportingInterval);
        Assert.Equal(1, sut.InitialRecordIndex);
    }


    [Fact]
    public void Options_records_default_to_skipping_blank_lines_and_leaving_the_stream_open()
    {
        var extractorOptions = new CsvExtractorOptions<PersonRecord>();
        var loaderOptions = new CsvLoaderOptions<PersonRecord>();

        Assert.True(extractorOptions.IgnoreBlankLines);
        Assert.True(extractorOptions.LeaveOpen);
        Assert.True(loaderOptions.LeaveOpen);
    }


    [Fact]
    public void ExtractorOptions_InitialRecordIndex_accepts_one()
    {
        var options = new CsvExtractorOptions<PersonRecord> { InitialRecordIndex = 1 };

        Assert.Equal(1, options.InitialRecordIndex);
    }


    [Fact]
    public void ExtractorOptions_InitialRecordIndex_below_one_reports_the_value_and_message()
    {
        var ex = Assert.Throws<ArgumentOutOfRangeException>
        (
            () => new CsvExtractorOptions<PersonRecord> { InitialRecordIndex = 0 }
        );

        Assert.Equal(0, ex.ActualValue);
        Assert.StartsWith("InitialRecordIndex must be 1 or greater.", ex.Message, StringComparison.Ordinal);
    }
}
