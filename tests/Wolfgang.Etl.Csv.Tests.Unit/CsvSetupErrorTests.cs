using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Threading.Tasks;
using Xunit;

namespace Wolfgang.Etl.Csv.Tests.Unit;

/// <summary>
/// The setup mistakes that reach the caller as standard .NET exceptions rather than as CsvHelper's (#932):
/// a collection record type throws <see cref="InvalidOperationException"/> where it threw CsvHelper's
/// <c>ConfigurationException</c> (its attributes, a discriminator's <c>Map</c>), and still reports the
/// <see cref="CsvDataException"/> it always did where a record is read or written by convention; a missing
/// field of a row read as object throws <see cref="KeyNotFoundException"/>.
/// </summary>
public sealed class CsvSetupErrorTests
{
    private const string Csv = "X\r\na\r\n";

    private const string AttributedRowsMessage = "The record type AttributedRows is a collection; a record type must have properties that map to columns.";



    public interface IRow
    {
    }



    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public async Task Reading_a_collection_record_type_by_convention_still_reports_the_CsvDataException_it_always_did(bool hasHeaderRecord)
    {
        var error = await Assert.ThrowsAsync<CsvDataException>
        (
            () => ReadAsync(new CsvExtractorOptions<Rows> { HasHeaderRecord = hasHeaderRecord })
        );

        Assert.Equal
        (
            (CsvDataErrorKind.Other, "The record could not be read.", -1, -1, (string?)null, (string?)null, (Exception?)null),
            (error.Kind, error.Message, error.LineNumber, error.ColumnNumber, error.ColumnName, error.RawRecord, error.InnerException)
        );
    }



    [Fact]
    public async Task Reading_a_collection_record_type_by_convention_still_hands_the_same_error_to_ReadingExceptionOccurred_without_a_location()
    {
        var seen = new List<CsvReadingExceptionInfo>();
        using var reader = CsvParityIo.Reader(Csv);
        var sut = new CsvExtractor<Rows>(reader, new CsvExtractorOptions<Rows> { HasHeaderRecord = false });
#pragma warning disable CS0618 // The deprecated observation callback still sees the failure, as it always did.
        sut.ReadingExceptionOccurred = seen.Add;
#pragma warning restore CS0618

        var error = await Assert.ThrowsAsync<CsvDataException>(async () => await sut.ExtractAsync().ToListAsync());

        var info = Assert.Single(seen);
        Assert.Equal
        (
            (-1, -1, (string?)null, (string?)null, (Exception)error),
            (info.LineNumber, info.ColumnNumber, info.ColumnName, info.ColumnValue, info.Exception)
        );
    }



    [Fact]
    public async Task Reading_a_collection_record_type_with_column_attributes_throws_InvalidOperationException()
    {
        var exception = await Assert.ThrowsAsync<InvalidOperationException>
        (
            () => ReadAsync(new CsvExtractorOptions<AttributedRows>())
        );

        Assert.Equal(AttributedRowsMessage, exception.Message);
    }



    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public async Task Writing_a_collection_record_type_by_convention_still_reports_the_CsvDataException_it_always_did(bool hasHeaderRecord)
    {
        var error = await Assert.ThrowsAsync<CsvDataException>
        (
            () => WriteAsync(new CsvLoaderOptions<Rows> { HasHeaderRecord = hasHeaderRecord }, new Rows { "a" })
        );

        Assert.Equal
        (
            (CsvDataErrorKind.Write, "A record could not be written. (line 1)", 1, -1, (string?)null, (string?)null, (Exception?)null),
            (error.Kind, error.Message, error.LineNumber, error.ColumnNumber, error.ColumnName, error.RawRecord, error.InnerException)
        );
    }



    [Fact]
    public async Task Writing_a_collection_record_type_with_column_attributes_throws_InvalidOperationException()
    {
        var exception = await Assert.ThrowsAsync<InvalidOperationException>
        (
            () => WriteAsync(new CsvLoaderOptions<AttributedRows>(), new AttributedRows { "a" })
        );

        Assert.Equal(AttributedRowsMessage, exception.Message);
    }



    [Fact]
    public void Mapping_a_collection_type_with_column_attributes_in_a_discriminator_throws_InvalidOperationException()
    {
        var builder = new CsvDiscriminatorBuilder<IRow>("X");

        var exception = Assert.Throws<InvalidOperationException>(() => builder.Map<AttributedRows>("a"));

        Assert.Equal(AttributedRowsMessage, exception.Message);
    }



    [Fact]
    public async Task Reading_a_discriminated_row_of_a_collection_type_still_reports_the_CsvDataException_it_always_did()
    {
        var discriminator = new CsvDiscriminatorBuilder<IRow>("X")
            .Map<Rows>("a")
            .Build();

        var error = await Assert.ThrowsAsync<CsvDataException>
        (
            () => ReadAsync(new CsvExtractorOptions<IRow> { Discriminator = discriminator })
        );

        Assert.Equal
        (
            (CsvDataErrorKind.Other, "The record could not be read.", -1, (Exception?)null),
            (error.Kind, error.Message, error.LineNumber, error.InnerException)
        );
    }



    [Fact]
    public async Task Writing_a_discriminated_record_of_a_collection_type_still_reports_the_CsvDataException_it_always_did()
    {
        var discriminator = new CsvDiscriminatorBuilder<IRow>("X")
            .Map<Rows>("a")
            .Build();

        var error = await Assert.ThrowsAsync<CsvDataException>
        (
            () => WriteAsync<IRow>(new CsvLoaderOptions<IRow> { Discriminator = discriminator }, new Rows { "a" })
        );

        Assert.Equal
        (
            (CsvDataErrorKind.Write, "A record could not be written. (line 1)", (Exception?)null),
            (error.Kind, error.Message, error.InnerException)
        );
    }



    [Fact]
    public async Task A_discriminator_mapping_set_directly_wraps_the_collection_type_failure_as_it_wraps_every_layout_failure()
    {
        var discriminator = new CsvDiscriminator<IRow>
        {
            ColumnName = "X",
            Mapping = new Dictionary<string, Type>(StringComparer.Ordinal) { ["a"] = typeof(AttributedRows) },
        };

        var exception = await Assert.ThrowsAsync<TargetInvocationException>
        (
            () => ReadAsync(new CsvExtractorOptions<IRow> { Discriminator = discriminator })
        );

        Assert.Equal
        (
            (typeof(InvalidOperationException), AttributedRowsMessage),
            (exception.InnerException?.GetType(), exception.InnerException?.Message)
        );
    }



    [Fact]
    public async Task A_missing_field_read_through_the_indexer_of_a_row_read_as_object_throws_KeyNotFoundException()
    {
        var row = (IDictionary<string, object?>)Assert.Single(await CsvParityIo.ReadAsync<object>(Csv));

        var exception = Assert.Throws<KeyNotFoundException>(() => row["Other"]);

        Assert.Equal("FastDynamicObject does not contain a definition for 'Other'.", exception.Message);
    }



    [Fact]
    public async Task A_missing_field_read_as_a_dynamic_member_of_a_row_read_as_object_throws_KeyNotFoundException()
    {
        dynamic row = Assert.Single(await CsvParityIo.ReadAsync<object>(Csv));

        var exception = Assert.Throws<KeyNotFoundException>(() => (object?)row.Other);

        Assert.Equal("FastDynamicObject does not contain a definition for 'Other'.", exception.Message);
    }



    private static async Task ReadAsync<T>(CsvExtractorOptions<T> options)
        where T : notnull
    {
        using var reader = CsvParityIo.Reader(Csv);
        var sut = new CsvExtractor<T>(reader, options);

        _ = await sut.ExtractAsync().ToListAsync();
    }



    private static async Task WriteAsync<T>(CsvLoaderOptions<T> options, T item)
        where T : notnull
    {
        using var writer = new StreamWriter(new MemoryStream());
        var sut = new CsvLoader<T>(writer, options);

        await sut.LoadAsync(new[] { item }.ToAsyncEnumerable());
    }



    [ExcludeFromCodeCoverage]
    public sealed class Rows : List<string>, IRow
    {
    }



    [ExcludeFromCodeCoverage]
    public sealed class AttributedRows : List<string>, IRow
    {
        [CsvColumn("X")]
        public string? X { get; set; }
    }
}
