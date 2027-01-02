using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Threading.Tasks;
using Wolfgang.Etl.Abstractions;
using Wolfgang.Etl.Csv.Tests.Unit.TestModels;
using Xunit;

namespace Wolfgang.Etl.Csv.Tests.Unit;

/// <summary>
/// Tests for the fluent per-column mapping on the pipeline builders: <c>Column(...)</c> and
/// <c>Schema(...)</c> on <see cref="ICsvExtractorBuilder{T}"/> and <see cref="ICsvLoaderBuilder{T}"/> (#555).
/// </summary>
public sealed class CsvBuilderColumnMappingTests : IDisposable
{
    private static readonly UTF8Encoding Utf8NoBom = new(encoderShouldEmitUTF8Identifier: false);

    private readonly string _tempDir;



    public CsvBuilderColumnMappingTests()
    {
        _tempDir = Path.Combine(Path.GetTempPath(), "etl-csv-column-mapping-tests", Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(_tempDir);
    }



    public void Dispose()
    {
        Directory.Delete(_tempDir, recursive: true);
    }



    [Fact]
    public async Task Column_calls_on_the_extractor_builder_read_renamed_columns()
    {
        using var reader = ReaderOver("given,family,years\r\nAlice,Smith,30\r\n");

        var rows = await ToListAsync
        (
            EtlPipeline
                .Create()
                .CsvExtractor<PersonRecord>(reader)
                .Column(p => p.FirstName, name: "given")
                .Column(p => p.LastName, name: "family")
                .Column(p => p.Age, name: "years")
                .AsAsyncEnumerable()
        );

        Assert.Equal
        (
            new[] { new PersonRecord { FirstName = "Alice", LastName = "Smith", Age = 30 } },
            rows
        );
    }



    [Fact]
    public async Task Column_calls_on_the_extractor_builder_read_a_path_source()
    {
        var path = Path.Combine(_tempDir, "people.csv");
        File.WriteAllText(path, "given,family,years\r\nBob,Jones,41\r\n");

        var rows = await ToListAsync
        (
            EtlPipeline
                .Create()
                .CsvExtractor<PersonRecord>(path)
                .Column(p => p.FirstName, name: "given")
                .Column(p => p.LastName, name: "family")
                .Column(p => p.Age, name: "years")
                .AsAsyncEnumerable()
        );

        Assert.Equal
        (
            new[] { new PersonRecord { FirstName = "Bob", LastName = "Jones", Age = 41 } },
            rows
        );
    }



    [Fact]
    public async Task Column_with_an_index_binds_by_position_on_the_extractor_builder()
    {
        using var reader = ReaderOver("Smith,30,Alice\r\n");

        var rows = await ToListAsync
        (
            EtlPipeline
                .Create()
                .CsvExtractor<PersonRecord>(reader)
                .HasHeaderRecord(false)
                .Column(p => p.FirstName, index: 2)
                .Column(p => p.LastName, index: 0)
                .Column(p => p.Age, index: 1)
                .AsAsyncEnumerable()
        );

        Assert.Equal
        (
            new[] { new PersonRecord { FirstName = "Alice", LastName = "Smith", Age = 30 } },
            rows
        );
    }



    [Fact]
    public async Task Column_calls_on_the_loader_builder_write_the_mapped_header_and_format()
    {
        using var stream = new MemoryStream();
        using var writer = new StreamWriter(stream, Utf8NoBom, 1024, leaveOpen: true);

        await EtlPipeline
            .Create()
            .From(People(new PersonRecord { FirstName = "Alice", LastName = "Smith", Age = 7 }))
            .CsvLoader(writer)
            .Column(p => p.FirstName, name: "given")
            .Column(p => p.Age, name: "years", format: "000")
            .RunAsync();

        writer.Flush();

        Assert.Equal
        (
            "given,years\r\nAlice,007\r\n",
            Utf8NoBom.GetString(stream.ToArray())
        );
    }



    [Fact]
    public async Task Column_calls_on_the_loader_builder_write_a_path_destination()
    {
        var path = Path.Combine(_tempDir, "out.csv");

        await EtlPipeline
            .Create()
            .From(People(new PersonRecord { FirstName = "Bob", LastName = "Jones", Age = 41 }))
            .CsvLoader(path)
            .Column(p => p.LastName, name: "family")
            .RunAsync();

        Assert.Equal
        (
            "family\r\nJones\r\n",
            File.ReadAllText(path)
        );
    }



    [Fact]
    public async Task Schema_on_the_extractor_builder_reads_like_the_schema_on_the_options_record()
    {
        var schema = new CsvSchemaBuilder<PersonRecord>()
            .Column(p => p.FirstName, name: "given")
            .Column(p => p.Age, name: "years")
            .Build();
        using var reader = ReaderOver("given,years\r\nAlice,30\r\n");

        var rows = await ToListAsync
        (
            EtlPipeline
                .Create()
                .CsvExtractor<PersonRecord>(reader)
                .Schema(schema)
                .AsAsyncEnumerable()
        );

        Assert.Equal
        (
            new[] { new PersonRecord { FirstName = "Alice", Age = 30 } },
            rows
        );
    }



    [Fact]
    public async Task Schema_on_the_loader_builder_writes_like_the_schema_on_the_options_record()
    {
        var schema = new CsvSchemaBuilder<PersonRecord>()
            .Column(p => p.Age, name: "years")
            .Build();
        using var stream = new MemoryStream();
        using var writer = new StreamWriter(stream, Utf8NoBom, 1024, leaveOpen: true);

        await EtlPipeline
            .Create()
            .From(People(new PersonRecord { FirstName = "Alice", Age = 30 }))
            .CsvLoader(writer)
            .Schema(schema)
            .RunAsync();

        writer.Flush();

        Assert.Equal
        (
            "years\r\n30\r\n",
            Utf8NoBom.GetString(stream.ToArray())
        );
    }



    [Fact]
    public void Column_after_Schema_on_the_extractor_builder_throws_at_the_call()
    {
        using var reader = ReaderOver("FirstName\r\n");
        var builder = EtlPipeline
            .Create()
            .CsvExtractor<PersonRecord>(reader)
            .Schema(CsvSchema.For<PersonRecord>());

        Assert.Throws<InvalidOperationException>(() => builder.Column(p => p.FirstName));
    }



    [Fact]
    public void Schema_after_Column_on_the_loader_builder_throws_at_the_call()
    {
        using var writer = new StreamWriter(new MemoryStream(), Utf8NoBom);
        var builder = EtlPipeline
            .Create()
            .From(People())
            .CsvLoader(writer)
            .Column(p => p.FirstName);

        Assert.Throws<InvalidOperationException>(() => builder.Schema(CsvSchema.For<PersonRecord>()));
    }



    [Fact]
    public void Column_after_ColumnMaps_on_the_extractor_builder_throws_at_the_call()
    {
        using var reader = ReaderOver("FirstName\r\n");
        var builder = EtlPipeline
            .Create()
            .CsvExtractor<PersonRecord>(reader)
            .ColumnMaps(new[] { new CsvColumnMap(nameof(PersonRecord.FirstName)) });

        Assert.Throws<InvalidOperationException>(() => builder.Column(p => p.FirstName));
    }



    [Fact]
    public void ColumnMaps_after_Column_on_the_loader_builder_throws_at_the_call()
    {
        using var writer = new StreamWriter(new MemoryStream(), Utf8NoBom);
        var builder = EtlPipeline
            .Create()
            .From(People())
            .CsvLoader(writer)
            .Column(p => p.FirstName);

        Assert.Throws<InvalidOperationException>
        (
            () => builder.ColumnMaps(new[] { new CsvColumnMap(nameof(PersonRecord.FirstName)) })
        );
    }



    [Fact]
    public void ColumnMaps_after_Schema_on_the_extractor_builder_throws_at_the_call()
    {
        using var reader = ReaderOver("FirstName\r\n");
        var builder = EtlPipeline
            .Create()
            .CsvExtractor<PersonRecord>(reader)
            .Schema(CsvSchema.For<PersonRecord>());

        Assert.Throws<InvalidOperationException>
        (
            () => builder.ColumnMaps(new[] { new CsvColumnMap(nameof(PersonRecord.FirstName)) })
        );
    }



    [Fact]
    public void Column_on_a_builder_over_a_caller_supplied_extractor_throws_at_the_call()
    {
        using var reader = ReaderOver("FirstName\r\n");
#pragma warning disable CS0618 // the caller-supplied-instance overload is deprecated (#340)
        var builder = EtlPipeline
            .Create()
            .CsvExtractor(new CsvExtractor<PersonRecord>(reader));
#pragma warning restore CS0618

        var ex = Assert.Throws<InvalidOperationException>(() => builder.Column(p => p.FirstName));

        Assert.Contains("caller-supplied extractor", ex.Message, StringComparison.Ordinal);
    }



    [Fact]
    public void Schema_on_a_builder_over_a_caller_supplied_loader_throws_at_the_call()
    {
        using var writer = new StreamWriter(new MemoryStream(), Utf8NoBom);
#pragma warning disable CS0618 // the caller-supplied-instance overload is deprecated (#340)
        var builder = EtlPipeline
            .Create()
            .From(People())
            .CsvLoader(new CsvLoader<PersonRecord>(writer));
#pragma warning restore CS0618

        var ex = Assert.Throws<InvalidOperationException>(() => builder.Schema(CsvSchema.For<PersonRecord>()));

        Assert.Contains("caller-supplied loader", ex.Message, StringComparison.Ordinal);
    }



    [Fact]
    public void A_property_mapped_twice_through_Column_is_reported_when_the_pipeline_is_composed()
    {
        using var reader = ReaderOver("a,b\r\n");
        var builder = EtlPipeline
            .Create()
            .CsvExtractor<PersonRecord>(reader)
            .Column(p => p.FirstName, name: "a")
            .Column(p => p.FirstName, name: "b");

        Assert.Throws<InvalidOperationException>(() => builder.AsAsyncEnumerable());
    }



    [Fact]
    public async Task A_property_mapped_twice_through_Column_on_the_loader_builder_fails_the_run()
    {
        using var writer = new StreamWriter(new MemoryStream(), Utf8NoBom);
        var builder = EtlPipeline
            .Create()
            .From(People())
            .CsvLoader(writer)
            .Column(p => p.FirstName, index: 0)
            .Column(p => p.FirstName, index: 1);

        var ex = await Assert.ThrowsAsync<InvalidOperationException>(() => builder.RunAsync());

        Assert.Contains("Duplicate column map for property 'FirstName'", ex.Message, StringComparison.Ordinal);
    }



    [Fact]
    public void Column_with_a_blank_name_throws_at_the_call_naming_the_parameter()
    {
        using var reader = ReaderOver("FirstName\r\n");
        var builder = EtlPipeline
            .Create()
            .CsvExtractor<PersonRecord>(reader);

        var ex = Assert.Throws<ArgumentException>(() => builder.Column(p => p.FirstName, name: " "));

        Assert.Equal("name", ex.ParamName);
    }



    [Fact]
    public void Schema_built_for_another_record_type_throws_at_the_call()
    {
        using var writer = new StreamWriter(new MemoryStream(), Utf8NoBom);
        var builder = EtlPipeline
            .Create()
            .From(People())
            .CsvLoader(writer);
        var other = CsvSchema.For<IndexedRecord>();

        var ex = Assert.Throws<ArgumentException>(() => builder.Schema(other));

        Assert.Equal("schema", ex.ParamName);
    }



    [Fact]
    public void Schema_with_null_throws_ArgumentNullException()
    {
        using var reader = ReaderOver("FirstName\r\n");
        var builder = EtlPipeline
            .Create()
            .CsvExtractor<PersonRecord>(reader);

        var ex = Assert.Throws<ArgumentNullException>(() => builder.Schema(null!));

        Assert.Equal("schema", ex.ParamName);
    }



    [Fact]
    public async Task Column_after_the_extractor_pipeline_is_composed_throws()
    {
        using var reader = ReaderOver("FirstName,LastName,Age\r\n");
        var builder = EtlPipeline
            .Create()
            .CsvExtractor<PersonRecord>(reader);
        await ToListAsync(builder.AsAsyncEnumerable());

        Assert.Throws<InvalidOperationException>(() => builder.Column(p => p.FirstName));
    }



    private static StreamReader ReaderOver(string text) => new(new MemoryStream(Utf8NoBom.GetBytes(text)), Utf8NoBom);



    private static async IAsyncEnumerable<PersonRecord> People(params PersonRecord[] people)
    {
        foreach (var person in people)
        {
            await Task.Yield();
            yield return person;
        }
    }



    private static async Task<List<PersonRecord>> ToListAsync(IAsyncEnumerable<PersonRecord> source)
    {
        var list = new List<PersonRecord>();
        await foreach (var item in source)
        {
            list.Add(item);
        }

        return list;
    }
}
