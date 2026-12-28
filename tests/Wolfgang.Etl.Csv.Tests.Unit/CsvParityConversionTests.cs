using System;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.Threading.Tasks;
using Xunit;

namespace Wolfgang.Etl.Csv.Tests.Unit;

/// <summary>
/// Engine parity (#933): how each supported value type is written and read, under an explicit
/// <c>Culture</c> (#467). Every expectation is what the library does today, so a change of CSV engine
/// that formats or parses a value differently fails here first.
/// </summary>
public sealed class CsvParityConversionTests
{
    private static readonly ConversionRow Sample = new()
    {
        When = new DateTime(2026, 12, 31, 13, 45, 30),
        At = new DateTimeOffset(2026, 12, 31, 13, 45, 30, TimeSpan.FromHours(2)),
        Span = new TimeSpan(1, 2, 3, 4),
        Amount = 1234.5m,
        Ratio = 0.25,
    };



    [Theory]
    [InlineData("", "12/31/2026 13:45:30,12/31/2026 13:45:30 +02:00,1.02:03:04,1234.5,0.25")]
    [InlineData("de-DE", "31.12.2026 13:45:30,31.12.2026 13:45:30 +02:00,1.02:03:04,\"1234,5\",\"0,25\"")]
    [InlineData("fr-FR", "31/12/2026 13:45:30,31/12/2026 13:45:30 +02:00,1.02:03:04,\"1234,5\",\"0,25\"")]
    [InlineData("ja-JP", "2026/12/31 13:45:30,2026/12/31 13:45:30 +02:00,1.02:03:04,1234.5,0.25")]
    public async Task Each_value_type_is_written_in_the_general_format_of_the_Culture(string culture, string expectedRecord)
    {
        var text = await CsvParityIo.WriteAsync
        (
            new CsvLoaderOptions<ConversionRow> { Culture = new CultureInfo(culture) },
            Sample
        );

        Assert.Equal
        (
            "When,At,Span,Amount,Ratio\r\n" + expectedRecord + "\r\n",
            text
        );
    }



    [Theory]
    [InlineData("")]
    [InlineData("de-DE")]
    [InlineData("fr-FR")]
    [InlineData("ja-JP")]
    public async Task Each_value_type_round_trips_under_the_same_Culture(string culture)
    {
        var info = new CultureInfo(culture);

        var read = await CsvParityIo.RoundTripAsync
        (
            Sample,
            new CsvLoaderOptions<ConversionRow> { Culture = info },
            new CsvExtractorOptions<ConversionRow> { Culture = info }
        );

        Assert.Equal(Sample, read);
    }



    [Fact]
    public async Task A_decimal_comma_read_under_the_invariant_Culture_is_taken_as_a_thousands_separator()
    {
        var rows = await CsvParityIo.ReadAsync
        (
            "Name,Price\r\nWidget,\"1234,5\"\r\n",
            new CsvExtractorOptions<PriceRow> { Culture = CultureInfo.InvariantCulture }
        );

        Assert.Equal(12345m, Assert.Single(rows).Price);
    }



    [Fact]
    public async Task A_DateTime_written_in_the_general_format_drops_its_fractional_seconds()
    {
        var precise = Sample with { When = new DateTime(2026, 12, 31, 13, 45, 30, 123) };

        var read = await CsvParityIo.RoundTripAsync
        (
            precise,
            new CsvLoaderOptions<ConversionRow> { Culture = CultureInfo.InvariantCulture },
            new CsvExtractorOptions<ConversionRow> { Culture = CultureInfo.InvariantCulture }
        );

        Assert.Equal(new DateTime(2026, 12, 31, 13, 45, 30), read.When);
    }



    [Fact]
    public async Task A_DateTime_is_read_back_with_an_unspecified_Kind()
    {
        var utc = Sample with { When = new DateTime(2026, 12, 31, 13, 45, 30, DateTimeKind.Utc) };

        var read = await CsvParityIo.RoundTripAsync
        (
            utc,
            new CsvLoaderOptions<ConversionRow> { Culture = CultureInfo.InvariantCulture },
            new CsvExtractorOptions<ConversionRow> { Culture = CultureInfo.InvariantCulture }
        );

        Assert.Equal(DateTimeKind.Unspecified, read.When.Kind);
    }



    [Fact]
    public async Task A_double_that_needs_seventeen_digits_round_trips_exactly()
    {
        var value = 0.1 + 0.2;

        var read = await CsvParityIo.RoundTripAsync
        (
            Sample with { Ratio = value },
            new CsvLoaderOptions<ConversionRow> { Culture = CultureInfo.InvariantCulture },
            new CsvExtractorOptions<ConversionRow> { Culture = CultureInfo.InvariantCulture }
        );

        Assert.Equal(value, read.Ratio);
    }



    [Theory]
    [InlineData("true", true)]
    [InlineData("True", true)]
    [InlineData("TRUE", true)]
    [InlineData(" true ", true)]
    [InlineData("1", true)]
    [InlineData("false", false)]
    [InlineData("False", false)]
    [InlineData("FALSE", false)]
    [InlineData("0", false)]
    public async Task These_bool_spellings_are_accepted_on_read(string field, bool expected)
    {
        var rows = await CsvParityIo.ReadAsync<FlagRow>("Flag\r\n\"" + field + "\"\r\n");

        Assert.Equal(expected, Assert.Single(rows).Flag);
    }



    [Theory]
    [InlineData("yes")]
    [InlineData("no")]
    [InlineData("y")]
    [InlineData("t")]
    [InlineData("2")]
    public async Task These_bool_spellings_are_rejected_on_read(string field)
    {
        var error = await CsvParityIo.ReadFailureAsync<FlagRow>("Flag\r\n" + field + "\r\n");

        Assert.Equal(CsvDataErrorKind.Conversion, error.Kind);
    }



    [Fact]
    public async Task A_bool_is_written_as_True_or_False()
    {
        var text = await CsvParityIo.WriteAsync(null, new FlagRow { Flag = true }, new FlagRow { Flag = false });

        Assert.Equal("Flag\r\nTrue\r\nFalse\r\n", text);
    }



    [Theory]
    [InlineData("Green", Shade.Green)]
    [InlineData("2", Shade.Green)]
    [InlineData("99", (Shade)99)]
    public async Task An_enum_is_read_by_name_or_by_number(string field, Shade expected)
    {
        var rows = await CsvParityIo.ReadAsync<ShadeRow>("Color\r\n" + field + "\r\n");

        Assert.Equal(expected, Assert.Single(rows).Color);
    }



    [Theory]
    [InlineData("Purple")]
    [InlineData("green")]
    [InlineData("GREEN")]
    public async Task An_unknown_or_differently_cased_enum_name_is_a_conversion_error(string field)
    {
        var error = await CsvParityIo.ReadFailureAsync<ShadeRow>("Color\r\n" + field + "\r\n");

        Assert.Equal(CsvDataErrorKind.Conversion, error.Kind);
    }



    [Fact]
    public async Task An_enum_is_written_by_name()
    {
        var text = await CsvParityIo.WriteAsync(null, new ShadeRow { Color = Shade.Blue });

        Assert.Equal("Color\r\nBlue\r\n", text);
    }



    // The field text is built from the Guid with a format specifier: a 32-digit hex literal in source
    // reads to secret scanners as a key.
    [Theory]
    [InlineData("D", false)]
    [InlineData("D", true)]
    [InlineData("N", false)]
    [InlineData("B", false)]
    public async Task A_Guid_is_read_in_any_standard_format(string format, bool upperCase)
    {
        var expected = new Guid("0f8fad5b-d9cb-469f-a165-70867728950e");
        var field = expected.ToString(format);
        if (upperCase)
        {
            field = field.ToUpperInvariant();
        }

        var rows = await CsvParityIo.ReadAsync<GuidRow>("Id\r\n" + field + "\r\n");

        Assert.Equal(expected, Assert.Single(rows).Id);
    }



    [Fact]
    public async Task A_Guid_is_written_lower_case_with_hyphens()
    {
        var text = await CsvParityIo.WriteAsync
        (
            null,
            new GuidRow { Id = new Guid("0F8FAD5B-D9CB-469F-A165-70867728950E") }
        );

        Assert.Equal("Id\r\n0f8fad5b-d9cb-469f-a165-70867728950e\r\n", text);
    }



    [Fact]
    public async Task Blank_fields_read_as_null_for_nullable_types_and_empty_for_a_string()
    {
        var rows = await CsvParityIo.ReadAsync<NullableRow>("Count,When,Id,Flag,Color,Amount,Note\r\n,,,,,,\r\n");

        Assert.Equal(new NullableRow { Note = string.Empty }, Assert.Single(rows));
    }



    [Fact]
    public async Task Null_values_are_written_as_empty_fields()
    {
        var text = await CsvParityIo.WriteAsync(null, new NullableRow());

        Assert.Equal("Count,When,Id,Flag,Color,Amount,Note\r\n,,,,,,\r\n", text);
    }



    [Fact]
    public async Task Nullable_values_round_trip()
    {
        var row = new NullableRow
        {
            Count = 3,
            When = new DateTime(2026, 1, 2, 3, 4, 5),
            Id = new Guid("0f8fad5b-d9cb-469f-a165-70867728950e"),
            Flag = false,
            Color = Shade.Red,
            Amount = -0.5m,
            Note = "x",
        };

        var read = await CsvParityIo.RoundTripAsync
        (
            row,
            new CsvLoaderOptions<NullableRow> { Culture = CultureInfo.InvariantCulture },
            new CsvExtractorOptions<NullableRow> { Culture = CultureInfo.InvariantCulture }
        );

        Assert.Equal(row, read);
    }



    [Fact]
    public async Task A_blank_field_for_a_non_nullable_bool_is_a_conversion_error()
    {
        var error = await CsvParityIo.ReadFailureAsync<FlagRow>("Flag\r\n\"\"\r\n");

        Assert.Equal(CsvDataErrorKind.Conversion, error.Kind);
    }



    [Fact]
    public async Task A_Format_on_the_column_is_used_both_ways()
    {
        var row = new FormattedRow { Day = new DateTime(2026, 7, 4) };

        var text = await CsvParityIo.WriteAsync(null, row);
        var read = Assert.Single(await CsvParityIo.ReadAsync<FormattedRow>(text));

        Assert.Equal("Day\r\n20260704\r\n", text);
        Assert.Equal(row, read);
    }



    public enum Shade
    {
        Red = 1,
        Green = 2,
        Blue = 4,
    }



    // These rows are bound by the CSV engine through reflection, so accessors no test calls are still used.
    // ReSharper disable UnusedAutoPropertyAccessor.Global



    [ExcludeFromCodeCoverage]
    public sealed record ConversionRow
    {
        public DateTime When { get; init; }



        public DateTimeOffset At { get; init; }



        public TimeSpan Span { get; init; }



        public decimal Amount { get; init; }



        public double Ratio { get; init; }
    }



    [ExcludeFromCodeCoverage]
    public sealed record PriceRow
    {
        public string Name { get; init; } = string.Empty;



        public decimal Price { get; init; }
    }



    [ExcludeFromCodeCoverage]
    public sealed record FlagRow
    {
        public bool Flag { get; init; }
    }



    [ExcludeFromCodeCoverage]
    public sealed record ShadeRow
    {
        public Shade Color { get; init; }
    }



    [ExcludeFromCodeCoverage]
    public sealed record GuidRow
    {
        public Guid Id { get; init; }
    }



    [ExcludeFromCodeCoverage]
    public sealed record FormattedRow
    {
        [CsvColumn(Format = "yyyyMMdd")]
        public DateTime Day { get; init; }
    }



    [ExcludeFromCodeCoverage]
    public sealed record NullableRow
    {
        public int? Count { get; init; }



        public DateTime? When { get; init; }



        public Guid? Id { get; init; }



        public bool? Flag { get; init; }



        public Shade? Color { get; init; }



        public decimal? Amount { get; init; }



        public string? Note { get; init; }
    }
}
