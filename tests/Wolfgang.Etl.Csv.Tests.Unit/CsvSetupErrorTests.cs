using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Wolfgang.Etl.Abstractions;
using Xunit;

namespace Wolfgang.Etl.Csv.Tests.Unit;

/// <summary>
/// The setup mistakes that reach the caller as standard .NET exceptions rather than as CsvHelper's (#932):
/// a record type that implements <see cref="System.Collections.IEnumerable"/> throws
/// <see cref="InvalidOperationException"/> on every path (by convention, through its attributes, in a
/// discriminator), before the record that needs its layout and without reaching
/// <c>ReadingExceptionOccurred</c> or the <c>ErrorPolicy</c>; a missing field of a row read as object
/// throws <see cref="KeyNotFoundException"/>.
/// </summary>
public sealed class CsvSetupErrorTests
{
    private const string Csv = "X\r\na\r\n";

    private const string RowsMessage = "The type Rows cannot be mapped to columns because it implements IEnumerable.";

    private const string AttributedRowsMessage = "The type AttributedRows cannot be mapped to columns because it implements IEnumerable.";



    public interface IRow
    {
    }



    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public async Task Reading_a_collection_record_type_by_convention_throws_InvalidOperationException(bool hasHeaderRecord)
    {
        var exception = await Assert.ThrowsAsync<InvalidOperationException>
        (
            () => CsvParityIo.ReadAsync(Csv, new CsvExtractorOptions<Rows> { HasHeaderRecord = hasHeaderRecord })
        );

        Assert.Equal(RowsMessage, exception.Message);
    }



    [Fact]
    public async Task Reading_a_collection_record_type_by_convention_reaches_neither_ReadingExceptionOccurred_nor_the_ErrorPolicy()
    {
        // A policy that skips every bad record: the run still aborts, so the policy was not consulted.
        var seen = new List<CsvReadingExceptionInfo>();
        using var reader = CsvParityIo.Reader(Csv);
        var options = new CsvExtractorOptions<Rows> { HasHeaderRecord = false };
        var sut = new CsvExtractor<Rows>(reader, options) { ErrorPolicy = _ => ItemErrorAction.Skip };
#pragma warning disable CS0618 // The deprecated observation callback sees only bad records, and this is a setup mistake.
        sut.ReadingExceptionOccurred = seen.Add;
#pragma warning restore CS0618

        _ = await Assert.ThrowsAsync<InvalidOperationException>(async () => await sut.ExtractAsync().ToListAsync());

        Assert.Empty(seen);
    }



    [Fact]
    public async Task Reading_a_collection_record_type_with_column_attributes_throws_InvalidOperationException()
    {
        var exception = await Assert.ThrowsAsync<InvalidOperationException>
        (
            () => CsvParityIo.ReadAsync(Csv, new CsvExtractorOptions<AttributedRows>())
        );

        Assert.Equal(AttributedRowsMessage, exception.Message);
    }



    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public async Task Writing_a_collection_record_type_by_convention_throws_InvalidOperationException_before_anything_is_written(bool hasHeaderRecord)
    {
        var (exception, written) = await WriteFailureAsync(new CsvLoaderOptions<Rows> { HasHeaderRecord = hasHeaderRecord }, new Rows { "a" });

        Assert.Equal
        (
            (RowsMessage, string.Empty),
            (exception.Message, written)
        );
    }



    [Fact]
    public async Task Writing_a_collection_record_type_with_column_attributes_throws_InvalidOperationException()
    {
        var exception = await Assert.ThrowsAsync<InvalidOperationException>
        (
            () => CsvParityIo.WriteAsync(new CsvLoaderOptions<AttributedRows>(), new AttributedRows { "a" })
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
    public async Task Reading_a_discriminated_row_of_a_collection_type_throws_InvalidOperationException()
    {
        var discriminator = new CsvDiscriminatorBuilder<IRow>("X")
            .Map<Rows>("a")
            .Build();

        var exception = await Assert.ThrowsAsync<InvalidOperationException>
        (
            () => CsvParityIo.ReadAsync(Csv, new CsvExtractorOptions<IRow> { Discriminator = discriminator })
        );

        Assert.Equal(RowsMessage, exception.Message);
    }



    [Fact]
    public async Task Writing_a_discriminated_record_of_a_collection_type_throws_InvalidOperationException_after_the_records_before_it()
    {
        var discriminator = new CsvDiscriminatorBuilder<IRow>("X")
            .Map<Cell>("c")
            .Map<Rows>("a")
            .Build();

        var (exception, written) = await WriteFailureAsync
        (
            new CsvLoaderOptions<IRow> { Discriminator = discriminator },
            new Cell { X = "c" },
            new Rows { "a" }
        );

        Assert.Equal
        (
            (RowsMessage, "c\r\n"),
            (exception.Message, written)
        );
    }



    [Fact]
    public async Task Writing_a_record_declared_as_object_whose_runtime_type_is_a_collection_throws_InvalidOperationException()
    {
        var (exception, written) = await WriteFailureAsync
        (
            new CsvLoaderOptions<object> { HasHeaderRecord = false },
            new Cell { X = "c" },
            new List<int> { 1 }
        );

        Assert.Equal
        (
            ("The type List`1 cannot be mapped to columns because it implements IEnumerable.", "c\r\n"),
            (exception.Message, written)
        );
    }



    [Fact]
    public async Task A_collection_type_whose_base_type_has_column_maps_is_still_written_through_the_base_layout()
    {
        var options = new CsvLoaderOptions<Cell>
        {
            HasHeaderRecord = false,
            ColumnMaps = new[] { new CsvColumnMap("X") },
            Discriminator = new CsvDiscriminatorBuilder<Cell>("X")
                .Map<CellRows>("r")
                .Build(),
        };

        var written = await CsvParityIo.WriteAsync(options, new CellRows { X = "r" });

        Assert.Equal("r\r\n", written);
    }



    [Fact]
    public async Task A_discriminator_mapping_set_directly_throws_the_collection_type_failure_as_the_builder_and_the_options_do()
    {
        // #1015: the direct Mapping used to wrap the layout's exception in TargetInvocationException.
        var discriminator = new CsvDiscriminator<IRow>
        {
            ColumnName = "X",
            Mapping = new Dictionary<string, Type>(StringComparer.Ordinal) { ["a"] = typeof(AttributedRows) },
        };

        var direct = await Assert.ThrowsAnyAsync<Exception>
        (
            () => CsvParityIo.ReadAsync(Csv, new CsvExtractorOptions<IRow> { Discriminator = discriminator })
        );
        var builder = Assert.ThrowsAny<Exception>(() => new CsvDiscriminatorBuilder<IRow>("X").Map<AttributedRows>("a"));
        var options = await Assert.ThrowsAnyAsync<Exception>
        (
            () => CsvParityIo.ReadAsync(Csv, new CsvExtractorOptions<AttributedRows>())
        );

        Assert.Equal
        (
            new[] { (typeof(InvalidOperationException), AttributedRowsMessage) },
            new[] { direct, builder, options }
                .Select(e => (e.GetType(), e.Message))
                .Distinct()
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



    private static async Task<(InvalidOperationException Exception, string Written)> WriteFailureAsync<T>(CsvLoaderOptions<T> options, params T[] items)
        where T : notnull
    {
        using var stream = new MemoryStream();
        InvalidOperationException exception;
        using (var writer = new StreamWriter(stream, CsvParityIo.Utf8NoBom, 1024, leaveOpen: true))
        {
            var sut = new CsvLoader<T>(writer, options);
            exception = await Assert.ThrowsAsync<InvalidOperationException>(() => sut.LoadAsync(items.ToAsyncEnumerable()));
        }

        return (exception, CsvParityIo.Utf8NoBom.GetString(stream.ToArray()));
    }



    [ExcludeFromCodeCoverage]
    public class Cell : IRow
    {
        public string? X { get; set; }
    }



    [ExcludeFromCodeCoverage]
    public sealed class CellRows : Cell, IEnumerable<string>
    {
        public IEnumerator<string> GetEnumerator() => Enumerable.Empty<string>().GetEnumerator();



        IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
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
