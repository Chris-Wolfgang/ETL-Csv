using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.Linq;
using CsvHelper;
using CsvHelper.Configuration;
using Xunit;

namespace Wolfgang.Etl.Csv.Tests.Unit;

// Regression tests for the thorough-review findings on class-map building (#809, #810, #815).
public class CsvClassMapFactoryRegressionTests
{
    [Fact]
    public void A_cached_attribute_map_is_not_mutated_when_a_run_registers_it()
    {
        var map = CsvClassMapFactory.GetMap<NamedOnly>()!;
        var before = Snapshot(map);

        new CsvContext(new CsvConfiguration(CultureInfo.InvariantCulture)).RegisterClassMap(map);

        Assert.Equal(before, Snapshot(map));
    }



    [Fact]
    public void A_cached_runtime_map_is_not_mutated_when_a_run_registers_it()
    {
        var columnMaps = new[] { new CsvColumnMap(nameof(NamedOnly.First)), new CsvColumnMap(nameof(NamedOnly.Second)) { Index = 1 } };
        var map = CsvClassMapFactory.BuildFromColumnMaps<NamedOnly>(columnMaps);
        var before = Snapshot(map);

        new CsvContext(new CsvConfiguration(CultureInfo.InvariantCulture)).RegisterClassMap(map);

        Assert.Equal(before, Snapshot(map));
    }



    [Fact]
    public void Column_maps_bind_the_most_derived_declaration_of_a_new_shadowed_property()
    {
        var map = CsvClassMapFactory.BuildFromColumnMaps<Shadowing>(new[] { new CsvColumnMap(nameof(Shadowing.Id)) { Index = 0 } });

        var member = Assert.Single(map.MemberMaps).Data.Member!;

        Assert.Equal(typeof(Shadowing), member.DeclaringType);
    }



    [Fact]
    public void Column_maps_ignore_overloaded_indexers_on_the_record_type()
    {
        var map = CsvClassMapFactory.BuildFromColumnMaps<WithIndexers>(new[] { new CsvColumnMap(nameof(WithIndexers.Value)) { Index = 0 } });

        Assert.Equal(nameof(WithIndexers.Value), Assert.Single(map.MemberMaps).Data.Member!.Name);
    }



    [Fact]
    public void Two_CsvColumn_attributes_with_the_same_index_are_rejected()
    {
        var ex = Assert.Throws<InvalidOperationException>(() => CsvClassMapFactory.GetMap<DuplicateIndex>());

        Assert.Contains("Duplicate [CsvColumn] index 2", ex.Message, StringComparison.Ordinal);
    }



    [Fact]
    public void Two_CsvColumn_attributes_with_the_same_name_are_rejected()
    {
        var ex = Assert.Throws<InvalidOperationException>(() => CsvClassMapFactory.GetMap<DuplicateName>());

        Assert.Contains("Duplicate [CsvColumn] name 'Code'", ex.Message, StringComparison.Ordinal);
    }



    [Fact]
    public void An_ignored_property_does_not_count_as_a_duplicate()
    {
        Assert.NotNull(CsvClassMapFactory.GetMap<IgnoredDuplicate>());
    }



    [Fact]
    public void Two_column_maps_with_the_same_name_are_rejected()
    {
        var columnMaps = new[]
        {
            new CsvColumnMap(nameof(NamedOnly.First)) { Name = "Code" },
            new CsvColumnMap(nameof(NamedOnly.Second)) { Name = "Code" },
        };

        var ex = Assert.Throws<ArgumentException>(() => CsvClassMapFactory.BuildFromColumnMaps<NamedOnly>(columnMaps));

        Assert.Contains("Duplicate column name 'Code'", ex.Message, StringComparison.Ordinal);
    }



    private static List<string> Snapshot(ClassMap map) =>
        map.MemberMaps
            .Select(m => $"{m.Data.Member!.Name}|{string.Join(",", m.Data.Names)}|{m.Data.TypeConverter?.GetType().Name}")
            .ToList();



    [ExcludeFromCodeCoverage]
    public record NamedOnly
    {
        [CsvColumn(Name = "A")]
        public string First { get; set; } = string.Empty;

        public string Second { get; set; } = string.Empty;
    }



    [ExcludeFromCodeCoverage]
    public class ShadowBase
    {
        public object? Id { get; set; }
    }



    [ExcludeFromCodeCoverage]
    public class Shadowing : ShadowBase
    {
        public new int Id { get; set; }
    }



    [ExcludeFromCodeCoverage]
    public class WithIndexers
    {
        public string Value { get; set; } = string.Empty;

        public string this[int index] => index.ToString(CultureInfo.InvariantCulture) + Value;

        public string this[string key] => key;
    }



    [ExcludeFromCodeCoverage]
    public record DuplicateIndex
    {
        [CsvColumn(Index = 2)]
        public string A { get; set; } = string.Empty;

        [CsvColumn(Index = 2)]
        public string B { get; set; } = string.Empty;
    }



    [ExcludeFromCodeCoverage]
    public record DuplicateName
    {
        [CsvColumn(Name = "Code")]
        public string A { get; set; } = string.Empty;

        [CsvColumn(Name = "Code")]
        public string B { get; set; } = string.Empty;
    }



    [ExcludeFromCodeCoverage]
    public record IgnoredDuplicate
    {
        [CsvColumn(Index = 0)]
        public string A { get; set; } = string.Empty;

        [CsvIgnore]
        [CsvColumn(Index = 0)]
        public string B { get; set; } = string.Empty;
    }
}
