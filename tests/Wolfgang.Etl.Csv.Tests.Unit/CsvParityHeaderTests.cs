using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using Xunit;

namespace Wolfgang.Etl.Csv.Tests.Unit;

/// <summary>
/// Engine parity (#933): how the header binds to the record type — missing, extra, reordered and
/// duplicate columns, rows wider or narrower than the header, and optional columns with defaults set
/// through <see cref="CsvColumnAttribute"/> or a <see cref="CsvSchema"/>. Every expectation is what the
/// library does today.
/// </summary>
public sealed class CsvParityHeaderTests
{
    [Fact]
    public async Task Columns_bind_by_name_in_any_order()
    {
        var rows = await CsvParityIo.ReadAsync<Row>("Count,Name\r\n7,a\r\n");

        Assert.Equal(new Row { Name = "a", Count = 7 }, Assert.Single(rows));
    }



    [Fact]
    public async Task An_extra_column_is_ignored()
    {
        var rows = await CsvParityIo.ReadAsync<Row>("Name,Extra,Count\r\na,x,7\r\n");

        Assert.Equal(new Row { Name = "a", Count = 7 }, Assert.Single(rows));
    }



    [Fact]
    public async Task A_missing_column_fails_on_the_header_and_names_the_column()
    {
        var error = await CsvParityIo.ReadFailureAsync<Row>("Name\r\na\r\n");

        Assert.Equal(CsvDataErrorKind.MissingHeader, error.Kind);
        Assert.Equal("Count", error.ColumnName);
        Assert.Equal(1, error.LineNumber);
        Assert.Equal(-1, error.ColumnNumber);
    }



    [Fact]
    public async Task Every_missing_column_is_named()
    {
        var error = await CsvParityIo.ReadFailureAsync<Row>("Other\r\na\r\n");

        Assert.Equal("Name, Count", error.ColumnName);
    }



    [Fact]
    public async Task A_duplicate_column_binds_its_first_occurrence()
    {
        var rows = await CsvParityIo.ReadAsync<Row>("Name,Count,Name\r\nfirst,7,second\r\n");

        Assert.Equal(new Row { Name = "first", Count = 7 }, Assert.Single(rows));
    }



    [Fact]
    public async Task A_row_wider_than_the_header_reads_without_error()
    {
        var rows = await CsvParityIo.ReadAsync<Row>("Name,Count\r\na,7,surplus,more\r\n");

        Assert.Equal(new Row { Name = "a", Count = 7 }, Assert.Single(rows));
    }



    [Fact]
    public async Task A_row_narrower_than_the_header_is_a_missing_field()
    {
        var error = await CsvParityIo.ReadFailureAsync<Row>("Name,Count\r\na\r\n");

        Assert.Equal(CsvDataErrorKind.MissingField, error.Kind);
        Assert.Equal(2, error.LineNumber);
        Assert.Equal(2, error.ColumnNumber);
        Assert.Equal("Count", error.ColumnName);
    }



    [Fact]
    public async Task A_header_only_file_yields_no_records()
    {
        var rows = await CsvParityIo.ReadAsync<Row>("Name,Count\r\n");

        Assert.Empty(rows);
    }



    [Fact]
    public async Task An_empty_file_yields_no_records_and_no_header_error()
    {
        var rows = await CsvParityIo.ReadAsync<Row>(string.Empty);

        Assert.Empty(rows);
    }



    [Fact]
    public async Task Without_a_header_columns_bind_by_position_in_property_order()
    {
        var rows = await CsvParityIo.ReadAsync
        (
            "a,7\r\n",
            new CsvExtractorOptions<Row> { HasHeaderRecord = false }
        );

        Assert.Equal(new Row { Name = "a", Count = 7 }, Assert.Single(rows));
    }



    [Fact]
    public async Task Absent_optional_columns_take_their_Default_or_the_type_default()
    {
        var rows = await CsvParityIo.ReadAsync<OptionalRow>("Name\r\na\r\n");

        Assert.Equal(new OptionalRow { Name = "a", Code = "42", Count = 0, Note = null }, Assert.Single(rows));
    }



    [Fact]
    public async Task Present_but_empty_optional_columns_take_their_Default_or_stay_empty()
    {
        var rows = await CsvParityIo.ReadAsync<OptionalRow>("Name,Code,Count,Note\r\na,,0,\r\n");

        Assert.Equal(new OptionalRow { Name = "a", Code = "42", Count = 0, Note = string.Empty }, Assert.Single(rows));
    }



    [Fact]
    public async Task Optional_columns_that_have_a_value_keep_it()
    {
        var rows = await CsvParityIo.ReadAsync<OptionalRow>("Name,Code,Count,Note\r\na,c,5,n\r\n");

        Assert.Equal(new OptionalRow { Name = "a", Code = "c", Count = 5, Note = "n" }, Assert.Single(rows));
    }



    [Fact]
    public async Task A_Default_without_Optional_does_not_excuse_an_absent_column()
    {
        var error = await CsvParityIo.ReadFailureAsync<DefaultOnlyRow>("Name\r\na\r\n");

        Assert.Equal(CsvDataErrorKind.MissingHeader, error.Kind);
        Assert.Equal("Code", error.ColumnName);
    }



    [Fact]
    public async Task A_Default_without_Optional_fills_an_empty_field()
    {
        var rows = await CsvParityIo.ReadAsync<DefaultOnlyRow>("Name,Code\r\na,\r\n");

        Assert.Equal(new DefaultOnlyRow { Name = "a", Code = "9" }, Assert.Single(rows));
    }



    [Theory]
    [InlineData("Name\r\na\r\n", 42)]
    [InlineData("Name,Count\r\na,\r\n", 42)]
    [InlineData("Name,Count\r\na,7\r\n", 7)]
    public async Task A_Default_on_a_non_string_property_is_converted_to_the_property_type(string text, int expected)
    {
        var rows = await CsvParityIo.ReadAsync<NumericDefaultRow>(text);

        Assert.Equal(new NumericDefaultRow { Name = "a", Count = expected }, Assert.Single(rows));
    }



    [Fact]
    public async Task A_Default_is_converted_with_the_column_Format()
    {
        var rows = await CsvParityIo.ReadAsync<FormattedDefaultRow>("Name\r\na\r\n");

        Assert.Equal(new FormattedDefaultRow { Name = "a", Born = new DateTime(1970, 2, 1) }, Assert.Single(rows));
    }



    [Fact]
    public async Task A_Default_that_does_not_convert_fails_the_row_with_a_conversion_error()
    {
        var ex = await Assert.ThrowsAsync<CsvDataException>(() => CsvParityIo.ReadAsync<BadDefaultRow>("Name\r\na\r\n"));

        Assert.Equal(CsvDataErrorKind.Conversion, ex.Kind);
    }



    [Fact]
    public async Task A_schema_optional_column_with_a_default_behaves_like_the_attribute()
    {
        var schema = new CsvSchemaBuilder<Row>()
            .Column(r => r.Name, optional: true, @default: "anon")
            .Column(r => r.Count)
            .Build();

        var rows = await CsvParityIo.ReadAsync
        (
            "Count\r\n1\r\n2\r\n",
            new CsvExtractorOptions<Row> { Schema = schema }
        );

        Assert.Equal
        (
            new[] { new Row { Name = "anon", Count = 1 }, new Row { Name = "anon", Count = 2 } },
            rows
        );
    }



    [Fact]
    public async Task A_schema_column_name_replaces_the_property_name_in_the_header()
    {
        var schema = new CsvSchemaBuilder<Row>()
            .Column(r => r.Name, name: "label")
            .Column(r => r.Count, name: "n")
            .Build();

        var text = await CsvParityIo.WriteAsync(new CsvLoaderOptions<Row> { Schema = schema }, new Row { Name = "a", Count = 1 });
        var rows = await CsvParityIo.ReadAsync(text, new CsvExtractorOptions<Row> { Schema = schema });

        Assert.Equal("label,n\r\na,1\r\n", text);
        Assert.Equal(new Row { Name = "a", Count = 1 }, Assert.Single(rows));
    }



    // These rows are bound by the CSV engine through reflection, so accessors no test calls are still used.
    // ReSharper disable UnusedAutoPropertyAccessor.Global



    [ExcludeFromCodeCoverage]
    public sealed record Row
    {
        public string Name { get; init; } = string.Empty;



        public int Count { get; init; }
    }



    [ExcludeFromCodeCoverage]
    public sealed record OptionalRow
    {
        public string Name { get; init; } = string.Empty;



        [CsvColumn(Optional = true, Default = "42")]
        public string Code { get; init; } = string.Empty;



        [CsvColumn(Optional = true)]
        public int Count { get; init; }



        [CsvColumn(Optional = true)]
        public string? Note { get; init; }
    }



    [ExcludeFromCodeCoverage]
    public sealed record DefaultOnlyRow
    {
        public string Name { get; init; } = string.Empty;



        [CsvColumn(Default = "9")]
        public string Code { get; init; } = string.Empty;
    }



    [ExcludeFromCodeCoverage]
    public sealed record NumericDefaultRow
    {
        public string Name { get; init; } = string.Empty;



        [CsvColumn(Optional = true, Default = "42")]
        public int Count { get; init; }
    }



    [ExcludeFromCodeCoverage]
    public sealed record FormattedDefaultRow
    {
        public string Name { get; init; } = string.Empty;



        [CsvColumn(Optional = true, Format = "dd/MM/yyyy", Default = "01/02/1970")]
        public DateTime Born { get; init; }
    }



    [ExcludeFromCodeCoverage]
    public sealed record BadDefaultRow
    {
        public string Name { get; init; } = string.Empty;



        [CsvColumn(Optional = true, Default = "not-a-number")]
        public int Count { get; init; }
    }
}
