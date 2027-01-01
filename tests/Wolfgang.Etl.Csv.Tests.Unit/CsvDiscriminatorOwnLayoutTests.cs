using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Xunit;

namespace Wolfgang.Etl.Csv.Tests.Unit;

/// <summary>
/// A discriminator type with no layout of its own binds with its own convention layout, never its base
/// type's, whatever order the types are first met in (#984).
/// </summary>
public class CsvDiscriminatorOwnLayoutTests
{
    private static async Task<List<Shape>> ExtractAsync(string csv, CsvExtractorOptions<Shape> options)
    {
        using var reader = new StreamReader(new MemoryStream(Encoding.UTF8.GetBytes(csv)), Encoding.UTF8);
        var sut = new CsvExtractor<Shape>(reader, options);

        var rows = new List<Shape>();
        await foreach (var row in sut.ExtractAsync())
        {
            rows.Add(row);
        }

        return rows;
    }



    private static async Task<string> LoadAsync(IEnumerable<Shape> items, CsvLoaderOptions<Shape> options)
    {
        using var stream = new MemoryStream();
        using (var writer = new StreamWriter(stream, new UTF8Encoding(encoderShouldEmitUTF8Identifier: false), 1024, leaveOpen: true))
        {
            var sut = new CsvLoader<Shape>(writer, options);

            await sut.LoadAsync(items.ToAsyncEnumerable());
        }

        return Encoding.UTF8.GetString(stream.ToArray());
    }



    private static CsvDiscriminator<Shape> ByName() =>
        new CsvDiscriminatorBuilder<Shape>("Kind")
            .Map<Circle>("C")
            .Map<Square>("S")
            .Build();



    // A headerless convention layout numbers a type's own properties first, then its base type's, so a
    // Circle row is Radius,Kind and the discriminator sits in column 1.
    private static CsvDiscriminator<Shape> ByIndexYieldingUnknownAsBase() =>
        new CsvDiscriminatorBuilder<Shape>(1)
            .Map<Circle>("C")
            .Map<Square>("S")
            .OnUnknown(CsvDiscriminatorAction.YieldAsBase)
            .Build();



    [Fact]
    public async Task Convention_discriminator_types_read_their_own_columns_by_header()
    {
        const string csv =
            "Kind,Radius,Side\n" +
            "C,2.5,\n" +
            "S,,3\n";

        var rows = await ExtractAsync(csv, new CsvExtractorOptions<Shape> { Discriminator = ByName() });

        Assert.Equal
        (
            new Shape[] { new Circle { Kind = "C", Radius = 2.5m }, new Square { Kind = "S", Side = 3m } },
            rows
        );
    }



    [Fact]
    public async Task A_base_row_read_first_does_not_lend_its_layout_to_a_later_convention_row()
    {
        const string csv =
            "X,Q\n" +
            "2.5,C\n";

        var rows = await ExtractAsync
        (
            csv,
            new CsvExtractorOptions<Shape> { HasHeaderRecord = false, Discriminator = ByIndexYieldingUnknownAsBase() }
        );

        Assert.Equal
        (
            new Shape[] { new Shape { Kind = "X" }, new Circle { Kind = "C", Radius = 2.5m } },
            rows
        );
    }



    [Fact]
    public async Task A_schema_for_the_base_type_does_not_replace_a_convention_discriminator_type_layout()
    {
        var schema = new CsvSchemaBuilder<Shape>()
            .Column(shape => shape.Kind, name: "Kind")
            .Build();

        const string csv =
            "Kind,Radius\n" +
            "C,2.5\n";

        var rows = await ExtractAsync(csv, new CsvExtractorOptions<Shape> { Schema = schema, Discriminator = ByName() });

        Assert.Equal
        (
            new Circle { Kind = "C", Radius = 2.5m },
            Assert.Single(rows)
        );
    }



    [Fact]
    public async Task A_base_record_written_first_does_not_lend_its_layout_to_a_later_convention_record()
    {
        var output = await LoadAsync
        (
            new Shape[] { new Shape { Kind = "X" }, new Circle { Kind = "C", Radius = 2.5m } },
            new CsvLoaderOptions<Shape> { HasHeaderRecord = false, Discriminator = ByIndexYieldingUnknownAsBase() }
        );

        Assert.Equal
        (
            "X\r\n2.5,C\r\n",
            output
        );
    }



    public record Shape
    {
        public string Kind { get; set; } = string.Empty;
    }



    public record Circle : Shape
    {
        public decimal Radius { get; set; }
    }



    public record Square : Shape
    {
        public decimal Side { get; set; }
    }
}
