using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Numerics;
using System.Runtime.InteropServices;
using CsvHelper;
using CsvHelper.Configuration;
using Wolfgang.Etl.Csv.Binding;
using Wolfgang.Etl.Csv.Tests.Unit.Legacy;
using Xunit;

namespace Wolfgang.Etl.Csv.Tests.Unit;

// The library-owned binding model (#931) must lay a type out exactly as CsvHelper 33's auto-mapping did:
// the same columns, numbering, order, nested objects and constructor parameters. These tests compare
// the two directly, so a drift in the port shows up here rather than as a changed file.
public class CsvBindingBuilderTests
{
    public static IEnumerable<object[]> ConventionTypes()
    {
        var types = new[]
        {
            typeof(Scalars),
            typeof(DerivedScalars),
            typeof(Shadowing),
            typeof(WithReference),
            typeof(Outer),
            typeof(Node),
            typeof(MutualA),
            typeof(ObjectProperty),
            typeof(Collections),
            typeof(Point),
            typeof(Order),
            typeof(Wrapper),
            typeof(WithStructParameter),
            typeof(PointHolder),
            typeof(WithIndexer),
            typeof(Coord),
            typeof(AccessorShapes),
            typeof(ShadowValue),
            typeof(Holder),
            typeof(Envelope),
            typeof(TwoMiddles),
            typeof(Loop),
            typeof(Blob),
            typeof(Deep),
        };

        foreach (var type in types)
        {
            yield return new object[] { type, true };
            yield return new object[] { type, false };
        }
    }



    [Theory]
    [MemberData(nameof(ConventionTypes))]
    public void The_convention_layout_matches_CsvHelper_auto_mapping(Type type, bool hasHeaderRecord)
    {
        var expected = Describe(AutoMap(type, hasHeaderRecord));

        var actual = Describe(CsvBindingBuilder.Convention(type, hasHeaderRecord));

        Assert.Equal(expected, actual);
    }



    [Theory]
    [MemberData(nameof(ConventionTypes))]
    public void The_flattened_layout_matches_the_header_CsvHelper_writes(Type type, bool hasHeaderRecord)
    {
        var expected = WriteHeader(type, hasHeaderRecord);

        var actual = CsvBindingBuilder
            .Convention(type, hasHeaderRecord)
            .Flatten()
            .Where(m => m.Member.CanWrite)
            .Select(m => m.Member.Name)
            .ToList();

        Assert.Equal(expected, actual);
    }



    [Fact]
    public void A_collection_record_type_is_rejected_as_CsvHelper_rejected_it_but_with_an_InvalidOperationException_of_its_own()
    {
        _ = Assert.Throws<ConfigurationException>(() => AutoMap(typeof(Rows), hasHeaderRecord: true));

        var actual = Assert.Throws<InvalidOperationException>(() => CsvBindingBuilder.Convention(typeof(Rows), hasHeaderRecord: true));

        Assert.Equal
        (
            "The type Rows cannot be mapped to columns because it implements IEnumerable.",
            actual.Message
        );
    }



    [Fact]
    public void A_constructor_parameter_that_refers_back_to_its_parent_is_rejected_as_CsvHelper_rejected_it()
    {
        var expected = Assert.Throws<InvalidOperationException>(() => AutoMap(typeof(Top), hasHeaderRecord: true));

        var actual = Assert.Throws<InvalidOperationException>(() => CsvBindingBuilder.Convention(typeof(Top), hasHeaderRecord: true));

        Assert.Equal(expected.Message, actual.Message);
    }



    [Fact]
    public void A_type_without_attributes_has_no_attribute_layout()
    {
        Assert.Null(CsvRecordBindings.FromAttributes(typeof(Scalars)));
    }



    [Fact]
    public void An_attribute_layout_is_built_once_per_type()
    {
        Assert.Same(CsvRecordBindings.FromAttributes(typeof(Attributed)), CsvRecordBindings.FromAttributes(typeof(Attributed)));
    }



    [Fact]
    public void Attributes_configure_the_members_they_decorate_in_property_order()
    {
        var binding = CsvRecordBindings.FromAttributes(typeof(Attributed))!;

        Assert.Equal
        (
            new[]
            {
                "Code|Code|False|0|True|False|False||",
                "Amount|Amount|False|1|False|True|False|N2|0",
                "Hidden|Hidden|False|2|False|False|True||",
                "Label|Title|True|3|False|False|False||",
            },
            binding.Configured.Select(m => $"{m.Property.Name}|{m.Name}|{m.IsNameSet}|{m.Index}|{m.IsIndexSet}|{m.Optional}|{m.Ignore}|{m.Format}|{m.Default}")
        );
    }



    [Fact]
    public void An_attribute_on_a_property_the_convention_leaves_out_adds_it_at_the_next_free_index()
    {
        var binding = CsvRecordBindings.FromAttributes(typeof(AttributedCollection))!;

        var member = Assert.Single(binding.Configured);

        Assert.Equal
        (
            "Values|2|False",
            $"{member.Name}|{member.Index}|{member.IsIndexSet}"
        );
    }



    [Fact]
    public void An_attribute_on_a_hidden_base_property_configures_the_member_that_hides_it()
    {
        var binding = CsvRecordBindings.FromAttributes(typeof(AttributedShadowing))!;
        var map = LegacyClassMaps.GetMap<AttributedShadowing>()!;

        Assert.Equal
        (
            new[] { "AttributedShadowing.Id|Key", "AttributedShadowing.Id|Key" },
            new[]
            {
                $"{Assert.Single(binding.Configured).Property.DeclaringType!.Name}.Id|{binding.Configured[0].Name}",
                $"{map.MemberMaps[0].Data.Member!.DeclaringType!.Name}.Id|{map.MemberMaps[0].Data.Names[0]}",
            }
        );
    }



    [Fact]
    public void A_flattened_member_carries_the_nested_objects_that_lead_to_it()
    {
        var flattened = CsvBindingBuilder.Convention(typeof(Outer), hasHeaderRecord: true).Flatten();

        Assert.Equal
        (
            new[] { "Inner.Where.Street", "Inner.Where.City", "Inner.Label", "Tail", "Second.Street", "Second.City" },
            flattened.Select(m => string.Join(".", m.Path.Select(r => r.Property.Name).Concat(new[] { m.Member.Name })))
        );
    }



    [Fact]
    public void Column_maps_bind_only_the_listed_properties_in_order()
    {
        var columnMaps = new[]
        {
            new CsvColumnMap(nameof(Scalars.Age)) { Index = 4 },
            new CsvColumnMap(nameof(Scalars.Name)) { Name = "Full name", Optional = true, Default = "n/a" },
            new CsvColumnMap(nameof(Scalars.When)) { Format = "yyyyMMdd" },
        };

        var binding = CsvRecordBindings.FromColumnMaps(typeof(Scalars), columnMaps);

        Assert.Equal
        (
            new[] { "Age|Age|4|False|False", "Name|Full name|5|True|True", "When|When|6|False|False" },
            binding.Members.Select(m => $"{m.Property.Name}|{m.Name}|{m.Index}|{m.Optional}|{m.IsDefaultSet}")
        );
    }



    [Fact]
    public void Column_maps_are_cached_per_list_and_rebuilt_when_the_list_changes()
    {
        var columnMaps = new List<CsvColumnMap> { new(nameof(Scalars.Name)) };

        var first = CsvRecordBindings.FromColumnMaps(typeof(Scalars), columnMaps);
        var again = CsvRecordBindings.FromColumnMaps(typeof(Scalars), columnMaps);
        columnMaps[0] = new CsvColumnMap(nameof(Scalars.Age));
        var rebuilt = CsvRecordBindings.FromColumnMaps(typeof(Scalars), columnMaps);

        Assert.Equal
        (
            new object[] { true, false, nameof(Scalars.Age) },
            new object[] { ReferenceEquals(first, again), ReferenceEquals(first, rebuilt), Assert.Single(rebuilt.Members).Name }
        );
    }



    [Fact]
    public void Column_maps_must_not_be_null()
    {
        Assert.Throws<ArgumentNullException>(() => CsvRecordBindings.Validate(null!));
    }



    [Fact]
    public void An_attribute_layout_leaves_out_a_collection_no_attribute_names()
    {
        var binding = CsvRecordBindings.FromAttributes(typeof(AttributedWithCollection))!;

        Assert.Equal
        (
            new[] { "Id" },
            binding.Members.Select(m => m.Property.Name)
        );
    }



    [Fact]
    public void Only_a_class_without_a_public_parameterless_constructor_is_built_through_its_constructor()
    {
        var types = new[] { typeof(Scalars), typeof(Order), typeof(Coord), typeof(int), typeof(NoPublicConstructor) };

        Assert.Equal
        (
            new[] { false, true, false, false, false },
            types.Select(CsvBindingBuilder.ShouldUseConstructorParameters)
        );
    }



    [Fact]
    public void The_constructor_with_the_most_parameters_is_chosen()
    {
        var constructor = CsvBindingBuilder.GetConstructorWithMostParameters(typeof(ManyConstructors));

        Assert.Equal(2, constructor.GetParameters().Length);
    }



    [Fact]
    public void A_type_without_a_public_constructor_has_no_constructor_to_choose()
    {
        _ = Assert.Throws<InvalidOperationException>
        (
            () => CsvBindingBuilder.GetConstructorWithMostParameters(typeof(NoPublicConstructor))
        );
    }



    [Fact]
    public void Members_stay_sorted_by_index_as_they_are_added()
    {
        // A type of its own: looking properties up by name can change the order GetProperties returns
        // them in later, and other tests pin the order of the shared types.
        var binding = new CsvRecordBinding(typeof(SortProbe));

        binding.AddMember(new CsvMemberBinding(typeof(SortProbe).GetProperty(nameof(SortProbe.Second))!) { Index = 5 });
        binding.AddMember(new CsvMemberBinding(typeof(SortProbe).GetProperty(nameof(SortProbe.First))!) { Index = 1 });

        Assert.Equal
        (
            new[] { "First", "Second" },
            binding.Members.Select(m => m.Name)
        );
    }



    [Fact]
    public void A_bound_member_reports_its_type_and_access()
    {
        var binding = CsvBindingBuilder.Convention(typeof(AccessorShapes), hasHeaderRecord: true);

        Assert.Equal
        (
            new[] { "ReadOnly|String|False|True", "PrivateSet|Int32|False|True", "WriteOnly|Int32|True|False" },
            binding.Members.Select(m => $"{m.Name}|{m.Type.Name}|{m.CanRead}|{m.CanWrite}")
        );
    }



    [Fact]
    public void A_bound_parameter_reports_its_name_and_the_largest_column_it_reads()
    {
        var binding = CsvBindingBuilder.Convention(typeof(Order), hasHeaderRecord: true);

        Assert.Equal
        (
            new[] { "Id|0|0", "ShipTo|-1|2" },
            binding.Parameters.Select(p => $"{p.Name}|{p.Index}|{p.GetMaxIndex()}")
        );
    }



    [Fact]
    public void A_record_layout_reports_its_constructor_and_the_largest_parameter_column()
    {
        var binding = CsvBindingBuilder.Convention(typeof(Order), hasHeaderRecord: true);

        Assert.Equal
        (
            "2|2",
            $"{binding.Constructor!.GetParameters().Length}|{binding.GetMaxIndex(isParameter: true)}"
        );
    }



    [Fact]
    public void A_nested_object_is_set_on_read_only_through_a_public_setter()
    {
        var binding = CsvBindingBuilder.Convention(typeof(ReadOnlyReference), hasHeaderRecord: true);

        Assert.Equal
        (
            new[] { "Home|False", "Work|True" },
            binding.References.Select(r => $"{r.Property.Name}|{r.CanRead}")
        );
    }



    [Fact]
    public void Each_value_type_the_parser_converts_is_classified_as_a_value()
    {
        var kinds = new[] { typeof(int?), typeof(Shade), typeof(BigInteger), typeof(byte[]), typeof(Type) }
            .Select(CsvConverterKinds.Of);

        Assert.All(kinds, k => Assert.Equal(CsvConverterKind.Value, k));
    }



    private static ClassMap AutoMap(Type type, bool hasHeaderRecord)
    {
        var map = (ClassMap)Activator.CreateInstance(typeof(DefaultClassMap<>).MakeGenericType(type))!;
        map.AutoMap(new CsvContext(new CsvConfiguration(CultureInfo.InvariantCulture) { HasHeaderRecord = hasHeaderRecord }));
        return map;
    }



    private static List<string> WriteHeader(Type type, bool hasHeaderRecord)
    {
        using var writer = new StringWriter(CultureInfo.InvariantCulture);
        using (var csv = new CsvWriter(writer, new CsvConfiguration(CultureInfo.InvariantCulture) { NewLine = "\n", HasHeaderRecord = hasHeaderRecord }))
        {
            csv.WriteHeader(type);
        }

        return writer.ToString().Split(',').Where(s => s.Length > 0).ToList();
    }



    private static List<string> Describe(ClassMap map, string prefix = "")
    {
        var lines = new List<string>();

        foreach (var parameter in map.ParameterMaps)
        {
            var name = parameter.Data.Parameter.Name;
            lines.Add($"{prefix}P:{name}:{parameter.Data.Index}");

            if (parameter.ReferenceMap is not null)
            {
                lines.AddRange(Describe(parameter.ReferenceMap.Data.Mapping, $"{prefix}{name}/ref."));
            }

            if (parameter.ConstructorTypeMap is not null)
            {
                lines.AddRange(Describe(parameter.ConstructorTypeMap, $"{prefix}{name}/ctor."));
            }
        }

        lines.AddRange(map.MemberMaps.Select(m => $"{prefix}M:{m.Data.Member!.DeclaringType!.Name}.{m.Data.Member.Name}:{m.Data.Index}"));

        foreach (var reference in map.ReferenceMaps)
        {
            lines.Add($"{prefix}R:{reference.Data.Member.Name}");
            lines.AddRange(Describe(reference.Data.Mapping, $"{prefix}{reference.Data.Member.Name}."));
        }

        return lines;
    }



    private static List<string> Describe(CsvRecordBinding binding, string prefix = "")
    {
        var lines = new List<string>();

        foreach (var parameter in binding.Parameters)
        {
            var name = parameter.Parameter.Name;
            lines.Add($"{prefix}P:{name}:{parameter.Index}");

            if (parameter.ReferenceBinding is not null)
            {
                lines.AddRange(Describe(parameter.ReferenceBinding, $"{prefix}{name}/ref."));
            }

            if (parameter.ConstructorBinding is not null)
            {
                lines.AddRange(Describe(parameter.ConstructorBinding, $"{prefix}{name}/ctor."));
            }
        }

        lines.AddRange(binding.Members.Select(m => $"{prefix}M:{m.Property.DeclaringType!.Name}.{m.Property.Name}:{m.Index}"));

        foreach (var reference in binding.References)
        {
            lines.Add($"{prefix}R:{reference.Property.Name}");
            lines.AddRange(Describe(reference.Binding, $"{prefix}{reference.Property.Name}."));
        }

        return lines;
    }



    public enum Shade
    {
        Red,
        Green,
    }



    // These types are shapes the binding builder reflects over; their members are read by the builder, not by tests.
    // ReSharper disable NotAccessedPositionalProperty.Global, UnusedAutoPropertyAccessor.Global, UnusedAutoPropertyAccessor.Local



    [ExcludeFromCodeCoverage]
    public class Scalars
    {
        public string Name { get; set; } = string.Empty;
        public int Age { get; set; }
        public DateTime When { get; set; }
        public decimal? Amount { get; set; }
        public Shade Colour { get; set; }
        public Guid Id { get; set; }
        public byte[] Raw { get; set; } = Array.Empty<byte>();
        public Uri? Link { get; set; }
        public Type? Kind { get; set; }
        public BigInteger Big { get; set; }
        public TimeSpan Span { get; set; }
        public DateTimeOffset At { get; set; }
        public char Letter { get; set; }
        public bool Flag { get; set; }
        public double Ratio { get; set; }
        public float Single { get; set; }
        public long Long { get; set; }
        public short Short { get; set; }
        public byte Byte { get; set; }
        public sbyte SByte { get; set; }
        public ushort UShort { get; set; }
        public uint UInt { get; set; }
        public ulong ULong { get; set; }
#if NET8_0_OR_GREATER
        public DateOnly Day { get; set; }
        public TimeOnly Time { get; set; }
#endif
    }



    [ExcludeFromCodeCoverage]
    public class DerivedScalars : Scalars
    {
        public string Extra { get; set; } = string.Empty;
    }



    [ExcludeFromCodeCoverage]
    public class ShadowBase
    {
        public object? Id { get; set; }

        public string Base { get; set; } = string.Empty;
    }



    [ExcludeFromCodeCoverage]
    public class Shadowing : ShadowBase
    {
        public new int Id { get; set; }
    }



    [ExcludeFromCodeCoverage]
    public class Address
    {
        public string Street { get; set; } = string.Empty;
        public string City { get; set; } = string.Empty;
    }



    [ExcludeFromCodeCoverage]
    public class WithReference
    {
        public string Name { get; set; } = string.Empty;
        public Address Home { get; set; } = new();
        public int After { get; set; }
    }



    [ExcludeFromCodeCoverage]
    public class Middle
    {
        public Address Where { get; set; } = new();
        public string Label { get; set; } = string.Empty;
    }



    [ExcludeFromCodeCoverage]
    public class Outer
    {
        public Middle Inner { get; set; } = new();
        public string Tail { get; set; } = string.Empty;
        public Address Second { get; set; } = new();
    }



    [ExcludeFromCodeCoverage]
    public class Node
    {
        public string Name { get; set; } = string.Empty;
        public Node? Next { get; set; }
    }



    [ExcludeFromCodeCoverage]
    public class MutualA
    {
        public MutualB? B { get; set; }
        public string Value { get; set; } = string.Empty;
    }



    [ExcludeFromCodeCoverage]
    public class MutualB
    {
        public MutualA? A { get; set; }
        public string Other { get; set; } = string.Empty;
    }



    [ExcludeFromCodeCoverage]
    public class ObjectProperty
    {
        public object? Anything { get; set; }
        public string Name { get; set; } = string.Empty;
    }



    [ExcludeFromCodeCoverage]
    public class Collections
    {
        public string Name { get; set; } = string.Empty;
        public List<int> Values { get; set; } = new();
        public int[] Array { get; set; } = System.Array.Empty<int>();
        public Dictionary<string, int> Map { get; set; } = new();
        public IEnumerable<string> Sequence { get; set; } = Enumerable.Empty<string>();
        public int After { get; set; }
    }



    [ExcludeFromCodeCoverage]
    public record Point(int X, int Y);



    [ExcludeFromCodeCoverage]
    public record Order(string Id, Address ShipTo);



    [ExcludeFromCodeCoverage]
    public record Wrapper(string Name, Point Where, int After);



    [ExcludeFromCodeCoverage]
    [StructLayout(LayoutKind.Auto)]
    public record struct Coord
    {
        public int X { get; set; }
        public int Y { get; set; }
    }



    [ExcludeFromCodeCoverage]
    public record WithStructParameter(Coord At, string Name);



    [ExcludeFromCodeCoverage]
    public class PointHolder
    {
        public string Name { get; set; } = string.Empty;
        public Point Where { get; set; } = new(0, 0);
    }



    [ExcludeFromCodeCoverage]
    public class WithIndexer
    {
        public string Value { get; set; } = string.Empty;

        public string this[int index] => index.ToString(CultureInfo.InvariantCulture) + Value;

        public string this[string key] => key;
    }



    [ExcludeFromCodeCoverage]
    public class AccessorShapes
    {
        private int _writeOnly;

        public string ReadOnly { get; } = string.Empty;

        public int PrivateSet { get; private set; }

        // A write-only property is the shape under test: the builder must skip it.
#pragma warning disable S2376
        public int WriteOnly
        {
            set => _writeOnly = value;
        }
#pragma warning restore S2376

        public int Peek() => _writeOnly;
    }



    [ExcludeFromCodeCoverage]
    public class ReadOnlyReference
    {
        public Address Home { get; } = new();
        public Address Work { get; set; } = new();
    }



    [ExcludeFromCodeCoverage]
    public class Rows : List<string>
    {
    }



    [ExcludeFromCodeCoverage]
    public record Top(Mid M);



    [ExcludeFromCodeCoverage]
    public class Mid
    {
        public Bottom? B { get; set; }
    }



    [ExcludeFromCodeCoverage]
    public record Bottom(Mid Back);



    [ExcludeFromCodeCoverage]
    public class Attributed
    {
        [CsvColumn(Index = 0)]
        public string Code { get; set; } = string.Empty;

        [CsvColumn(Optional = true, Format = "N2", Default = "0")]
        public decimal Amount { get; set; }

        [CsvIgnore]
        public string Hidden { get; set; } = string.Empty;

        [CsvColumn(Name = "Title")]
        public string Label { get; set; } = string.Empty;
    }



    [ExcludeFromCodeCoverage]
    public class AttributedShadowBase
    {
        [CsvColumn(Name = "Key")]
        public object? Id { get; set; }
    }



    [ExcludeFromCodeCoverage]
    public class AttributedShadowing : AttributedShadowBase
    {
        public new int Id { get; set; }
    }



    [ExcludeFromCodeCoverage]
    public class AttributedCollection
    {
        public string First { get; set; } = string.Empty;

        public string Second { get; set; } = string.Empty;

        [CsvColumn]
        public List<int> Values { get; set; } = new();
    }



    [ExcludeFromCodeCoverage]
    public class AttributedWithCollection
    {
        [CsvColumn(Name = "Key")]
        public string Id { get; set; } = string.Empty;

        public List<int> Tags { get; set; } = new();
    }



    // The base property is a value, so a layout that kept it beside the one that hides it would show it.
    [ExcludeFromCodeCoverage]
    public class ShadowValueBase
    {
        public string Code { get; set; } = string.Empty;
    }



    [ExcludeFromCodeCoverage]
    public class ShadowValue : ShadowValueBase
    {
        public new int Code { get; set; }
    }



    // A nested type with a parameterless constructor binds its properties, not its other constructor.
    [ExcludeFromCodeCoverage]
    public class BothConstructors
    {
        public BothConstructors()
        {
        }



        public BothConstructors(int a, int b)
        {
            A = a;
            B = b;
        }



        public int A { get; set; }

        public int B { get; set; }
    }



    [ExcludeFromCodeCoverage]
    public class Holder
    {
        public BothConstructors Item { get; set; } = new();

        public string Name { get; set; } = string.Empty;
    }



    // Wrap has no columns of its own, only a nested object, and is still bound.
    [ExcludeFromCodeCoverage]
    public class Wrap
    {
        public Address Inner { get; set; } = new();
    }



    [ExcludeFromCodeCoverage]
    public class Envelope
    {
        public Wrap Wrapped { get; set; } = new();

        public string Name { get; set; } = string.Empty;
    }



    // The second Middle is bound only if the first one's parents are dropped once it is mapped.
    [ExcludeFromCodeCoverage]
    public class TwoMiddles
    {
        public Middle First { get; set; } = new();

        public Middle Second { get; set; } = new();
    }



    // Hub.Back points back at Loop; it is skipped only while Loop is still among Hub's parents.
    [ExcludeFromCodeCoverage]
    public class Loop
    {
        public Hub Hub { get; set; } = new();

        public string Name { get; set; } = string.Empty;
    }



    [ExcludeFromCodeCoverage]
    public class Hub
    {
        public Address Address { get; set; } = new();

        public Loop? Back { get; set; }
    }



    // byte[] has a public constructor but no parameterless one; it is still a value, not a nested object.
    [ExcludeFromCodeCoverage]
    public record Blob(byte[] Data, string Name);



    [ExcludeFromCodeCoverage]
    public class ManyConstructors
    {
        public ManyConstructors()
        {
        }



        public ManyConstructors(int a, int b)
        {
            A = a;
            B = b;
        }



        public ManyConstructors(int a)
        {
            A = a;
        }



        public int A { get; }

        public int B { get; }
    }



    // Middle starts after a column, so the Address inside it is re-indexed from that column too.
    [ExcludeFromCodeCoverage]
    public class Deep
    {
        public string Name { get; set; } = string.Empty;

        public Middle Inner { get; set; } = new();
    }



    [ExcludeFromCodeCoverage]
    public sealed class SortProbe
    {
        public int First { get; set; }

        public int Second { get; set; }
    }



    // ReSharper disable once ClassCannotBeInstantiated -- a type with no public constructor is the shape under test.
    [ExcludeFromCodeCoverage]
    public sealed class NoPublicConstructor
    {
        private NoPublicConstructor()
        {
        }
    }
}
