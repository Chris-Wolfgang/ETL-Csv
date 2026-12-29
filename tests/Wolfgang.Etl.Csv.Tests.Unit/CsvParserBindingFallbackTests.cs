using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Dynamic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Xunit;

namespace Wolfgang.Etl.Csv.Tests.Unit;

// Record shapes CsvHelper used to bind for the library (#931): layouts with collection-typed members,
// which it still binds, and rows read as object (dynamic rows) and dictionary or dynamic records written,
// which the library's binder now binds. These tests pin that those runs keep working end to end.
public class CsvParserBindingFallbackTests
{
    private static readonly UTF8Encoding Utf8NoBom = new(encoderShouldEmitUTF8Identifier: false);



    private static StreamReader ReaderOver(string content) => new(new MemoryStream(Utf8NoBom.GetBytes(content)), Utf8NoBom);



    private static async Task<string> LoadAsync<[DynamicallyAccessedMembers(DynamicallyAccessedMemberTypes.PublicProperties)] T>(IEnumerable<T> records)
        where T : notnull
    {
        using var stream = new MemoryStream();
        using (var writer = new StreamWriter(stream, Utf8NoBom, 1024, leaveOpen: true))
        {
            var sut = new CsvLoader<T>(writer, new CsvLoaderOptions<T> { LeaveOpen = true, HasHeaderRecord = false });
            await sut.LoadAsync(records.ToAsyncEnumerable());
        }

        return Utf8NoBom.GetString(stream.ToArray()).Trim();
    }



    [Fact]
    public async Task Rows_read_as_object_are_dynamic_rows()
    {
        using var reader = ReaderOver("Id,Name\n1,a\n2,b\n");
        var sut = new CsvExtractor<object>(reader, new CsvExtractorOptions<object>());

        var rows = new List<object>();
        await foreach (var row in sut.ExtractAsync())
        {
            rows.Add(row);
        }

        Assert.Equal
        (
            new[] { "FastDynamicObject", "FastDynamicObject" },
            rows.Select(r => r.GetType().Name).ToArray()
        );
    }



    [Fact]
    public async Task A_headerless_layout_with_a_collection_member_reads_the_rest_of_the_row_into_it()
    {
        using var reader = ReaderOver("1,2,3\n");
        var sut = new CsvExtractor<WithValues>(reader, new CsvExtractorOptions<WithValues> { HasHeaderRecord = false });

        var rows = new List<WithValues>();
        await foreach (var row in sut.ExtractAsync())
        {
            rows.Add(row);
        }

        Assert.Equal
        (
            "1:2,3",
            rows.Single().Id + ":" + string.Join(",", rows.Single().Values!)
        );
    }



    [Fact]
    public async Task An_attributed_collection_member_writes_each_item_as_a_field()
    {
        var text = await LoadAsync(new[] { new AttributedValues { Values = new List<int> { 4, 5 } } });

        Assert.Equal("4,5", text);
    }



    [Fact]
    public async Task Dynamic_records_are_written_by_their_own_members()
    {
        var record = new ExpandoObject();
        var members = (IDictionary<string, object?>)record;
        members["Id"] = 1;
        members["Name"] = "a";

        var text = await LoadAsync(new[] { record });

        Assert.Equal("1,a", text);
    }



    [Fact]
    public void A_runtime_type_column_layout_still_builds_a_class_map_for_the_parser()
    {
        var map = CsvClassMapFactory.BuildFromColumnMaps(typeof(WithValues), new[] { new CsvColumnMap("Id") });

        Assert.Equal(typeof(WithValues), map.ClassType);
    }



    [ExcludeFromCodeCoverage]
    public sealed class WithValues
    {
        public int Id { get; set; }

        public List<int>? Values { get; set; }
    }



    [ExcludeFromCodeCoverage]
    public sealed class AttributedValues
    {
        // ReSharper disable once UnusedAutoPropertyAccessor.Global -- the CSV engine reads it through reflection.
        [CsvColumn(Name = "values")]
        public List<int>? Values { get; set; }
    }
}
