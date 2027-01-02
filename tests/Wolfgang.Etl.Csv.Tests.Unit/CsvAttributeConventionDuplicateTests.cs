using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using Wolfgang.Etl.Csv.Binding;
using Xunit;

namespace Wolfgang.Etl.Csv.Tests.Unit;

/// <summary>
/// The duplicate check of the attribute layout covers the members the attributes leave to the
/// convention (#989): a [CsvColumn] name that is another property's name, or a [CsvColumn] index that
/// is another property's position, is rejected instead of binding one column to two properties.
/// </summary>
public sealed class CsvAttributeConventionDuplicateTests
{
    private const string NameMessage =
        "Duplicate column name 'B' on property 'B' of type 'Wolfgang.Etl.Csv.Tests.Unit.CsvAttributeConventionDuplicateTests+NameCollision' (already bound by [CsvColumn] on 'A').";

    private const string IndexMessage =
        "Duplicate column index 0 on property 'Extra' of type 'Wolfgang.Etl.Csv.Tests.Unit.CsvAttributeConventionDuplicateTests+IndexCollision' (its position by convention; already bound by [CsvColumn] on 'Id').";



    [Fact]
    public void A_CsvColumn_name_that_is_another_propertys_name_is_rejected()
    {
        var exception = Assert.Throws<InvalidOperationException>(() => CsvRecordBindings.FromAttributes(typeof(NameCollision)));

        Assert.Equal(NameMessage, exception.Message);
    }



    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public async Task Reading_a_type_whose_CsvColumn_name_is_another_propertys_name_throws_InvalidOperationException(bool hasHeaderRecord)
    {
        var exception = await Assert.ThrowsAsync<InvalidOperationException>
        (
            () => CsvParityIo.ReadAsync("B\r\nx\r\n", new CsvExtractorOptions<NameCollision> { HasHeaderRecord = hasHeaderRecord })
        );

        Assert.Equal(NameMessage, exception.Message);
    }



    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public async Task Writing_a_type_whose_CsvColumn_name_is_another_propertys_name_throws_InvalidOperationException(bool hasHeaderRecord)
    {
        var exception = await Assert.ThrowsAsync<InvalidOperationException>
        (
            () => CsvParityIo.WriteAsync(new CsvLoaderOptions<NameCollision> { HasHeaderRecord = hasHeaderRecord }, new NameCollision { A = "a", B = "b" })
        );

        Assert.Equal(NameMessage, exception.Message);
    }



    [Fact]
    public void A_CsvColumn_name_that_is_the_name_of_a_CsvColumn_property_with_no_name_is_rejected()
    {
        var exception = Assert.Throws<InvalidOperationException>(() => CsvRecordBindings.FromAttributes(typeof(NameCollisionWithOptional)));

        Assert.StartsWith("Duplicate column name 'B' on property 'B' ", exception.Message, StringComparison.Ordinal);
    }



    [Fact]
    public void A_CsvColumn_index_that_is_another_propertys_position_is_rejected()
    {
        var exception = Assert.Throws<InvalidOperationException>(() => CsvRecordBindings.FromAttributes(typeof(IndexCollision)));

        Assert.Equal(IndexMessage, exception.Message);
    }



    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public async Task Reading_a_type_whose_CsvColumn_index_is_another_propertys_position_throws_InvalidOperationException(bool hasHeaderRecord)
    {
        var exception = await Assert.ThrowsAsync<InvalidOperationException>
        (
            () => CsvParityIo.ReadAsync("x,1\r\n", new CsvExtractorOptions<IndexCollision> { HasHeaderRecord = hasHeaderRecord })
        );

        Assert.Equal(IndexMessage, exception.Message);
    }



    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public async Task Writing_a_type_whose_CsvColumn_index_is_another_propertys_position_throws_InvalidOperationException(bool hasHeaderRecord)
    {
        var exception = await Assert.ThrowsAsync<InvalidOperationException>
        (
            () => CsvParityIo.WriteAsync(new CsvLoaderOptions<IndexCollision> { HasHeaderRecord = hasHeaderRecord }, new IndexCollision { Extra = "x", Id = 1 })
        );

        Assert.Equal(IndexMessage, exception.Message);
    }



    [Fact]
    public void An_ignored_property_named_like_a_CsvColumn_name_is_not_a_duplicate()
    {
        Assert.NotNull(CsvRecordBindings.FromAttributes(typeof(IgnoredNameCollision)));
    }



    [Fact]
    public void An_ignored_property_whose_position_is_a_CsvColumn_index_is_not_a_duplicate()
    {
        Assert.NotNull(CsvRecordBindings.FromAttributes(typeof(IgnoredIndexCollision)));
    }



    [Fact]
    public async Task A_CsvColumn_index_that_matches_the_propertys_own_position_still_round_trips()
    {
        var item = new NoCollision { Id = 7, Name = "seven" };

        var actual = await CsvParityIo.RoundTripAsync(item);

        Assert.Equal(item.Id, actual.Id);
        Assert.Equal(item.Name, actual.Name);
    }



    [ExcludeFromCodeCoverage]
    public record NameCollision
    {
        [CsvColumn(Name = "B")]
        public string A { get; set; } = string.Empty;

        public string B { get; set; } = string.Empty;
    }



    [ExcludeFromCodeCoverage]
    public record NameCollisionWithOptional
    {
        [CsvColumn(Name = "B")]
        public string A { get; set; } = string.Empty;

        [CsvColumn(Optional = true)]
        public string B { get; set; } = string.Empty;
    }



    // Extra takes position 0 by convention, the column Id's [CsvColumn] index names.
    [ExcludeFromCodeCoverage]
    public record IndexCollision
    {
        public string Extra { get; set; } = string.Empty;

        [CsvColumn(Index = 0)]
        public int Id { get; set; }
    }



    [ExcludeFromCodeCoverage]
    public record IgnoredNameCollision
    {
        [CsvColumn(Name = "B")]
        public string A { get; set; } = string.Empty;

        [CsvIgnore]
        public string B { get; set; } = string.Empty;
    }



    [ExcludeFromCodeCoverage]
    public record IgnoredIndexCollision
    {
        [CsvIgnore]
        public string Extra { get; set; } = string.Empty;

        [CsvColumn(Index = 0)]
        public int Id { get; set; }
    }



    [ExcludeFromCodeCoverage]
    public record NoCollision
    {
        [CsvColumn(Index = 0)]
        public int Id { get; set; }

        public string Name { get; set; } = string.Empty;
    }
}
