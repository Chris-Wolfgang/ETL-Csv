using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.IO;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using Wolfgang.Etl.Csv.Binding;
using Wolfgang.Etl.Csv.Engine;
using Xunit;

namespace Wolfgang.Etl.Csv.Tests.Unit;

// The library's write binder (#931) must write records exactly as CsvHelper 33's class maps did. Each
// scenario writes the same records twice through the writer seam, once with CsvHelper writing them and
// once with the binder, and compares everything a caller can observe: the text, every failure (kind,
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
        ["polymorphic value types"] = legacy => RunPolymorphic(legacy, new IShape[] { new Square(3) }, new CsvDiscriminatorBuilder<IShape>(0).Map<Square>("s").Build()),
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
        var expected = await Scenarios[scenario](true);
        var actual = await Scenarios[scenario](false);

        Assert.Equal
        (
            expected,
            actual
        );
    }



    [Fact]
    public async Task A_cached_layout_keeps_the_culture_of_its_first_run_as_CsvHelper_did()
    {
        var records = new[] { new PinnedCulture { Amount = 1.5m } };

        var expected = await Run(legacy: true, records, culture: German)
            + await Run(legacy: true, records, culture: CultureInfo.InvariantCulture);
        var actual = await Run(legacy: false, records, culture: German)
            + await Run(legacy: false, records, culture: CultureInfo.InvariantCulture);

        Assert.Equal
        (
            expected,
            actual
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
                CsvRecordBindings.IsDynamic(typeof(System.Dynamic.ExpandoObject)),
                CsvRecordBindings.IsDynamic(typeof(Plain))
            )
        );
    }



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

        // ReSharper disable once AccessToModifiedClosure -- the writer reads the live line number as rows are written.
        await using (var writer = new CsvHelperRecordWriter<T>(text, settings, leaveOpen: true, discriminator, () => line))
        {
            try
            {
                if (legacy)
                {
                    writer.RegisterRecordMaps(columns, discriminator);
                }
                else
                {
                    writer.RegisterBindings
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



    [ExcludeFromCodeCoverage]
    public sealed class PinnedCulture
    {
        [CsvColumn(Name = "amount")]
        public decimal Amount { get; set; }
    }
}
