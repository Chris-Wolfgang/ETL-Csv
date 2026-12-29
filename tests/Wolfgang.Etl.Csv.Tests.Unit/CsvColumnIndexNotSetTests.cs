using System;
using System.Diagnostics.CodeAnalysis;
using System.Reflection;
using Wolfgang.Etl.Csv.Binding;
using Xunit;

namespace Wolfgang.Etl.Csv.Tests.Unit;

// #960: "no column index" has one name, CsvColumnMap.IndexNotSet, and nothing accepts an index below it.
public class CsvColumnIndexNotSetTests
{
    [Fact]
    public void IndexNotSet_is_minus_one_and_the_default_everywhere()
    {
        Assert.Equal
        (
            (-1, -1, -1),
            (CsvColumnMap.IndexNotSet, new CsvColumnMap("Id").Index, new CsvColumnAttribute().Index)
        );
    }



    [Theory]
    [InlineData(-1)]
    [InlineData(0)]
    [InlineData(7)]
    public void A_column_map_accepts_IndexNotSet_or_a_column_index(int index)
    {
        Assert.Equal(index, new CsvColumnMap("Id") { Index = index }.Index);
    }



    [Theory]
    [InlineData(-2)]
    [InlineData(int.MinValue)]
    public void A_column_map_rejects_an_index_below_IndexNotSet(int index)
    {
        var ex = Assert.Throws<ArgumentOutOfRangeException>(() => new CsvColumnMap("Id") { Index = index });

        Assert.Equal
        (
            ("value", (object?)index, true),
            (ex.ParamName, ex.ActualValue, ex.Message.StartsWith(IndexMessage, StringComparison.Ordinal))
        );
    }



    [Theory]
    [InlineData(-1)]
    [InlineData(0)]
    [InlineData(7)]
    public void A_CsvColumn_attribute_accepts_IndexNotSet_or_a_column_index(int index)
    {
        Assert.Equal(index, new CsvColumnAttribute { Index = index }.Index);
    }



    [Theory]
    [InlineData(-2)]
    [InlineData(int.MinValue)]
    public void A_CsvColumn_attribute_rejects_an_index_below_IndexNotSet(int index)
    {
        var ex = Assert.Throws<ArgumentOutOfRangeException>(() => new CsvColumnAttribute { Index = index });

        Assert.Equal
        (
            ("value", (object?)index, true),
            (ex.ParamName, ex.ActualValue, ex.Message.StartsWith(IndexMessage, StringComparison.Ordinal))
        );
    }



    [Fact]
    public void A_CsvColumn_index_below_IndexNotSet_fails_when_the_layout_is_built()
    {
        var ex = Assert.Throws<InvalidOperationException>(() => CsvRecordBindings.FromAttributes(typeof(NegativeIndex)));

        Assert.Equal
        (
            (NegativeIndexMessage, typeof(CustomAttributeFormatException)),
            (ex.Message, ex.InnerException?.GetType())
        );
    }



    [Fact]
    public void A_CsvColumn_index_below_IndexNotSet_fails_when_the_schema_is_read()
    {
        var ex = Assert.Throws<InvalidOperationException>(() => CsvSchema.For<NegativeIndex>());

        Assert.Equal(NegativeIndexMessage, ex.Message);
    }



    [Fact]
    public void A_schema_column_with_a_name_and_IndexNotSet_binds_by_name()
    {
        var schema = new CsvSchemaBuilder<Row>()
            .Column(r => r.Id, name: "ident", index: CsvColumnMap.IndexNotSet)
            .Build();

        var column = Assert.Single(schema.Columns);

        Assert.Equal
        (
            ("ident", CsvColumnMap.IndexNotSet),
            (column.Name, column.Index)
        );
    }



    private const string IndexMessage = "Index must be IndexNotSet (-1, bind by name) or a non-negative column index.";



    private static string NegativeIndexMessage =>
        $"[CsvColumn] index -2 on property 'Id' of type '{typeof(NegativeIndex).FullName}' is not valid; use IndexNotSet (-1, bind by name) or a non-negative column index.";



    [ExcludeFromCodeCoverage]
    public sealed record Row(int Id);



    [ExcludeFromCodeCoverage]
    public sealed class NegativeIndex
    {
        [CsvColumn(Index = -2)]
        public int Id { get; set; }
    }
}
