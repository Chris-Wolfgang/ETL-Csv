using System;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using Wolfgang.Etl.Csv.Binding;
using Xunit;

namespace Wolfgang.Etl.Csv.Tests.Unit;

/// <summary>
/// Pins the settings <see cref="CsvRecordBindings"/> gives each member of a layout, for both the
/// attribute path and the runtime <see cref="CsvColumnMap"/> path.
/// </summary>
public class CsvRecordBindingsSettingsTests
{
    [Fact]
    public void FromAttributes_when_the_type_has_no_attributes_returns_null()
    {
        Assert.Null(CsvRecordBindings.FromAttributes(typeof(UnattributedRecord)));
    }



    [Fact]
    public void FromAttributes_when_the_only_attribute_is_CsvIgnore_ignores_that_property()
    {
        var binding = CsvRecordBindings.FromAttributes(typeof(IgnoreOnlyRecord));

        Assert.NotNull(binding);
        Assert.True(Member(binding, nameof(IgnoreOnlyRecord.Secret)).Ignore);
        Assert.False(Member(binding, nameof(IgnoreOnlyRecord.Visible)).Ignore);
    }



    [Fact]
    public void FromAttributes_when_a_property_has_CsvIgnore_and_CsvColumn_ignores_it_without_renaming()
    {
        var binding = CsvRecordBindings.FromAttributes(typeof(IgnoreAndColumnRecord));

        var member = Member(binding!, nameof(IgnoreAndColumnRecord.Both));
        Assert.True(member.Ignore);
        Assert.False(member.IsNameSet);
    }



    [Fact]
    public void FromAttributes_when_the_only_attributes_are_CsvColumn_applies_index_name_and_format()
    {
        var binding = CsvRecordBindings.FromAttributes(typeof(ColumnOnlyRecord));

        Assert.NotNull(binding);

        var first = Member(binding, nameof(ColumnOnlyRecord.First));
        Assert.True(first.IsIndexSet);
        Assert.Equal(0, first.Index);

        var second = Member(binding, nameof(ColumnOnlyRecord.Second));
        Assert.True(second.IsIndexSet);
        Assert.Equal(1, second.Index);
        Assert.Equal("yyyy-MM-dd", second.Format);

        var named = Member(binding, nameof(ColumnOnlyRecord.Named));
        Assert.True(named.IsNameSet);
        Assert.Equal("renamed", named.Name);
    }



    [Fact]
    public void FromAttributes_when_CsvColumn_has_an_empty_name_and_format_applies_neither()
    {
        var binding = CsvRecordBindings.FromAttributes(typeof(EmptyColumnSettingsRecord));

        var empty = Member(binding!, nameof(EmptyColumnSettingsRecord.EmptySettings));
        Assert.False(empty.IsNameSet);
        Assert.False(empty.IsIndexSet);
        Assert.Null(empty.Format);

        var bare = Member(binding!, nameof(EmptyColumnSettingsRecord.NoSettings));
        Assert.False(bare.IsNameSet);
        Assert.Null(bare.Format);
    }



    [Fact]
    public void FromColumnMaps_applies_index_zero()
    {
        var binding = CsvRecordBindings.FromColumnMaps
        (
            typeof(ProbeRecord),
            new[]
            {
                new CsvColumnMap(nameof(ProbeRecord.A)) { Index = 0 },
            }
        );

        var member = Member(binding, nameof(ProbeRecord.A));
        Assert.True(member.IsIndexSet);
        Assert.Equal(0, member.Index);
    }



    [Fact]
    public void FromColumnMaps_applies_a_non_empty_format_only()
    {
        var binding = CsvRecordBindings.FromColumnMaps
        (
            typeof(ProbeRecord),
            new[]
            {
                new CsvColumnMap(nameof(ProbeRecord.A)) { Index = 0, Format = "yyyy" },
                new CsvColumnMap(nameof(ProbeRecord.B)) { Index = 1, Format = "" },
                new CsvColumnMap(nameof(ProbeRecord.C)) { Index = 2 },
            }
        );

        Assert.Equal("yyyy", Member(binding, nameof(ProbeRecord.A)).Format);
        Assert.Null(Member(binding, nameof(ProbeRecord.B)).Format);
        Assert.Null(Member(binding, nameof(ProbeRecord.C)).Format);
    }



    [Fact]
    public void FromColumnMaps_without_index_ignores_a_null_or_empty_name()
    {
        var binding = CsvRecordBindings.FromColumnMaps
        (
            typeof(ProbeRecord),
            new[]
            {
                new CsvColumnMap(nameof(ProbeRecord.A)),
                new CsvColumnMap(nameof(ProbeRecord.B)) { Name = "" },
            }
        );

        Assert.False(Member(binding, nameof(ProbeRecord.A)).IsNameSet);
        Assert.False(Member(binding, nameof(ProbeRecord.B)).IsNameSet);
    }



    [Fact]
    public void FromColumnMaps_when_index_zero_is_used_twice_throws()
    {
        var ex = Assert.Throws<ArgumentException>
        (
            () => CsvRecordBindings.FromColumnMaps
            (
                typeof(ProbeRecord),
                new[]
                {
                    new CsvColumnMap(nameof(ProbeRecord.A)) { Index = 0 },
                    new CsvColumnMap(nameof(ProbeRecord.B)) { Index = 0 },
                }
            )
        );

        Assert.Equal("columnMaps", ex.ParamName);
        Assert.StartsWith
        (
            "Duplicate column index 0 on property 'B' (already bound by 'A').",
            ex.Message,
            StringComparison.Ordinal
        );
    }



    [Fact]
    public void FromColumnMaps_when_the_list_is_empty_reports_the_parameter_and_message()
    {
        var ex = Assert.Throws<ArgumentException>
        (
            () => CsvRecordBindings.FromColumnMaps(typeof(ProbeRecord), Array.Empty<CsvColumnMap>())
        );

        Assert.Equal("columnMaps", ex.ParamName);
        Assert.StartsWith("columnMaps must contain at least one entry.", ex.Message, StringComparison.Ordinal);
    }



    [Fact]
    public void FromColumnMaps_when_a_property_is_unknown_names_it_and_the_type()
    {
        var ex = Assert.Throws<ArgumentException>
        (
            () => CsvRecordBindings.FromColumnMaps
            (
                typeof(ProbeRecord),
                new[]
                {
                    new CsvColumnMap("Missing") { Index = 0 },
                }
            )
        );

        Assert.StartsWith
        (
            $"Property 'Missing' was not found on type '{typeof(ProbeRecord).FullName}'.",
            ex.Message,
            StringComparison.Ordinal
        );
    }



    private static CsvMemberBinding Member(CsvRecordBinding binding, string propertyName) =>
        binding.Members.Single(m => string.Equals(m.Property.Name, propertyName, StringComparison.Ordinal));



    [ExcludeFromCodeCoverage] // test POCO: only its metadata is read, never an instance
    public sealed record UnattributedRecord
    {
        public string Value { get; set; } = string.Empty;
    }



    [ExcludeFromCodeCoverage] // test POCO: only its metadata is read, never an instance
    public sealed record IgnoreOnlyRecord
    {
        [CsvIgnore]
        public string Secret { get; set; } = string.Empty;



        public string Visible { get; set; } = string.Empty;
    }



    [ExcludeFromCodeCoverage] // test POCO: only its metadata is read, never an instance
    public sealed record IgnoreAndColumnRecord
    {
        [CsvIgnore]
        [CsvColumn(Name = "renamed")]
        public string Both { get; set; } = string.Empty;
    }



    [ExcludeFromCodeCoverage] // test POCO: only its metadata is read, never an instance
    public sealed record ColumnOnlyRecord
    {
        [CsvColumn(Index = 0)]
        public string First { get; set; } = string.Empty;



        [CsvColumn(Index = 1, Format = "yyyy-MM-dd")]
        public DateTime Second { get; set; }



        [CsvColumn(Name = "renamed")]
        public string Named { get; set; } = string.Empty;
    }



    [ExcludeFromCodeCoverage] // test POCO: only its metadata is read, never an instance
    public sealed record EmptyColumnSettingsRecord
    {
        [CsvColumn(Name = "", Format = "")]
        public string EmptySettings { get; set; } = string.Empty;



        [CsvColumn]
        public string NoSettings { get; set; } = string.Empty;
    }



    [ExcludeFromCodeCoverage] // test POCO: only its metadata is read, never an instance
    public sealed record ProbeRecord
    {
        public string A { get; set; } = string.Empty;



        public string B { get; set; } = string.Empty;



        public string C { get; set; } = string.Empty;
    }
}
