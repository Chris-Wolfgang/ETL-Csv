using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using Wolfgang.Etl.Csv.Binding;
using Wolfgang.Etl.Csv.Engine;
using Wolfgang.Etl.Csv.Tests.Unit.Legacy;
using Xunit;

namespace Wolfgang.Etl.Csv.Tests.Unit;

// The library's binder (#931) must read records exactly as CsvHelper 33's class maps did. Each scenario
// reads the same file twice, once through CsvHelper's class maps (Legacy/LegacyRecordReader, the binding
// the library used before) and once through the library's reader and binder, and compares everything a caller can observe: the records, every failure (kind,
// message, line, column, raw record, inner exception) and every ReadingExceptionOccurred report.
public class CsvRecordBinderParityTests
{
    private static readonly CultureInfo German = CultureInfo.GetCultureInfo("de-DE");

    private static readonly Dictionary<string, Func<bool, Task<string>>> Scenarios = new(StringComparer.Ordinal)
    {
        ["convention"] = legacy => Run<Plain>(legacy, "Id,Amount,When,Colour,Flag,Name,Key\n1,2.5,2024-01-02,Red,true,a,6f9619ff-8b86-d011-b42d-00cf4fc964ff\n2,,2024-01-03,Blue,0,,6f9619ff-8b86-d011-b42d-00cf4fc964ff\n"),
        ["convention in German"] = legacy => Run<Plain>(legacy, "Id,Amount,When,Colour,Flag,Name,Key\n1,\"2,5\",02.01.2024,Red,true,a,6f9619ff-8b86-d011-b42d-00cf4fc964ff\n", culture: German),
        ["convention headerless"] = legacy => Run<Plain>(legacy, "1,2.5,2024-01-02,Red,true,a,6f9619ff-8b86-d011-b42d-00cf4fc964ff\n", hasHeader: false),
        ["conversion failures"] = legacy => Run<Plain>(legacy, "Id,Amount,When,Colour,Flag,Name,Key\nx,2.5,2024-01-02,Red,true,a,6f9619ff-8b86-d011-b42d-00cf4fc964ff\n1,abc,2024-01-02,Red,true,a,6f9619ff-8b86-d011-b42d-00cf4fc964ff\n1,1,nope,Red,true,a,6f9619ff-8b86-d011-b42d-00cf4fc964ff\n1,1,2024-01-02,Purple,true,a,6f9619ff-8b86-d011-b42d-00cf4fc964ff\n1,1,2024-01-02,Red,maybe,a,6f9619ff-8b86-d011-b42d-00cf4fc964ff\n1,1,2024-01-02,Red,true,a,zz\n"),
        ["missing header columns"] = legacy => Run<Plain>(legacy, "Id,Name\n1,a\n"),
        ["reordered and extra columns"] = legacy => Run<Plain>(legacy, "Key,Extra,Name,Flag,Colour,When,Amount,Id\n6f9619ff-8b86-d011-b42d-00cf4fc964ff,q,a,false,Blue,2024-01-02,3,7\n"),
        ["short rows"] = legacy => Run<Plain>(legacy, "Id,Amount,When,Colour,Flag,Name,Key\n1,2\n1,2.5,2024-01-02,Red,true,a,6f9619ff-8b86-d011-b42d-00cf4fc964ff\n"),
        ["short rows headerless"] = legacy => Run<Plain>(legacy, "1,2\n", hasHeader: false),
        ["attributes"] = legacy => Run<Attributed>(legacy, "code,amount,label,Other\n5,\"1,234.5\",x,y\n6,,,z\n7,bad,,z\n"),
        ["attributes missing optional and defaulted columns"] = legacy => Run<Attributed>(legacy, "code\n5\n"),
        ["attributes headerless"] = legacy => Run<Attributed>(legacy, "5,9,x\n6\n", hasHeader: false),
        ["column maps"] = legacy => Run<Plain>(legacy, "num,Amount,When\n4,1.5,2024-05-06\n4,,2024-05-06\n", columns: new[] { new CsvColumnMap("Id") { Name = "num" }, new CsvColumnMap("Amount") { Default = "8.25" }, new CsvColumnMap("When") { Format = "yyyy-MM-dd" }, new CsvColumnMap("Colour") { Optional = true }, new CsvColumnMap("Flag") { Optional = true }, new CsvColumnMap("Name") { Optional = true, Default = "none" }, new CsvColumnMap("Key") { Optional = true } }),
        ["column maps by index"] = legacy => Run<Plain>(legacy, "a,b\n4,1.5\n", columns: new[] { new CsvColumnMap("Id") { Index = 0 }, new CsvColumnMap("Amount") { Index = 1 } }),
        ["constructor parameters"] = legacy => Run<Positional>(legacy, "Name,Count,Price\nx,1,2.5\ny,bad,1\n"),
        ["constructor parameters missing a column"] = legacy => Run<Positional>(legacy, "Name,Count\nx,1\n"),
        ["constructor parameters headerless"] = legacy => Run<Positional>(legacy, "x,1,2.5\ny,2\n", hasHeader: false),
        ["nested references"] = legacy => Run<Outer>(legacy, "Id,Street,Zip,label,weight\n1,Main,12345,lbl,3\n2,Elm,bad,lbl,3\n3,Elm,1,lbl,x\n"),
        ["nested references headerless"] = legacy => Run<Outer>(legacy, "1,Main,12345,lbl,3\n", hasHeader: false),
        ["nested constructor parameters"] = legacy => Run<OuterPositional>(legacy, "Id,Name,Count,Price\n1,x,2,3.5\n"),
        ["nested constructor parameters missing a column"] = legacy => Run<OuterPositional>(legacy, "Id,Name\n1,x\n"),
        ["primitive record"] = legacy => Run<int>(legacy, "Value\n5\nx\n"),
        ["primitive record headerless"] = legacy => Run<int>(legacy, "5\n\n7\n", hasHeader: false),
        ["string record"] = legacy => Run<string>(legacy, "Value\nabc\n"),
        ["struct record"] = legacy => Run<Point>(legacy, "X,Y\n1,2\n"),
        ["no settable members"] = legacy => Run<ReadOnlyRow>(legacy, "Id\n1\n2\n"),
        ["throwing setter"] = legacy => Run<ThrowingSetter>(legacy, "Id,Value\n1,ok\n2,boom\n"),
        ["throwing constructor"] = legacy => Run<ThrowingConstructor>(legacy, "Id\n1\n"),
        ["private parameterless constructor"] = legacy => Run<PrivateConstructor>(legacy, "Id\n1\n"),
        ["reference without a parameterless constructor"] = legacy => Run<HasUnconstructible>(legacy, "Id,Value\n1,2\n"),
        ["abstract record type"] = legacy => Run<AbstractRow>(legacy, "Id\n1\n"),
        ["indexer"] = legacy => Run<WithIndexer>(legacy, "Id,Item\n1,2\n"),
        ["indexer in a nested object"] = legacy => Run<HoldsIndexer>(legacy, "Name,Id,Item\nx,1,2\n"),
        ["indexer in a constructor parameter"] = legacy => Run<PositionalWithIndexer>(legacy, "Name,Id,Item\nx,1,2\n"),
        ["nullable members"] = legacy => Run<Nullables>(legacy, "Count,When,Flag\n,,\n3,2024-01-02,true\nx,,\n"),
        ["inherited members"] = legacy => Run<Derived>(legacy, "Id,Extra\n1,e\n"),
        ["polymorphic"] = legacy => Run(legacy, "kind,Id,Extra,Amount,Name\nd,1,e,,\na,2,,3.5,x\nd,x,e,,\nb,4,,,\n", Discriminator()),
        ["polymorphic headerless"] = legacy => Run(legacy, "d,1,e\na,2,3.5,x\nb,4\n", Discriminator(), hasHeader: false),
        ["polymorphic missing columns"] = legacy => Run(legacy, "kind,Id\nd,1\na,2\n", Discriminator()),
        ["bad data"] = legacy => Run<Plain>(legacy, "Id,Name\n1,a\"b\n", columns: new[] { new CsvColumnMap("Id"), new CsvColumnMap("Name") }),
        ["throwing parser exception"] = legacy => Run<ThrowsParserException>(legacy, "Id\n1\n"),
        ["constructor parameter references"] = legacy => Run<PositionalWithAddress>(legacy, "Id,Street,Zip\n1,Main,5\n2,Elm,x\n"),
        ["constructor parameter references headerless"] = legacy => Run<PositionalWithAddress>(legacy, "1,Main,5\n", hasHeader: false),
        ["constructor parameter references missing a column"] = legacy => Run<PositionalWithAddress>(legacy, "Id,Street\n1,Main\n"),
        ["polymorphic value types"] = legacy => Run(legacy, "kind,Side,Name,Count,Price\ns,3,,,\np,,x,2,1.5\nq,,x,2,\n", new CsvDiscriminatorBuilder<IShape>("kind").Map<Square>("s").Map<ShapeRecord>("p").Map<ShapeRecordWithDefault>("q").Build()),
        ["polymorphic constructor parameters missing a column"] = legacy => Run(legacy, "kind,Name\np,x\n", new CsvDiscriminatorBuilder<IShape>("kind").Map<ShapeRecord>("p").Build()),
        ["polymorphic derived from a base with constructor parameters"] = legacy => Run(legacy, "kind,Name,Count\nd,x,1\n", new CsvDiscriminatorBuilder<PositionalBase>("kind").Map<PositionalDerived>("d").Build()),
        ["dynamic rows"] = legacy => Run<object>(legacy, "Id,Amount,When\n1,2.5,2024-01-02\n2,,\n"),
        ["dynamic rows headerless"] = legacy => Run<object>(legacy, "1,2.5\n3\n4,5,6\n", hasHeader: false),
        ["dynamic rows with duplicate and empty names"] = legacy => Run<object>(legacy, "A,,B,A,\n1,2,3,4,5\n"),
        ["dynamic rows shorter and longer than the header"] = legacy => Run<object>(legacy, "A,B,C\n1\n1,2,3,4\n"),
        ["dynamic rows polymorphic"] = legacy => Run(legacy, "kind,Id,Extra\no,1,e\no\nd,2,x\n", new CsvDiscriminatorBuilder<object>(0).Map<object>("o").Map<Derived>("d").Build()),
        ["dynamic rows polymorphic headerless"] = legacy => Run(legacy, "o,1\no\n", new CsvDiscriminatorBuilder<object>(0).Map<object>("o").Build(), hasHeader: false),
        ["polymorphic reflective"] = legacy => Run(legacy, "kind,Id,Extra,Amount,Name\nd,1,e,,\na,2,,3.5,x\n", new CsvDiscriminator<Base> { ColumnName = "kind", Mapping = new Dictionary<string, Type>(StringComparer.Ordinal) { ["d"] = typeof(Derived), ["a"] = typeof(AttributedDerived) } }),
        ["list member headerless"] = legacy => Run<Holder<List<int>>>(legacy, "1,2,3\n4\n5,,6\n7,x\n8,9\n", hasHeader: false),
        ["array member headerless"] = legacy => Run<Holder<int[]>>(legacy, "1,2,3\n4\n5,,6\n7,x\n8,9\n", hasHeader: false),
        ["nullable item member headerless"] = legacy => Run<Holder<List<int?>>>(legacy, "1,,3\n", hasHeader: false),
        ["string item member headerless"] = legacy => Run<Holder<List<string>>>(legacy, "1,a,,b\n", hasHeader: false),
        ["generic interface members headerless"] = legacy => Join(() => Run<Holder<IEnumerable<int>>>(legacy, "1,2,3\n", hasHeader: false), () => Run<Holder<IList<int>>>(legacy, "1,2,x\n", hasHeader: false), () => Run<Holder<ICollection<int>>>(legacy, "1,2\n", hasHeader: false), () => Run<Holder<Collection<int>>>(legacy, "1,2,3\n", hasHeader: false)),
        ["non-generic collection members headerless"] = legacy => Join(() => Run<Holder<IEnumerable>>(legacy, "1,a,b\n", hasHeader: false), () => Run<Holder<IList>>(legacy, "1,a\n", hasHeader: false), () => Run<Holder<ICollection>>(legacy, "1,,c\n", hasHeader: false)),
        ["dictionary members headerless"] = legacy => Join(() => Run<Holder<IDictionary>>(legacy, "1,a\n", hasHeader: false), () => Run<Holder<Dictionary<string, int>>>(legacy, "1,2\n1,x\n", hasHeader: false), () => Run<Holder<IDictionary<string, string>>>(legacy, "1,a\n", hasHeader: false)),
        ["unconvertible collection members headerless"] = legacy => Join(() => Run<Holder<HashSet<int>>>(legacy, "1,2\n", hasHeader: false), () => Run<Holder<IReadOnlyList<int>>>(legacy, "1,2\n", hasHeader: false), () => Run<Holder<ReadOnlyCollection<int>>>(legacy, "1,2\n", hasHeader: false)),
        ["collection member followed by a scalar headerless"] = legacy => Run<Trailing<List<int>>>(legacy, "1,2,3\n1,2,x\n", hasHeader: false),
        ["collection member in German"] = legacy => Run<Holder<List<decimal>>>(legacy, "1,\"1,5\",2\n", hasHeader: false, culture: German),
        ["collections of collections headerless"] = legacy => Join(() => Run<Holder<List<int[]>>>(legacy, "1,2\n", hasHeader: false), () => Run<Holder<List<IEnumerable>>>(legacy, "1,2\n", hasHeader: false), () => Run<Holder<IEnumerable<IDictionary>>>(legacy, "1,2\n", hasHeader: false)),
        ["collection of objects headerless"] = legacy => Join(() => Run<Holder<List<Address>>>(legacy, "1,2\n", hasHeader: false), () => Run<Holder<List<object>>>(legacy, "1,2\n", hasHeader: false)),
        ["collection members polymorphic headerless"] = legacy => Run(legacy, "l,1,2\nl\na,1\na\nb\nb,x\nb,x,1\n", new CsvDiscriminatorBuilder<object>(0).Map<Tagged<List<int>>>("l").Map<Tagged<int[]>>("a").Map<TaggedTrailing<int[]>>("b").Build(), hasHeader: false),
        ["more collection members polymorphic headerless"] = legacy => Run(legacy, "s\nt\nd\ne\n", new CsvDiscriminatorBuilder<object>(0).Map<TaggedTrailing<List<string>>>("s").Map<TaggedTrailing<IEnumerable>>("t").Map<TaggedTrailing<Dictionary<string, int>>>("d").Map<TaggedTrailing<IEnumerable<int?>>>("e").Build(), hasHeader: false),
        ["named collection members"] = legacy => Run<Named<List<int>>>(legacy, "Id,v,x,v,v\n1,2,9,3,\n1,2\n1,x,2,3,4\n"),
        ["named array and interface members"] = legacy => Join(() => Run<Named<int[]>>(legacy, "Id,v,x,v\n1,2,9,3\n"), () => Run<Named<IEnumerable>>(legacy, "Id,v,x,v\n1,2,9,\n1,2\n"), () => Run<Named<IEnumerable<int?>>>(legacy, "Id,v,v\n1,,2\n1\n"), () => Run<Named<Collection<string>>>(legacy, "Id,v,v\n1,,2\n1\n")),
        ["named dictionary members"] = legacy => Join(() => Run<Named<Dictionary<string, int>>>(legacy, "Id,v,x\n1,2,3\n1,2,y\n"), () => Run<Named<IDictionary>>(legacy, "Id,v,x\n1,2,3\n1,2\n"), () => Run<Named<Dictionary<string, int>>>(legacy, "Id,v,v\n1,2,3\n"), () => Run<Named<Dictionary<int, int>>>(legacy, "Id,v\n1,2\n"), () => Run<Named<IDictionary<string, decimal?>>>(legacy, "Id,v,v2\n1,,2.5\n")),
        ["named unconvertible collection member"] = legacy => Run<Named<HashSet<int>>>(legacy, "Id,v\n1,2\n"),
        ["named collection member missing"] = legacy => Run<Named<List<int>>>(legacy, "Id\n1\n"),
        ["optional defaulted collection member"] = legacy => Join(() => Run<OptionalValues>(legacy, "Id\n1\n"), () => Run<OptionalValues>(legacy, "Id,v\n1,\n1,4\n")),
        ["indexed collection member with a header"] = legacy => Run<Indexed<List<int>>>(legacy, "Id,a,b\n1,2,3\n1\n"),
        ["formatted collection members"] = legacy => Join(() => Run<FormattedValues>(legacy, "Id,v,v\n1,20240102,2024-01-03\n"), () => Run<IndexedFormattedValues>(legacy, "1,20240102,2024-01-03\n", hasHeader: false)),
        ["collection column maps"] = legacy => Join(() => Run<Holder<List<int>>>(legacy, "Id,v,v\n1,2,3\n", columns: new[] { new CsvColumnMap("Id"), new CsvColumnMap("Values") { Name = "v" } }), () => Run<Holder<List<int>>>(legacy, "a,b,c\n1,2,3\n", columns: new[] { new CsvColumnMap("Id") { Index = 0 }, new CsvColumnMap("Values") { Index = 1 } }), () => Run<Holder<List<int>>>(legacy, "Id,Values,Values\n1,2,3\n", columns: new[] { new CsvColumnMap("Values"), new CsvColumnMap("Id") }), () => Run<Holder<List<int>>>(legacy, "1,2,3\n", hasHeader: false, columns: new[] { new CsvColumnMap("Values"), new CsvColumnMap("Id") })),
        ["collection constructor parameters"] = legacy => Join(() => Run<CollectionParameter>(legacy, "Id,Values,Values\n1,2,3\n"), () => Run<CollectionParameter>(legacy, "1,2,3\n", hasHeader: false)),
        ["non-generic collection constructor parameters"] = legacy => Join(() => Run<EnumerableParameter>(legacy, "Id,Values,x,Values\n1,a,b,c\n1,a\n"), () => Run<EnumerableParameter>(legacy, "1,a,b\n", hasHeader: false), () => Run<DictionaryParameter>(legacy, "Id,Values,x\n1,a,b\n"), () => Run<DictionaryParameter>(legacy, "1,a\n", hasHeader: false)),
        ["other collection constructor parameters"] = legacy => Join(() => Run<SetParameter>(legacy, "Id,Values\n1,2\n"), () => Run<ListParameter>(legacy, "Id,Values\n1,2\n"), () => Run<CollectionInNestedParameter>(legacy, "Id,Values\n1,2\n")),
        ["collection constructor parameter missing a column"] = legacy => Run<EnumerableParameter>(legacy, "Id\n1\n"),
        ["collection in a nested object headerless"] = legacy => Run<CollectionInReference>(legacy, "1,2,3,4\n", hasHeader: false),
        ["named collection members polymorphic"] = legacy => Run(legacy, "kind,v,v\nn,1,2\nn,1\ns,1\nn\n", new CsvDiscriminatorBuilder<object>("kind").Map<NamedTagged<List<int>>>("n").Map<NamedTagged<List<string>>>("s").Build()),
        ["named collection member headerless"] = legacy => Run<Named<List<int>>>(legacy, "1,2\n", hasHeader: false),
        ["named dictionary members past the header"] = legacy => Join(() => Run<Named<Dictionary<string, int>>>(legacy, "Id,v\n1,2,3\n"), () => Run<Named<IDictionary>>(legacy, "Id,v\n1,2,3\n"), () => Run<Named<Dictionary<string, string>>>(legacy, "x,Id,v\na,1,b\n")),
        ["multidimensional array members"] = legacy => Join(() => Run<Holder<int[,]>>(legacy, "1,2\n", hasHeader: false), () => Run<Named<int[,]>>(legacy, "Id,v\n1,2\n")),
        ["named collections of collections"] = legacy => Join(() => Run<Named<List<IEnumerable>>>(legacy, "Id,v,v\n1,a,b\n"), () => Run<Named<List<IDictionary>>>(legacy, "Id,v,v\n1,a,b\n"), () => Run<Named<List<int[]>>>(legacy, "Id,v,v\n1,a,b\n"), () => Run<Named<List<IEnumerable>>>(legacy, "Id,,v\n1,a,b\n"), () => Run<Named<IDictionary<string, List<int>>>>(legacy, "Id,v\n1,2\n")),
    };



    // The intended difference (#932): a record type that implements IEnumerable has no layout, a setup
    // mistake the library throws as InvalidOperationException where CsvHelper's ConfigurationException was
    // reported as a CsvDataException. Everything else the scenario logs must still match.
    //
    // The intended difference (#1019): a primitive record type whose field does not convert names its own
    // type (Int32) in the message, where CsvHelper named String.
    //
    // The intended difference (#984): a discriminator type with no layout of its own binds with its own
    // convention layout, where CsvHelper bound it with its base type's layout, dropping its own columns or
    // failing to construct it.
    private static readonly Dictionary<string, (string Legacy, string Library)[]> IntendedDifferences = new(StringComparer.Ordinal)
    {
        ["polymorphic"] = new[]
        {
            ("record: Derived{Extra=null, Id=1}", "record: Derived{Extra='e', Id=1}"),
        },
        ["polymorphic reflective"] = new[]
        {
            ("record: Derived{Extra=null, Id=1}", "record: Derived{Extra='e', Id=1}"),
        },
        ["polymorphic derived from a base with constructor parameters"] = new[]
        {
            (
                "reading exception: 2|1|kind|d|CsvDataException Other 'The record could not be read: Expression of type 'Wolfgang.Etl.Csv.Tests.Unit.CsvRecordBinderParityTests+PositionalBase' cannot be used for return type 'Wolfgang.Etl.Csv.Tests.Unit.CsvRecordBinderParityTests+PositionalDerived' (line 2, column 1, 'kind')' line 2 column 1 'kind' raw 'd,x,1\n' inner System.ArgumentException 'Expression of type 'Wolfgang.Etl.Csv.Tests.Unit.CsvRecordBinderParityTests+PositionalBase' cannot be used for return type 'Wolfgang.Etl.Csv.Tests.Unit.CsvRecordBinderParityTests+PositionalDerived'' inner null\nfailure: CsvDataException Other 'The record could not be read: Expression of type 'Wolfgang.Etl.Csv.Tests.Unit.CsvRecordBinderParityTests+PositionalBase' cannot be used for return type 'Wolfgang.Etl.Csv.Tests.Unit.CsvRecordBinderParityTests+PositionalDerived' (line 2, column 1, 'kind')' line 2 column 1 'kind' raw 'd,x,1\n' inner System.ArgumentException 'Expression of type 'Wolfgang.Etl.Csv.Tests.Unit.CsvRecordBinderParityTests+PositionalBase' cannot be used for return type 'Wolfgang.Etl.Csv.Tests.Unit.CsvRecordBinderParityTests+PositionalDerived'' inner null\n",
                "record: PositionalDerived{Count=1, Name='x'}\n"
            ),
        },
        ["dynamic rows polymorphic"] = new[]
        {
            (
                "reading exception: 4|1|kind|d|CsvDataException Other 'The record could not be read. (line 4, column 1, 'kind')' line 4 column 1 'kind' raw 'd,2,x\n' inner null\nfailure: CsvDataException Other 'The record could not be read. (line 4, column 1, 'kind')' line 4 column 1 'kind' raw 'd,2,x\n' inner null\n",
                "record: Derived{Extra='x', Id=2}\n"
            ),
        },
        ["primitive record"] = new[]
        {
            ("could not be converted to String.", "could not be converted to Int32."),
        },
        ["string record"] = new[]
        {
            ("header: CsvDataException Other 'The record could not be read.' line -1 column -1 '' raw '' inner null", "header: " + Rejected("String")),
        },
    };



    public static IEnumerable<object[]> ScenarioNames() =>
        Scenarios.Keys.Select(k => new object[] { k });



    [Theory]
    [MemberData(nameof(ScenarioNames))]
    public async Task The_binder_reads_every_scenario_as_CsvHelper_did(string scenario)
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
        const string csv = "amount\n\"1,5\"\n1.5\n";

        var german = await Run<PinnedCulture>(legacy: false, csv, culture: German);
        var invariant = await Run<PinnedCulture>(legacy: false, csv, culture: CultureInfo.InvariantCulture);

        Assert.Equal
        (
            (
                "record: PinnedCulture{Amount=1.5}\nrecord: PinnedCulture{Amount=15}\n",
                "record: PinnedCulture{Amount=15}\nrecord: PinnedCulture{Amount=1.5}\n"
            ),
            (german, invariant)
        );
    }



    [Fact]
    public async Task A_convention_layout_takes_the_culture_of_each_run_as_CsvHelper_did()
    {
        const string csv = "Amount\n\"1,5\"\n1.5\n";

        var expected = await Run<ConventionCulture>(legacy: true, csv, culture: German)
            + await Run<ConventionCulture>(legacy: true, csv, culture: CultureInfo.InvariantCulture);
        var actual = await Run<ConventionCulture>(legacy: false, csv, culture: German)
            + await Run<ConventionCulture>(legacy: false, csv, culture: CultureInfo.InvariantCulture);

        Assert.Equal
        (
            expected,
            actual
        );
    }



    [Fact]
    public async Task A_headerless_collection_of_collections_that_would_reread_itself_fails_to_convert()
    {
        // CsvHelper's nested converters re-read the same member forever and overflowed the stack here,
        // so there is no CsvHelper side to compare: the binder fails the record instead.
        var actual = await Join
        (
            () => Run<Holder<List<List<int>>>>(legacy: false, "1,2\n", hasHeader: false),
            () => Run<Holder<int[][]>>(legacy: false, "1,2\n", hasHeader: false),
            () => Run<Holder<IEnumerable<IList<int>>>>(legacy: false, "1,2\n", hasHeader: false),
            () => Run<Holder<Dictionary<string, Dictionary<string, int>>>>(legacy: false, "1,2\n", hasHeader: false)
        );

        Assert.Equal
        (
            "reading exception: 1|2||2|CsvDataException Conversion 'The value '2' could not be converted to List`1. (line 1, column 2)' line 1 column 2 '' raw '1,2\n"
            + "' inner null\n"
            + "failure: CsvDataException Conversion 'The value '2' could not be converted to List`1. (line 1, column 2)' line 1 column 2 '' raw '1,2\n"
            + "' inner null\n"
            + "reading exception: 1|2||2|CsvDataException Conversion 'The value '2' could not be converted to Int32[][]. (line 1, column 2)' line 1 column 2 '' raw '1,2\n"
            + "' inner null\n"
            + "failure: CsvDataException Conversion 'The value '2' could not be converted to Int32[][]. (line 1, column 2)' line 1 column 2 '' raw '1,2\n"
            + "' inner null\n"
            + "reading exception: 1|2||2|CsvDataException Conversion 'The value '2' could not be converted to IEnumerable`1. (line 1, column 2)' line 1 column 2 '' raw '1,2\n"
            + "' inner null\n"
            + "failure: CsvDataException Conversion 'The value '2' could not be converted to IEnumerable`1. (line 1, column 2)' line 1 column 2 '' raw '1,2\n"
            + "' inner null\n"
            + "reading exception: 1|2||2|CsvDataException Conversion 'The value '2' could not be converted to Dictionary`2. (line 1, column 2)' line 1 column 2 '' raw '1,2\n"
            + "' inner null\n"
            + "failure: CsvDataException Conversion 'The value '2' could not be converted to Dictionary`2. (line 1, column 2)' line 1 column 2 '' raw '1,2\n"
            + "' inner null\n",
            actual
        );
    }



    [Fact]
    public void A_layout_that_binds_nothing_cannot_be_registered()
    {
        var binder = new CsvRecordBinder(new NoFields());

        var ex = Assert.Throws<InvalidOperationException>
        (
            () => binder.Register(new CsvRecordBinding(typeof(Plain)))
        );

        Assert.Equal("The layout of " + typeof(Plain).FullName + " binds no columns.", ex.Message);
    }



    [Fact]
    public void An_exception_from_the_record_type_reads_as_an_unreadable_record()
    {
        var binder = new CsvRecordBinder(new NoFields());
        binder.Register(CsvBindingBuilder.FromAttributes(typeof(ThrowsOnCreation))!);

        var failure = Assert.Throws<CsvReadFailure>(() => binder.Read(typeof(ThrowsOnCreation), asObject: false));

        Assert.Equal
        (
            (CsvDataErrorKind.Other, "thrown by a constructor"),
            (failure.Kind, failure.Caller?.Message)
        );
    }



    [Fact]
    public void An_exception_from_the_record_type_keeps_its_own_stack_trace()
    {
        var binder = new CsvRecordBinder(new NoFields());
        binder.Register(CsvBindingBuilder.FromAttributes(typeof(ThrowsOnCreation))!);

        var failure = Assert.Throws<CsvReadFailure>(() => binder.Read(typeof(ThrowsOnCreation), asObject: false));

        Assert.Contains(nameof(ThrowsOnCreation) + "..ctor", failure.Caller?.StackTrace, StringComparison.Ordinal);
    }



    [Fact]
    public void An_exception_of_a_type_the_source_raises_propagates_unchanged()
    {
        var binder = new CsvRecordBinder(new NoFields(raisesEveryFailure: true));
        binder.Register(CsvBindingBuilder.FromAttributes(typeof(ThrowsOnCreation))!);

        var ex = Assert.Throws<InvalidOperationException>(() => binder.Read(typeof(ThrowsOnCreation), asObject: false));

        Assert.Equal("thrown by a constructor", ex.Message);
    }



    [Fact]
    public void A_header_check_lists_every_column_the_header_lacks()
    {
        var binder = new CsvRecordBinder(new NoFields());

        Assert.Equal
        (
            new[] { "Id", "Amount", "When", "Colour", "Flag", "Name", "Key" },
            binder.FindMissingHeaders(typeof(Plain))
        );
    }



    [Fact]
    public void A_row_read_as_object_with_no_header_and_no_fields_has_no_members()
    {
        var binder = new CsvRecordBinder(new NoFields());

        var record = (IDictionary<string, object?>)binder.Read(typeof(object), asObject: true)!;

        Assert.Empty(record);
    }



    [Fact]
    public void A_row_read_as_object_reads_header_columns_past_the_end_of_the_record_as_null()
    {
        var binder = new CsvRecordBinder(new NoFields(new[] { "A", "B" }));

        var record = (IDictionary<string, object?>)binder.Read(typeof(object), asObject: true)!;

        Assert.Equal
        (
            new[] { new KeyValuePair<string, object?>("A", null), new KeyValuePair<string, object?>("B", null) },
            record
        );
    }



    [Fact]
    public void A_primitive_record_with_no_field_fails_to_convert()
    {
        var binder = new CsvRecordBinder(new NoFields());

        var failure = Assert.Throws<CsvReadFailure>(() => binder.Read(typeof(int), asObject: false));

        Assert.Equal
        (
            (CsvDataErrorKind.Conversion, "The value '' could not be converted to Int32."),
            (failure.Kind, failure.Detail)
        );
    }



    [Fact]
    public void A_header_check_failure_with_no_names_still_reads_as_a_missing_header()
    {
        var failure = CsvReadFailure.MissingHeader(Array.Empty<string>());

        var error = CsvParserErrors.FromFailure(failure, lineNumber: 1, columnIndex: 0, headerRecord: null, rawRecord: null);

        Assert.Equal
        (
            (CsvDataErrorKind.MissingHeader, (string?)null, -1),
            (error.Kind, error.ColumnName, error.ColumnNumber)
        );
    }



    [Fact]
    public void A_missing_header_failure_names_the_columns_or_says_none_were_named()
    {
        Assert.Equal
        (
            new[] { "The header record has no column named 'a', 'b'.", "The header record has no column for a mapped property." },
            new[] { CsvReadFailure.MissingHeader(new[] { "a", "b" }).Detail, CsvReadFailure.MissingHeader(Array.Empty<string>()).Detail }
        );
    }



    [Fact]
    public void A_failure_past_the_header_names_no_column()
    {
        var error = CsvParserErrors.FromFailure(CsvReadFailure.Unreadable(), lineNumber: 2, columnIndex: 3, headerRecord: new[] { "a" }, rawRecord: "x");

        Assert.Equal
        (
            ((string?)null, 4),
            (error.ColumnName, error.ColumnNumber)
        );
    }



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



    private static CsvDiscriminator<Base> Discriminator() =>
        new CsvDiscriminatorBuilder<Base>(0)
            .Map<Derived>("d")
            .Map<AttributedDerived>("a")
            .Map<Base>("b")
            .Build();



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



    private static Task<string> Run<[DynamicallyAccessedMembers(DynamicallyAccessedMemberTypes.PublicProperties)] T>
    (
        bool legacy,
        string csv,
        bool hasHeader = true,
        CultureInfo? culture = null,
        IReadOnlyList<CsvColumnMap>? columns = null
    )
        where T : notnull =>
        Run<T>(legacy, csv, discriminator: null, hasHeader, culture, columns);



    private static async Task<string> Run<[DynamicallyAccessedMembers(DynamicallyAccessedMemberTypes.PublicProperties)] T>
    (
        bool legacy,
        string csv,
        CsvDiscriminator<T>? discriminator,
        bool hasHeader = true,
        CultureInfo? culture = null,
        IReadOnlyList<CsvColumnMap>? columns = null
    )
        where T : notnull
    {
        var log = new StringBuilder();
        var settings = new CsvReadSettings
        (
            culture ?? CultureInfo.InvariantCulture,
            AllowComments: false,
            Comment: '#',
            Delimiter: ",",
            Escape: '"',
            Encoding: Encoding.UTF8,
            HasHeaderRecord: hasHeader,
            IgnoreBlankLines: true,
            Quote: '"',
            TrimOptions: CsvTrimOptions.None,
            IsPolymorphic: discriminator is not null
        );

        void OnBadData(CsvBadDataInfo bad) => log.Append("bad data: ").Append(bad).Append('\n');

        void OnReadingException(CsvReadingExceptionInfo info) =>
            log.Append("reading exception: ").Append(info.LineNumber).Append('|').Append(info.ColumnNumber).Append('|').Append(info.ColumnName).Append('|').Append(info.ColumnValue).Append('|').Append(Describe(info.Exception)).Append('\n');

        using IParityRecordReader reader = legacy
            ? new LegacyRecordReader(new StringReader(csv), settings, OnBadData, OnReadingException)
            : new BinderRecordReader(new StringReader(csv), settings, OnBadData, OnReadingException);

        try
        {
            reader.Register(columns, discriminator);

            if (hasHeader)
            {
                await reader.ReadAsync();
                reader.ReadHeader();
                reader.ValidateHeader<T>();
            }
        }
        catch (Exception ex)
        {
            return log.Append("header: ").Append(Describe(ex)).ToString();
        }

        while (await reader.ReadAsync())
        {
            try
            {
                object? record;
                if (discriminator is null)
                {
                    record = reader.GetRecord<T>();
                }
                else
                {
                    var value = discriminator.ColumnName is null
                        ? reader.GetField(discriminator.ColumnIndex)
                        : reader.GetField(discriminator.ColumnName);

                    record = reader.GetRecord(discriminator.Mapping[value!]);
                }

                log.Append("record: ").Append(Describe(record)).Append('\n');
            }
            catch (Exception ex)
            {
                log.Append("failure: ").Append(Describe(ex)).Append('\n');
            }
        }

        return log.ToString();
    }



    private static string Describe(object? value)
    {
        switch (value)
        {
            case null:
                return "null";
            case CsvDataException error:
                return $"{error.GetType().Name} {error.Kind} '{error.Message}' line {error.LineNumber} column {error.ColumnNumber} '{error.ColumnName}' raw '{error.RawRecord}' inner {Describe(error.InnerException)}";
            case Exception ex:
                return $"{ex.GetType().FullName} '{ex.Message}' inner {Describe(ex.InnerException)}";
            case string text:
                return "'" + text + "'";
            case IDictionary<string, object?> fields:
                return value.GetType().Name + "{" + string.Join(", ", fields.Select(field => field.Key + "=" + Describe(field.Value))) + "}";
            case IEnumerable items:
                return value.GetType().Name + "[" + string.Join(", ", items.Cast<object?>().Select(Describe)) + "]";
            case IFormattable formattable:
                return formattable.ToString(null, CultureInfo.InvariantCulture);
        }

        var type = value.GetType();
        if (type.IsPrimitive || type.IsEnum)
        {
            // bool and char (the IFormattable ones returned above); string.Format is non-null on every target.
            return string.Format(CultureInfo.InvariantCulture, "{0}", value);
        }

        var properties = type
            .GetProperties(BindingFlags.Public | BindingFlags.Instance)
            .Where(p => p.GetIndexParameters().Length == 0 && p.GetMethod is not null)
            .OrderBy(p => p.Name, StringComparer.Ordinal)
            .Select(p => p.Name + "=" + Describe(p.GetValue(value)));

        return type.Name + "{" + string.Join(", ", properties) + "}";
    }



    private sealed class NoFields : ICsvFieldSource
    {
        private readonly bool _raisesEveryFailure;



        public NoFields(IReadOnlyList<string>? headerRecord = null, bool raisesEveryFailure = false)
        {
            HeaderRecord = headerRecord;
            _raisesEveryFailure = raisesEveryFailure;
        }



        public bool HasHeaderRecord => true;

        public CultureInfo Culture => CultureInfo.InvariantCulture;

        public IReadOnlyList<string>? HeaderRecord { get; }

        public int FieldCount => 0;

        public int GetFieldIndex(string? name, int index, bool isTryGet, bool isOptional) => -1;

        public string? GetField(int index) => null;

        public bool TryGetField(int index, out string? field)
        {
            field = null;
            return false;
        }

        public bool IsSourceFailure(Exception exception) => _raisesEveryFailure;
    }



    public enum Colour
    {
        Red,
        Blue,
    }



    // These types are shapes the record binder reflects over and constructs; their members and constructors are used by the binder, not by tests.
    // ReSharper disable ClassCannotBeInstantiated, NotAccessedPositionalProperty.Global, UnusedAutoPropertyAccessor.Global, UnusedAutoPropertyAccessor.Local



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

        [CsvColumn(Name = "amount", Format = "N", Default = "42")]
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
    public sealed record OuterPositional(int Id, Positional Inner);



    [ExcludeFromCodeCoverage]
    [StructLayout(LayoutKind.Auto)]
    public record struct Point
    {
        public int X { get; set; }

        public int Y { get; set; }
    }



    [ExcludeFromCodeCoverage]
    public sealed class ReadOnlyRow
    {
        public int Id { get; private set; }
    }



    [ExcludeFromCodeCoverage]
    public sealed class ThrowingSetter
    {
        private string? _value;

        public int Id { get; set; }

        public string? Value
        {
            get => _value;
            set => _value = string.Equals(value, "boom", StringComparison.Ordinal) ? throw new InvalidOperationException("setter failed") : value;
        }
    }



    [ExcludeFromCodeCoverage]
    public sealed class ThrowingConstructor
    {
        public ThrowingConstructor() => throw new InvalidOperationException("constructor failed");

        public int Id { get; set; }
    }



    [ExcludeFromCodeCoverage]
    public sealed class PrivateConstructor
    {
        private PrivateConstructor()
        {
        }

        public int Id { get; set; }
    }



    [ExcludeFromCodeCoverage]
    public sealed class Unconstructible
    {
        private Unconstructible(int seed, string text)
        {
            Value = seed + text.Length;
        }

        public int Value { get; set; }
    }



    [ExcludeFromCodeCoverage]
    public sealed class HasUnconstructible
    {
        public int Id { get; set; }

        public Unconstructible? Inner { get; set; }
    }



    [ExcludeFromCodeCoverage]
    public abstract class AbstractRow
    {
        public int Id { get; set; }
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
    public sealed class HoldsIndexer
    {
        public string Name { get; set; } = string.Empty;

        public WithIndexer Inner { get; set; } = new();
    }



    [ExcludeFromCodeCoverage]
    public sealed record PositionalWithIndexer(string Name, WithIndexer Inner);



    [ExcludeFromCodeCoverage]
    public sealed class Nullables
    {
        public int? Count { get; set; }

        public DateTime? When { get; set; }

        public bool? Flag { get; set; }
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



    [ExcludeFromCodeCoverage]
    public sealed class ConventionCulture
    {
        public decimal Amount { get; set; }
    }



    [ExcludeFromCodeCoverage]
    public class WithCollection
    {
        public int Id { get; set; }

        public List<int>? Values { get; set; }
    }



    public interface IShape
    {
    }



    [ExcludeFromCodeCoverage]
    public record struct Square(int Side) : IShape;



    [ExcludeFromCodeCoverage]
    public sealed record ShapeRecord(string Name, int Count, decimal Price) : IShape;



    [ExcludeFromCodeCoverage]
    public sealed class ShapeRecordWithDefault : IShape
    {
        [CsvColumn(Name = "Count")]
        public int Count { get; set; }

        [CsvColumn(Name = "Price", Default = "9.5")]
        public decimal Price { get; set; }
    }



    [ExcludeFromCodeCoverage]
    public record PositionalBase(string Name, int Count);



    [ExcludeFromCodeCoverage]
    public sealed record PositionalDerived(string Name, int Count) : PositionalBase(Name, Count);



    [ExcludeFromCodeCoverage]
    public sealed record PositionalWithAddress(int Id, Address Home);



    [ExcludeFromCodeCoverage]
    public sealed class ThrowsOnCreation
    {
        public ThrowsOnCreation() => throw new InvalidOperationException("thrown by a constructor");

        [CsvColumn(Index = 0)]
        public string? Name { get; set; }
    }



    [ExcludeFromCodeCoverage]
    public sealed class ThrowsParserException
    {
        [SuppressMessage("Minor Code Smell", "S2325:Methods and properties that don't access instance data should be static", Justification = "The binder needs an instance property whose setter throws.")]
        public int Id
        {
            get => 0;
            set => throw new CsvHelper.CsvHelperException(new CsvHelper.CsvContext(new CsvHelper.Configuration.CsvConfiguration(CultureInfo.InvariantCulture)), "thrown by a setter " + value.ToString(CultureInfo.InvariantCulture));
        }
    }



    [ExcludeFromCodeCoverage]
    public sealed class CollectionInReference
    {
        public int Id { get; set; }

        public WithCollection? Inner { get; set; }
    }



    [ExcludeFromCodeCoverage]
    public sealed record CollectionParameter(int Id, int[] Values);



    [ExcludeFromCodeCoverage]
    public sealed record CollectionInNestedParameter(int Id, CollectionParameter Inner);



    [ExcludeFromCodeCoverage]
    public sealed class Holder<T>
    {
        public int Id { get; set; }

        public T? Values { get; set; }
    }



    [ExcludeFromCodeCoverage]
    public sealed class Trailing<T>
    {
        public int Id { get; set; }

        public T? Values { get; set; }

        public string? Name { get; set; }
    }



    [ExcludeFromCodeCoverage]
    public sealed class Tagged<T>
    {
        public string? Kind { get; set; }

        public T? Values { get; set; }
    }



    [ExcludeFromCodeCoverage]
    public sealed class TaggedTrailing<T>
    {
        public string? Kind { get; set; }

        public string? Name { get; set; }

        public T? Values { get; set; }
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
    public sealed class Indexed<T>
    {
        [CsvColumn(Index = 1)]
        public T? Values { get; set; }

        [CsvColumn(Index = 0)]
        public int Id { get; set; }
    }



    [ExcludeFromCodeCoverage]
    public sealed class OptionalValues
    {
        public int Id { get; set; }

        [CsvColumn(Name = "v", Optional = true, Default = "7")]
        public List<int>? Values { get; set; }
    }



    [ExcludeFromCodeCoverage]
    public sealed class FormattedValues
    {
        public int Id { get; set; }

        [CsvColumn(Name = "v", Format = "yyyyMMdd")]
        public List<DateTime>? Values { get; set; }
    }



    [ExcludeFromCodeCoverage]
    public sealed class IndexedFormattedValues
    {
        [CsvColumn(Index = 0)]
        public int Id { get; set; }

        [CsvColumn(Index = 1, Format = "yyyyMMdd")]
        public List<DateTime>? Values { get; set; }
    }



    [ExcludeFromCodeCoverage]
    public sealed class NamedTagged<T>
    {
        [CsvColumn(Name = "kind")]
        public string? Kind { get; set; }

        [CsvColumn(Name = "v")]
        public T? Values { get; set; }
    }



    [ExcludeFromCodeCoverage]
    public sealed record EnumerableParameter(int Id, IEnumerable Values);



    [ExcludeFromCodeCoverage]
    public sealed record DictionaryParameter(int Id, IDictionary Values);



    [ExcludeFromCodeCoverage]
    public sealed record SetParameter(int Id, HashSet<int> Values);



    [ExcludeFromCodeCoverage]
    public sealed record ListParameter(int Id, List<int> Values);
}
