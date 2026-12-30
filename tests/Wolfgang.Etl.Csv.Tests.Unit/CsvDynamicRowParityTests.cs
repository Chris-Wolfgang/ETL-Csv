using System;
using System.Collections;
using System.Collections.Generic;
using System.Dynamic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;
using Wolfgang.Etl.Csv.Binding;
using Wolfgang.Etl.Csv.Engine;
using Wolfgang.Etl.Csv.Tests.Unit.Legacy;
using Xunit;

namespace Wolfgang.Etl.Csv.Tests.Unit;

// A row read as object (#931) must behave exactly as the dynamic row CsvHelper 33 returned. Each operation
// runs on a row bound by CsvHelper and on one bound by the library's binder, and everything it shows (the
// result, or the exception's type and message, and the row afterwards) must match.
public class CsvDynamicRowParityTests
{
    private const string Csv = "Id,Name,Count\n1,a,2\n";

    private static readonly Dictionary<string, Func<object, string>> Operations = new(StringComparer.Ordinal)
    {
        ["dynamic member"] = row => Show(((dynamic)row).Name),
        ["dynamic member named like a dictionary member"] = row => Show(((dynamic)row).Count),
        ["missing dynamic member"] = row => Show(((dynamic)row).Other),
        ["dynamic member set"] = row => Run(() => ((dynamic)row).Other = 5),
        ["dynamic member set over a field"] = row => Run(() => ((dynamic)row).Id = null),
        ["dynamic member invoked"] = row => Show(((dynamic)row).Name()),
        ["missing dynamic member invoked"] = row => Show(((dynamic)row).Other()),
        ["dynamic conversion"] = row => Show((IDictionary<string, object?>)(dynamic)row),
        ["dynamic member names"] = row => string.Join(",", ((IDynamicMetaObjectProvider)row).GetMetaObject(Expression.Parameter(typeof(object), "row")).GetDynamicMemberNames()),
        ["indexer"] = row => Show(Fields(row)["Id"]),
        ["missing indexer"] = row => Show(Fields(row)["Other"]),
        ["indexer set"] = row => Run(() => Fields(row)["Other"] = 3),
        ["keys"] = row => string.Join(",", Fields(row).Keys),
        ["values"] = row => string.Join(",", Fields(row).Values),
        ["count"] = row => Show(Fields(row).Count),
        ["read only"] = row => Show(Fields(row).IsReadOnly),
        ["contains key"] = row => Show(Fields(row).ContainsKey("Id")) + Show(Fields(row).ContainsKey("id")),
        ["try get value"] = row => Show(Fields(row).TryGetValue("Name", out var found)) + Show(found) + Show(Fields(row).TryGetValue("Other", out var missing)) + Show(missing),
        ["add"] = row => Run(() => Fields(row).Add("Other", 1)),
        ["add over a field"] = row => Run(() => Fields(row).Add("Id", 9)),
        ["add pair"] = row => Run(() => Fields(row).Add(new KeyValuePair<string, object?>("Id", 8))),
        ["contains pair"] = row => Show(Fields(row).Contains(new KeyValuePair<string, object?>("Id", "1"))) + Show(Fields(row).Contains(new KeyValuePair<string, object?>("Id", "2"))),
        ["remove"] = row => Show(Fields(row).Remove("Id")) + Show(Fields(row).Remove("Other")),
        ["remove pair whatever its value"] = row => Show(Fields(row).Remove(new KeyValuePair<string, object?>("Id", "not the value"))),
        ["clear"] = row => Run(() => Fields(row).Clear()),
        ["copy"] = row => CopyTo(row, new KeyValuePair<string, object?>[4], 1),
        ["copy at the start of the array"] = row => CopyTo(row, new KeyValuePair<string, object?>[3], 0),
        ["copy at a negative index"] = row => CopyTo(row, new KeyValuePair<string, object?>[4], -1),
        ["copy at the end of the array"] = row => CopyTo(row, new KeyValuePair<string, object?>[4], 4),
        ["copy into too small an array"] = row => CopyTo(row, new KeyValuePair<string, object?>[4], 2),
        ["enumerate"] = row => string.Join(",", Fields(row).Select(pair => pair.Key + "=" + pair.Value)),
        ["enumerate untyped"] = row => string.Join(",", ((IEnumerable)row).Cast<object>()),
    };



    public static IEnumerable<object[]> OperationNames() =>
        Operations.Keys.Select(name => new object[] { name });



    [Theory]
    [MemberData(nameof(OperationNames))]
    public async Task A_row_read_as_object_behaves_as_CsvHelper_s(string operation)
    {
        // The one difference (#932): a missing field throws KeyNotFoundException where CsvHelper's row threw
        // its own exception, with the same message.
        const string LegacyMissingField = "threw CsvHelper.CsvHelperException: ";
        var legacy = Apply(operation, await ReadRowAsync(legacy: true));
        var expected = legacy.StartsWith(LegacyMissingField, StringComparison.Ordinal)
            ? "threw " + typeof(KeyNotFoundException).FullName + ": " + legacy.Substring(LegacyMissingField.Length)
            : legacy;
        var actual = Apply(operation, await ReadRowAsync(legacy: false));

        Assert.Equal
        (
            expected,
            actual
        );
    }



    [Fact]
    public async Task A_row_read_as_object_keeps_the_type_name_rows_always_had()
    {
        var legacy = await ReadRowAsync(legacy: true);
        var row = await ReadRowAsync(legacy: false);

        Assert.Equal
        (
            (legacy.GetType().Name, typeof(FastDynamicObject)),
            (row.GetType().Name, row.GetType())
        );
    }



    private static string Apply(string operation, object row)
    {
        string result;
        try
        {
            result = Operations[operation](row);
        }
        catch (Exception ex)
        {
            result = "threw " + ex.GetType().FullName + ": " + ex.Message;
        }

        return result + " | row " + Show(row);
    }



    private static IDictionary<string, object?> Fields(object row) => (IDictionary<string, object?>)row;



    private static string Run(Action action)
    {
        action();
        return "done";
    }



    private static string CopyTo(object row, KeyValuePair<string, object?>[] array, int index)
    {
        Fields(row).CopyTo(array, index);
        return string.Join(",", array.Select(pair => pair.Key + "=" + pair.Value));
    }



    private static string Show(object? value) => value switch
    {
        null => "null",
        IDictionary<string, object?> fields => "{" + string.Join(", ", fields.Select(field => field.Key + "=" + Show(field.Value))) + "}",
        IFormattable formattable => formattable.ToString(format: null, CultureInfo.InvariantCulture) + ":" + value.GetType().Name,
        _ => value + ":" + value.GetType().Name,
    };



    private static async Task<object> ReadRowAsync(bool legacy)
    {
        var settings = new CsvReadSettings
        (
            CultureInfo.InvariantCulture,
            AllowComments: false,
            Comment: '#',
            Delimiter: ",",
            Escape: '"',
            Encoding: Encoding.UTF8,
            HasHeaderRecord: true,
            IgnoreBlankLines: true,
            Quote: '"',
            TrimOptions: CsvTrimOptions.None,
            IsPolymorphic: false
        );

        using IParityRecordReader reader = legacy
            ? new LegacyRecordReader(new StringReader(Csv), settings, _ => { }, _ => { })
            : new BinderRecordReader(new StringReader(Csv), settings, _ => { }, _ => { });

        reader.Register<object>(columns: null, discriminator: null);

        await reader.ReadAsync();
        reader.ReadHeader();
        await reader.ReadAsync();

        return reader.GetRecord<object>()!;
    }
}
