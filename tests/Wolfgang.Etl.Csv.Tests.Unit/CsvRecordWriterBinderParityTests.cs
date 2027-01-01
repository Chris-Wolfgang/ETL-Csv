using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics.CodeAnalysis;
using System.Dynamic;
using System.Globalization;
using System.IO;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using Wolfgang.Etl.Csv.Binding;
using Wolfgang.Etl.Csv.Engine;
using Wolfgang.Etl.Csv.Tests.Unit.Legacy;
using Xunit;

namespace Wolfgang.Etl.Csv.Tests.Unit;

// The library's write binder (#931) must write records exactly as CsvHelper 33's class maps did. Each
// scenario writes the same records twice through the writer seam, once through CsvHelper's class maps
// (Legacy/LegacyRecordWriter, the binding the library used before) and once through the library's writer
// and binder, and compares everything a caller can observe: the text, every failure (kind,
// message, line, column, inner exception) and every field offered to ShouldQuote, with its type.
public class CsvRecordWriterBinderParityTests
{
    private static readonly CultureInfo German = CultureInfo.GetCultureInfo("de-DE");

    private static readonly Plain[] PlainRecords =
    {
        new() { Id = 1, Amount = 2.5m, When = new DateTime(2024, 1, 2), Colour = Colour.Blue, Flag = true, Name = "a, \"b\"", Key = Guid.Empty },
        new() { Id = 2, Amount = null, When = default, Colour = Colour.Red, Flag = false, Name = null, Key = Guid.Empty },
        new() { Id = 3, Amount = 1234.5m, Name = "  padded  " },
    };

    private static readonly Dictionary<string, Func<bool, Task<string>>> Scenarios = new(StringComparer.Ordinal)
    {
        ["convention"] = legacy => Run(legacy, PlainRecords),
        ["convention in German"] = legacy => Run(legacy, PlainRecords, culture: German),
        ["trimmed"] = legacy => Run(legacy, PlainRecords, trim: CsvTrimOptions.Trim),
        ["no header"] = legacy => Run(legacy, PlainRecords, header: false),
        ["attributes"] = legacy => Run(legacy, new[] { new Attributed { Code = 5, Amount = 1234.5m, Label = "x", Other = "hidden" }, new Attributed() }),
        ["column maps"] = legacy => Run(legacy, PlainRecords, columns: new[] { new CsvColumnMap("Name") { Name = "label", Index = 0 }, new CsvColumnMap("Id") { Name = "num" }, new CsvColumnMap("When") { Format = "yyyy-MM-dd" }, new CsvColumnMap("Amount") { Format = "0.000" } }),
        ["column maps by index"] = legacy => Run(legacy, PlainRecords, columns: new[] { new CsvColumnMap("Amount") { Index = 0 }, new CsvColumnMap("Id") { Index = 1 } }),
        ["nested references"] = legacy => Run(legacy, new[] { new Outer { Id = 1, Home = new Address { Street = "Main", Zip = 5 }, Tag = new Tag("t", 2) }, new Outer { Id = 2 } }),
        ["constructor records"] = legacy => Run(legacy, new[] { new Positional("x", 1, 2.5m) }),
        ["primitive records"] = legacy => Run(legacy, new[] { 1, 2, -3 }, culture: German),
        ["decimal records"] = legacy => Run(legacy, new[] { 1.5m }, culture: German),
        ["string records"] = legacy => Run(legacy, new[] { "abc" }),
        ["struct records"] = legacy => Run(legacy, new[] { new Point { X = 1, Y = 2 } }),
        ["no properties"] = legacy => Run(legacy, new[] { new Empty(), new Empty() }),
        ["throwing getter"] = legacy => Run(legacy, new[] { new ThrowingGetter { Id = 1 }, new ThrowingGetter { Id = 2, Fail = true } }),
        ["parser exception from a getter"] = legacy => Run(legacy, new[] { new ThrowsParserException() }),
        ["unwritable type member"] = legacy => Run(legacy, new[] { new WithType { Id = 1, Kind = typeof(int) } }),
        ["indexer"] = legacy => Run(legacy, new[] { new WithIndexer { Id = 1 } }),
        ["collection member"] = legacy => Run(legacy, new[] { new WithCollection { Id = 1, Values = new List<int> { 1, 2 } } }),
        ["hidden getters"] = legacy => Run(legacy, new[] { new HiddenGetters { Id = 1 } }),
        ["null class record"] = legacy => Run(legacy, new[] { null!, PlainRecords[0] }),
        ["null interface record"] = legacy => Run(legacy, new ISided[] { new Square(3), null! }),
        ["polymorphic"] = legacy => RunPolymorphic(legacy, new[] { new Derived { Id = 1, Extra = "e" }, new AttributedDerived { Id = 2, Amount = 3.5m, Name = "x" }, new Base { Id = 4 } }, new CsvDiscriminatorBuilder<Base>(0).Map<Derived>("d").Map<AttributedDerived>("a").Map<Base>("b").Build()),
        ["polymorphic reflective"] = legacy => RunPolymorphic(legacy, new Base[] { new Derived { Id = 1, Extra = "e" }, new AttributedDerived { Id = 2, Amount = 3.5m } }, new CsvDiscriminator<Base> { ColumnIndex = 0, Mapping = new Dictionary<string, Type>(StringComparer.Ordinal) { ["d"] = typeof(Derived), ["a"] = typeof(AttributedDerived) } }),
        ["polymorphic through a base layout"] = legacy => RunPolymorphic(legacy, new Base[] { new Derived { Id = 1, Extra = "e" } }, new CsvDiscriminatorBuilder<Base>(0).Map<Derived>("d").Build(), columns: new[] { new CsvColumnMap("Id") { Name = "ident" } }),
        ["polymorphic per-type column maps"] = legacy => RunPolymorphic(legacy, new Base[] { new Derived { Id = 1, Extra = "e" } }, new CsvDiscriminatorBuilder<Base>(0).Map<Derived>("d", new[] { new CsvColumnMap("Id") { Format = "000" } }).Build()),
        ["polymorphic empty per-type column maps"] = legacy => RunPolymorphic(legacy, new Base[] { new Derived { Id = 1, Extra = "e" } }, new CsvDiscriminator<Base> { ColumnIndex = 0, Mapping = new Dictionary<string, Type>(StringComparer.Ordinal) { ["d"] = typeof(Derived) }, PerTypeColumnMaps = new Dictionary<Type, IReadOnlyList<CsvColumnMap>> { [typeof(Derived)] = Array.Empty<CsvColumnMap>() } }),
        ["polymorphic throwing getter"] = legacy => RunPolymorphic(legacy, new[] { new ThrowingGetter { Id = 1 }, new ThrowingGetter { Id = 2, Fail = true } }, new CsvDiscriminatorBuilder<ThrowingGetter>(0).Map<ThrowingGetter>("t").Build()),
        ["polymorphic value types"] = legacy => RunPolymorphic(legacy, new IShape[] { new Square(3) }, new CsvDiscriminatorBuilder<IShape>(0).Map<Square>("s").Build()),
        ["expando records with a header"] = legacy => Run(legacy, new[] { Expando(("Id", 1), ("Name", "a")) }),
        ["expando records"] = legacy => Run(legacy, ExpandoRecords(), header: false),
        ["expando records in German"] = legacy => Run(legacy, ExpandoRecords(), culture: German, header: false),
        ["expando records trimmed"] = legacy => Run(legacy, new[] { Expando(("A", " pad "), ("B", new List<string> { " x " })) }, trim: CsvTrimOptions.Trim, header: false),
        ["expando records with changing keys"] = legacy => Run(legacy, new[] { Expando(("Id", 1), ("Name", "a")), Expando(("Name", "b"), ("Extra", null), ("Id", 2)), Expando() }, header: false),
        ["collection values"] = legacy => Run(legacy, new[] { Expando(("L", new List<int> { 1, 2 }), ("M", new List<decimal> { 1.5m }), ("E", Array.Empty<int>()), ("A", new[] { "x,y", "z" }), ("C", new Collection<int> { 3 }), ("D", new Dictionary<string, object?> { ["k"] = 2.5m, ["n"] = null, ["l"] = new List<int> { 4 } }), ("S", "s")) }, culture: German, header: false),
        ["unwritable collection values"] = legacy => Run(legacy, new[] { Expando(("A", 1), ("H", new HashSet<int> { 1 })), Expando(("A", 1), ("X", Expando(("B", 2)))), Expando(("A", 1), ("N", new object?[] { 1, null })), Expando(("A", 1), ("Q", new ObservableCollection<int> { 1 })) }, header: false),
        ["null expando record"] = legacy => Run(legacy, new[] { Expando(("Id", 1)), null! }, header: false),
        ["dictionary records with a header"] = legacy => Run(legacy, new[] { new Dictionary<string, object> { ["Id"] = 1 } }),
        ["dictionary records"] = legacy => Run(legacy, new[] { new Dictionary<string, object> { ["b"] = 1, ["a"] = "x, y", ["c"] = 2.5 } }, culture: German, header: false),
        ["dictionary interface records"] = legacy => Run(legacy, new IDictionary<string, object>[] { new Dictionary<string, object> { ["Id"] = 1 }, new SortedDictionary<string, object>(StringComparer.Ordinal) { ["b"] = 2, ["a"] = 3 } }, header: false),
        ["dynamic object records"] = legacy => Run(legacy, new[] { new Members { Id = 7 }, new Members { Id = 8, Fail = true } }),
        ["dynamic object records without a header"] = legacy => Run(legacy, new[] { new Members { Id = 7 } }, header: false),
        ["null dynamic object record"] = legacy => Run(legacy, new[] { null!, new Members() }, header: false),
        ["object records"] = legacy => Run(legacy, new object[] { Expando(("Id", 1)), new Dictionary<string, object> { ["Id"] = 2 }, new Members { Id = 3 }, new Address { Street = "s", Zip = 4 }, 5, 1.5m, "text", new List<int> { 6 } }),
        ["object records without a header"] = legacy => Run(legacy, new object[] { new Address { Street = "s", Zip = 4 }, 5 }, culture: German, header: false),
        ["null object record"] = legacy => Run(legacy, new object[] { null!, new Address { Street = "s", Zip = 4 } }, header: false),
        ["polymorphic dynamic records"] = legacy => RunPolymorphic(legacy, new object[] { Expando(("Id", 1)), new Members { Id = 2 }, new Address { Zip = 3 } }, new CsvDiscriminatorBuilder<object>(0).Map<ExpandoObject>("e").Map<Members>("m").Map<Address>("a").Build()),
        ["named collection members"] = legacy => Run(legacy, new[] { new Named<List<int>> { Id = 1, Values = new List<int> { 1, 2 } }, new Named<List<int>> { Id = 2 }, new Named<List<int>> { Id = 3, Values = new List<int>() } }),
        ["named collection members without a header"] = legacy => Run(legacy, new[] { new Named<int[]> { Id = 1, Values = new[] { 4, 5 } } }, header: false),
        ["collection items as text"] = legacy => Run(legacy, new[] { new Named<List<string?>> { Id = 1, Values = new List<string?> { "a,b", " c ", "" } }, new Named<List<string?>> { Id = 2, Values = new List<string?> { "x", null } } }, trim: CsvTrimOptions.Trim),
        ["collection items in German"] = legacy => Run(legacy, new[] { new Named<List<decimal>> { Id = 1, Values = new List<decimal> { 1.5m, 2m } } }, culture: German),
        ["formatted collection member"] = legacy => Run(legacy, new[] { new FormattedValues { Values = new List<DateTime> { new(2024, 1, 2) } } }),
        ["dictionary members"] = legacy => Run(legacy, new[] { new Named<Dictionary<string, object?>> { Id = 1, Values = new Dictionary<string, object?> { ["a"] = 1.5m, ["b"] = null, ["c"] = new List<int> { 7 }, ["d"] = "x, y" } }, new Named<Dictionary<string, object?>> { Id = 2 } }, culture: German),
        ["non-generic dictionary member"] = legacy => Run(legacy, new[] { new Named<IDictionary> { Id = 1, Values = new SortedList { ["a"] = 1, ["b"] = 2.5 } } }),
        ["generic dictionary interface members"] = legacy => Run(legacy, new[] { new Named<IDictionary<string, int>> { Id = 1, Values = new Dictionary<string, int> { ["a"] = 1 } }, new Named<IDictionary<string, int>> { Id = 2, Values = new OnlyGenericDictionary() } }),
        ["interface collection members"] = legacy => Join(() => Run(legacy, new[] { new Named<IEnumerable<int>> { Id = 1, Values = new HashSet<int> { 3 } } }), () => Run(legacy, new[] { new Named<IEnumerable> { Id = 1, Values = "ab" } }), () => Run(legacy, new[] { new Named<ICollection<int>> { Id = 1, Values = new Collection<int> { 5 } } })),
        ["unwritable collection members"] = legacy => Join(() => Run(legacy, new[] { new Named<HashSet<int>> { Id = 1, Values = new HashSet<int> { 1 } }, new Named<HashSet<int>> { Id = 2 } }), () => Run(legacy, new[] { new Named<IReadOnlyList<int>> { Id = 1, Values = new List<int> { 1 } } })),
        ["collection column maps"] = legacy => Join(() => Run(legacy, new[] { new Holder<List<int>> { Id = 1, Values = new List<int> { 2, 3 } } }, columns: new[] { new CsvColumnMap("Values") { Index = 0 }, new CsvColumnMap("Id") }), () => Run(legacy, new[] { new Holder<List<int>> { Id = 1, Values = new List<int> { 2, 3 } } }, columns: new[] { new CsvColumnMap("Id"), new CsvColumnMap("Values") { Name = "v" } })),
        ["null class record with a collection member"] = legacy => Run(legacy, new[] { null!, new Named<List<int>> { Id = 1, Values = new List<int> { 2 } } }),
        ["polymorphic collection members"] = legacy => RunPolymorphic(legacy, new object[] { new Named<List<int>> { Id = 1, Values = new List<int> { 2 } } }, new CsvDiscriminatorBuilder<object>(0).Map<Named<List<int>>>("n").Build()),
    };



    // The intended differences (#932): a record type that implements IEnumerable has no layout, a setup
    // mistake the library throws as InvalidOperationException where CsvHelper's ConfigurationException was
    // reported as the record's CsvDataException. Everything else the scenario logs must still match.
    //
    // The intended difference (#984): a discriminator type with no layout of its own is written with its own
    // convention layout, where CsvHelper wrote it with its base type's layout and dropped its own columns.
    private static readonly Dictionary<string, (string Legacy, string Library)[]> IntendedDifferences = new(StringComparer.Ordinal)
    {
        ["polymorphic through a base layout"] = new[]
        {
            ("field 1 : Int32\ntext:\n1\n", "field e : String\nfield 1 : Int32\ntext:\ne,1\n"),
        },
        ["string records"] = new[]
        {
            ("header failure: " + LegacyWriteFailure(1), "header failure: " + Rejected("String")),
            ("failure: " + LegacyWriteFailure(2), "failure: " + Rejected("String")),
        },
        ["object records"] = new[]
        {
            ("failure: " + LegacyWriteFailure(8), "failure: " + Rejected("String")),
            ("failure: " + LegacyWriteFailure(9), "failure: " + Rejected("List`1")),
        },
        ["expando records with a header"] = new[]
        {
            ("header failure: " + LegacyWriteFailure(1), "header failure: " + Rejected("ExpandoObject")),
        },
        ["dictionary records with a header"] = new[]
        {
            ("header failure: " + LegacyWriteFailure(1), "header failure: " + Rejected("Dictionary`2")),
        },
    };



    public static IEnumerable<object[]> ScenarioNames()
    {
        foreach (var key in Scenarios.Keys)
        {
            yield return new object[] { key };
        }
    }



    [Theory]
    [MemberData(nameof(ScenarioNames))]
    public async Task The_binder_writes_every_scenario_as_CsvHelper_did(string scenario)
    {
        var expected = WithIntendedDifferences(scenario, await Scenarios[scenario](true));
        var actual = await Scenarios[scenario](false);

        Assert.Equal
        (
            expected,
            actual
        );
    }



    // The intended difference (#985): CsvHelper kept the first run's culture on a cached layout, so a later
    // run of the same type converted with it; the library converts every run with that run's own culture.
    [Fact]
    public async Task A_cached_layout_converts_each_run_with_its_own_culture()
    {
        var records = new[] { new PinnedCulture { Amount = 1.5m } };

        var german = await Run(legacy: false, records, culture: German);
        var invariant = await Run(legacy: false, records, culture: CultureInfo.InvariantCulture);

        Assert.Equal
        (
            (
                "field amount : String\nfield 1,5 : Decimal\ntext:\namount\n\"1,5\"\n",
                "field amount : String\nfield 1.5 : Decimal\ntext:\namount\n1.5\n"
            ),
            (german, invariant)
        );
    }



    [Fact]
    public void Dictionaries_and_dynamic_objects_are_recognised()
    {
        Assert.Equal
        (
            (true, true, false),
            (
                CsvRecordBindings.IsDynamic(typeof(Dictionary<string, object>)),
                CsvRecordBindings.IsDynamic(typeof(ExpandoObject)),
                CsvRecordBindings.IsDynamic(typeof(Plain))
            )
        );
    }



    // Replaces the lines of CsvHelper's log that an intended difference changes; each line must be there.
    private static string WithIntendedDifferences(string scenario, string legacy)
    {
        if (!IntendedDifferences.TryGetValue(scenario, out var differences))
        {
            return legacy;
        }

        foreach (var (before, after) in differences)
        {
            Assert.Contains(before, legacy, StringComparison.Ordinal);
            legacy = legacy.Replace(before, after);
        }

        return legacy;
    }



    // How the library reports a record type that implements IEnumerable (#932).
    private static string Rejected(string typeName) =>
        $"System.InvalidOperationException 'The type {typeName} cannot be mapped to columns because it implements IEnumerable.' inner null";



    // How CsvHelper's writer reported a record type that implements IEnumerable.
    private static string LegacyWriteFailure(int line) =>
        $"Write 'A record could not be written. (line {line})' line {line} column -1 '' inner null";



    // Runs several scenarios one after another and joins their logs.
    private static async Task<string> Join(params Func<Task<string>>[] runs)
    {
        var log = new StringBuilder();
        foreach (var run in runs)
        {
            log.Append(await run());
        }

        return log.ToString();
    }



    private static ExpandoObject Expando(params (string Name, object? Value)[] members)
    {
        var record = new ExpandoObject();
        var fields = (IDictionary<string, object?>)record;
        foreach (var (name, value) in members)
        {
            fields[name] = value;
        }

        return record;
    }



    private static ExpandoObject[] ExpandoRecords() =>
        new[]
        {
            Expando
            (
                ("Amount", 1234.5m),
                ("Ratio", 0.1),
                ("When", new DateTime(2024, 1, 2, 3, 4, 5)),
                ("Offset", new DateTimeOffset(2024, 1, 2, 0, 0, 0, TimeSpan.FromHours(1))),
                ("Span", TimeSpan.FromMinutes(90)),
                ("Flag", true),
                ("Letter", 'x'),
                ("Colour", Colour.Blue),
                ("Key", Guid.Empty),
                ("Bytes", new byte[] { 1, 0xAB }),
                ("Link", new Uri("https://example.test/")),
                ("Missing", null),
                ("Nested", new Address { Street = "Main", Zip = 5 }),
                ("Kind", typeof(int)),
                ("Quoted", "a, \"b\"")
            ),
        };



    private static Task<string> Run<[DynamicallyAccessedMembers(DynamicallyAccessedMemberTypes.PublicProperties)] T>
    (
        bool legacy,
        IReadOnlyList<T> records,
        CultureInfo? culture = null,
        CsvTrimOptions trim = CsvTrimOptions.None,
        bool header = true,
        IReadOnlyList<CsvColumnMap>? columns = null
    )
        where T : notnull =>
        Write(legacy, records, discriminator: null, culture, trim, header, columns);



    private static Task<string> RunPolymorphic<[DynamicallyAccessedMembers(DynamicallyAccessedMemberTypes.PublicProperties)] T>
    (
        bool legacy,
        IReadOnlyList<T> records,
        CsvDiscriminator<T> discriminator,
        IReadOnlyList<CsvColumnMap>? columns = null
    )
        where T : notnull =>
        Write(legacy, records, discriminator, culture: null, CsvTrimOptions.None, header: false, columns);



    private static async Task<string> Write<[DynamicallyAccessedMembers(DynamicallyAccessedMemberTypes.PublicProperties)] T>
    (
        bool legacy,
        IReadOnlyList<T> records,
        CsvDiscriminator<T>? discriminator,
        CultureInfo? culture,
        CsvTrimOptions trim,
        bool header,
        IReadOnlyList<CsvColumnMap>? columns
    )
        where T : notnull
    {
        var log = new StringBuilder();
        var text = new StringWriter();
        var line = 1;

        var settings = new CsvWriteSettings
        (
            culture ?? CultureInfo.InvariantCulture,
            Delimiter: ",",
            Escape: '"',
            Encoding: Encoding.UTF8,
            NewLine: "\n",
            Quote: '"',
            TrimOptions: trim,
            ShouldQuote: (field, fieldType) =>
            {
                log.Append("field ").Append(field ?? "(null)").Append(" : ").Append(fieldType.Name).Append('\n');
                return field is not null && (field.IndexOf(',') >= 0 || field.IndexOf('"') >= 0);
            }
        );

        // The writer reads the live line number as rows are written.
        // ReSharper disable AccessToModifiedClosure
        await using (var writer = legacy
            ? (ICsvRecordWriter<T>)new LegacyRecordWriter<T>(text, settings, () => line)
            : new CsvHelperRecordWriter<T>(text, settings, leaveOpen: true, () => line))
        // ReSharper restore AccessToModifiedClosure
        {
            try
            {
                if (writer is LegacyRecordWriter<T> legacyWriter)
                {
                    legacyWriter.RegisterRecordMaps(columns, discriminator);
                }
                else
                {
                    ((CsvHelperRecordWriter<T>)writer).RegisterBindings
                    (
                        CsvRecordBindings.For(typeof(T), columns),
                        discriminator?.GetBindings() ?? Array.Empty<KeyValuePair<Type, CsvRecordBinding?>>()
                    );
                }

                if (header)
                {
                    writer.WriteHeader();
                    await writer.NextRecordAsync();
                }
            }
            catch (Exception ex)
            {
                log.Append("header failure: ").Append(Describe(ex)).Append('\n');
            }

            foreach (var record in records)
            {
                line++;
                try
                {
                    if (discriminator is null)
                    {
                        writer.WriteRecord(record);
                    }
                    else
                    {
                        writer.WriteRecordAsRuntimeType(record);
                    }

                    await writer.NextRecordAsync();
                }
                catch (Exception ex)
                {
                    log.Append("failure: ").Append(Describe(ex)).Append('\n');
                    await writer.NextRecordAsync();
                }
            }

            await writer.FlushAsync();
        }

        return log.Append("text:\n").Append(text).ToString();
    }



    private static string Describe(Exception? ex) => ex switch
    {
        null => "null",
        CsvDataException error => $"{error.Kind} '{error.Message}' line {error.LineNumber} column {error.ColumnNumber} '{error.ColumnName}' inner {Describe(error.InnerException)}",
        _ => $"{ex.GetType().FullName} '{ex.Message}' inner {Describe(ex.InnerException)}",
    };



    public enum Colour
    {
        Red,
        Blue,
    }



    public interface IShape
    {
    }



    public interface ISided
    {
        int Side { get; }
    }



    // These types are shapes the record writer reflects over; their members are read by the writer, not by tests.
    // ReSharper disable NotAccessedPositionalProperty.Global, UnusedAutoPropertyAccessor.Global



    [ExcludeFromCodeCoverage]
    public record struct Square(int Side) : IShape, ISided;



    [ExcludeFromCodeCoverage]
    public sealed class Plain
    {
        public int Id { get; set; }

        public decimal? Amount { get; set; }

        public DateTime When { get; set; }

        public Colour Colour { get; set; }

        public bool Flag { get; set; }

        public string? Name { get; set; }

        public Guid Key { get; set; }
    }



    [ExcludeFromCodeCoverage]
    public sealed class Attributed
    {
        [CsvColumn(Name = "code", Index = 0)]
        public int Code { get; set; }

        [CsvColumn(Name = "amount", Format = "N")]
        public decimal Amount { get; set; }

        [CsvColumn(Name = "label", Optional = true, Default = "none")]
        public string? Label { get; set; }

        [CsvIgnore]
        public string? Other { get; set; }
    }



    [ExcludeFromCodeCoverage]
    public sealed record Positional(string Name, int Count, decimal Price);



    [ExcludeFromCodeCoverage]
    public sealed class Address
    {
        public string? Street { get; set; }

        public int Zip { get; set; }

        public int? Floor { get; set; }
    }



    [ExcludeFromCodeCoverage]
    public sealed class Tag
    {
        public Tag(string label, int weight)
        {
            Label = label;
            Weight = weight;
        }

        public string Label { get; }

        public int Weight { get; }
    }



    [ExcludeFromCodeCoverage]
    public sealed class Outer
    {
        public int Id { get; set; }

        public Address? Home { get; set; }

        public Tag? Tag { get; set; }
    }



    [ExcludeFromCodeCoverage]
    [StructLayout(LayoutKind.Auto)]
    public record struct Point
    {
        public int X { get; set; }

        public int Y { get; set; }
    }



    [ExcludeFromCodeCoverage]
    public sealed class Empty
    {
    }



    // A written header leaves collection members out, so the library writes only Id.
    [ExcludeFromCodeCoverage]
    public sealed class WithCollection
    {
        public int Id { get; set; }

        public List<int> Values { get; set; } = new();
    }



    [ExcludeFromCodeCoverage]
    public sealed class ThrowingGetter
    {
        private string _value = "ok";

        public int Id { get; set; }

        public bool Fail { get; set; }

        public string Value
        {
            get => Fail ? throw new InvalidOperationException("getter failed") : _value;
            set => _value = value;
        }
    }



    [ExcludeFromCodeCoverage]
    public sealed class ThrowsParserException
    {
        [SuppressMessage("Minor Code Smell", "S2325:Methods and properties that don't access instance data should be static", Justification = "The writer needs an instance property whose getter throws.")]
        public int Id => throw new CsvHelper.CsvHelperException(new CsvHelper.CsvContext(new CsvHelper.Configuration.CsvConfiguration(CultureInfo.InvariantCulture)), "thrown by a getter");
    }



    [ExcludeFromCodeCoverage]
    public sealed class WithType
    {
        public int Id { get; set; }

        public Type? Kind { get; set; }
    }



    [ExcludeFromCodeCoverage]
    public sealed class WithIndexer
    {
        private readonly Dictionary<int, int> _items = new();

        public int Id { get; set; }

        public int this[int index]
        {
            get => _items.TryGetValue(index, out var item) ? item : 0;
            set => _items[index] = value;
        }
    }



    [ExcludeFromCodeCoverage]
    public sealed class HiddenGetters
    {
        private int _writeOnly;

        public int Id { get; set; }

        public int PrivateGetter { private get; set; }

        // A write-only property is the shape under test: the writer must skip it.
#pragma warning disable S2376
        public int WriteOnly
        {
            set => _writeOnly = value + PrivateGetter;
        }
#pragma warning restore S2376

        public int Total => _writeOnly;
    }



    [ExcludeFromCodeCoverage]
    public class Base
    {
        public int Id { get; set; }
    }



    [ExcludeFromCodeCoverage]
    public sealed class Derived : Base
    {
        public string? Extra { get; set; }
    }



    [ExcludeFromCodeCoverage]
    public sealed class AttributedDerived : Base
    {
        [CsvColumn(Name = "Amount", Format = "0.00")]
        public decimal Amount { get; set; }

        [CsvColumn(Name = "Name", Optional = true)]
        public string? Name { get; set; }
    }



    // A dynamic object with an ordinary property too: the header is written from its properties, each
    // record from its dynamic member names. Fail adds a member name the object cannot read.
    [ExcludeFromCodeCoverage]
    public sealed class Members : DynamicObject
    {
        public int Id { get; set; }

        public bool Fail { get; set; }

        public override IEnumerable<string> GetDynamicMemberNames() =>
            Fail ? new[] { "B", "Id", "Unknown" } : new[] { "B", "Id" };

        public override bool TryGetMember(GetMemberBinder binder, out object? result)
        {
            if (binder is null)
            {
                throw new ArgumentNullException(nameof(binder));
            }

            result = 2.5m;
            return string.Equals(binder.Name, "B", StringComparison.Ordinal);
        }
    }



    [ExcludeFromCodeCoverage]
    public sealed class Named<T>
    {
        [CsvColumn(Name = "v")]
        public T? Values { get; set; }

        [CsvColumn(Name = "Id")]
        public int Id { get; set; }
    }



    [ExcludeFromCodeCoverage]
    public sealed class Holder<T>
    {
        public int Id { get; set; }

        public T? Values { get; set; }
    }



    [ExcludeFromCodeCoverage]
    public sealed class FormattedValues
    {
        [CsvColumn(Name = "v", Format = "yyyyMMdd")]
        public List<DateTime>? Values { get; set; }
    }



    // A dictionary that implements only the generic interface: the writer writes it as its text.
    [ExcludeFromCodeCoverage]
    public sealed class OnlyGenericDictionary : IDictionary<string, int>
    {
        private readonly Dictionary<string, int> _items = new(StringComparer.Ordinal) { ["k"] = 1 };

        public int Count => _items.Count;

        public bool IsReadOnly => false;

        public ICollection<string> Keys => _items.Keys;

        public ICollection<int> Values => _items.Values;

        public int this[string key]
        {
            get => _items[key];
            set => _items[key] = value;
        }

        public void Add(string key, int value) => _items.Add(key, value);

        public void Add(KeyValuePair<string, int> item) => _items.Add(item.Key, item.Value);

        public void Clear() => _items.Clear();

        public bool Contains(KeyValuePair<string, int> item) => _items.ContainsKey(item.Key);

        public bool ContainsKey(string key) => _items.ContainsKey(key);

        public void CopyTo(KeyValuePair<string, int>[] array, int arrayIndex) => ((ICollection<KeyValuePair<string, int>>)_items).CopyTo(array, arrayIndex);

        public IEnumerator<KeyValuePair<string, int>> GetEnumerator() => _items.GetEnumerator();

        public bool Remove(string key) => _items.Remove(key);

        public bool Remove(KeyValuePair<string, int> item) => _items.Remove(item.Key);

        public bool TryGetValue(string key, out int value) => _items.TryGetValue(key, out value);

        IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();

        public override string ToString() => "only generic";
    }



    [ExcludeFromCodeCoverage]
    public sealed class PinnedCulture
    {
        [CsvColumn(Name = "amount")]
        public decimal Amount { get; set; }
    }
}
