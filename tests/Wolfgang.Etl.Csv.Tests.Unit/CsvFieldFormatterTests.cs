using System;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.Reflection;
using Xunit;

namespace Wolfgang.Etl.Csv.Tests.Unit;

/// <summary>
/// Pins <see cref="CsvFieldFormatter"/>: the typed (non-boxing) formatters write the same text as the
/// reflection formatter, which applies <see cref="CsvValueConverter.Format"/> to the boxed value.
/// </summary>
public class CsvFieldFormatterTests
{
    private static readonly CultureInfo Invariant = CultureInfo.InvariantCulture;
    private static readonly CultureInfo German = new("de-DE");



    public static TheoryData<string, string?> Members => new()
    {
        { nameof(AllTypes.Text), null },
        { nameof(AllTypes.NullText), null },
        { nameof(AllTypes.Number), null },
        { nameof(AllTypes.Number), "D6" },
        { nameof(AllTypes.Amount), null },
        { nameof(AllTypes.Amount), "N2" },
        { nameof(AllTypes.NullableAmount), "F1" },
        { nameof(AllTypes.EmptyNullableAmount), "F1" },
        { nameof(AllTypes.When), "yyyy-MM-dd" },
        { nameof(AllTypes.When), null },
        { nameof(AllTypes.Flag), null },
        { nameof(AllTypes.NullableFlag), null },
        { nameof(AllTypes.EmptyNullableFlag), null },
        { nameof(AllTypes.Letter), null },
        { nameof(AllTypes.Id), "N" },
        { nameof(AllTypes.Kind), null },
        { nameof(AllTypes.Kind), "D" },
        { nameof(AllTypes.Boxed), "F3" },
        { nameof(AllTypes.Custom), "upper" },
        { nameof(AllTypes.NullCustom), "upper" },
        { nameof(AllTypes.Plain), null },
        { nameof(AllTypes.Point), null },
    };



    [Theory]
    [MemberData(nameof(Members))]
    public void Format_when_the_record_is_a_class_writes_what_the_reflection_formatter_writes(string member, string? format)
    {
        var property = typeof(AllTypes).GetProperty(member)!;
        var record = new AllTypes();

        foreach (var culture in new[] { Invariant, German })
        {
            Assert.Equal
            (
                CsvFieldFormatter.CreateReflection(property).Format(record, format, culture),
                CsvFieldFormatter.Create(property).Format(record, format, culture)
            );
        }
    }



    public static TheoryData<string, string?, string> ExpectedText => new()
    {
        { nameof(AllTypes.Text), null, "abc" },
        { nameof(AllTypes.NullText), null, "" },
        { nameof(AllTypes.Number), "D6", "000042" },
        { nameof(AllTypes.Amount), "N2", "1,234.50" },
        { nameof(AllTypes.NullableAmount), "F1", "2.5" },
        { nameof(AllTypes.EmptyNullableAmount), "F1", "" },
        { nameof(AllTypes.When), "yyyy-MM-dd", "2026-11-29" },
        { nameof(AllTypes.Flag), null, "True" },
        { nameof(AllTypes.NullableFlag), null, "False" },
        { nameof(AllTypes.EmptyNullableFlag), null, "" },
        { nameof(AllTypes.Letter), null, "z" },
        { nameof(AllTypes.Kind), null, "Second" },
        { nameof(AllTypes.Boxed), "F3", "1.500" },
        { nameof(AllTypes.Custom), "upper", "CUSTOM" },
        { nameof(AllTypes.Custom), "", "custom" },
        { nameof(AllTypes.NullCustom), null, "" },
        { nameof(AllTypes.Plain), null, "plain" },
        { nameof(AllTypes.Point), null, "(1,2)" },
        { nameof(AllTypes.NullTextPoint), null, "" },
    };



    [Theory]
    [MemberData(nameof(ExpectedText))]
    public void Format_when_the_record_is_a_class_writes_the_expected_text(string member, string? format, string expected)
    {
        var property = typeof(AllTypes).GetProperty(member)!;

        Assert.Equal(expected, CsvFieldFormatter.Create(property).Format(new AllTypes(), format, Invariant));
    }



    [Fact]
    public void Format_when_the_property_is_inherited_reads_it_from_a_derived_record()
    {
        var property = typeof(DerivedRecord).GetProperty(nameof(DerivedRecord.Number))!;

        Assert.Equal("7", CsvFieldFormatter.Create(property).Format(new DerivedRecord(), format: null, Invariant));
    }



    [Fact]
    public void Format_when_the_property_is_overridden_calls_the_override()
    {
        var property = typeof(BaseRecord).GetProperty(nameof(BaseRecord.Virtual))!;

        Assert.Equal("derived", CsvFieldFormatter.Create(property).Format(new DerivedRecord(), format: null, Invariant));
    }



    [Fact]
    public void Format_when_the_record_is_a_struct_reads_the_member()
    {
        var property = typeof(StructRecord).GetProperty(nameof(StructRecord.Number))!;

        Assert.Equal("9", CsvFieldFormatter.Create(property).Format(new StructRecord(9), format: null, Invariant));
    }



    [Fact]
    public void Format_when_the_property_is_declared_on_an_interface_reads_the_member()
    {
        var property = typeof(INumbered).GetProperty(nameof(INumbered.Number))!;

        Assert.Equal("7", CsvFieldFormatter.Create(property).Format(new DerivedRecord(), format: null, Invariant));
    }



    [Fact]
    public void Format_when_the_getter_throws_surfaces_the_getter_exception()
    {
        var property = typeof(ThrowingRecord).GetProperty(nameof(ThrowingRecord.Number))!;

        var ex = Assert.Throws<InvalidOperationException>
        (
            () => CsvFieldFormatter.Create(property).Format(new ThrowingRecord(), format: null, Invariant)
        );

        Assert.Equal("getter failed", ex.Message);
    }



    [Fact]
    public void Format_when_the_reflection_getter_throws_surfaces_the_getter_exception()
    {
        var property = typeof(ThrowingRecord).GetProperty(nameof(ThrowingRecord.Number))!;

        var ex = Assert.Throws<InvalidOperationException>
        (
            () => CsvFieldFormatter.CreateReflection(property).Format(new ThrowingRecord(), format: null, Invariant)
        );

        Assert.Equal("getter failed", ex.Message);
    }



#if NET5_0_OR_GREATER
    [Fact]
    public void Create_when_the_member_type_is_by_ref_like_returns_a_formatter()
    {
        var property = typeof(SpanRecord).GetProperty(nameof(SpanRecord.Values))!;

        Assert.NotNull(CsvFieldFormatter.Create(property));
    }



    [ExcludeFromCodeCoverage]
    public sealed class SpanRecord
    {
        public Span<int> Values => Span<int>.Empty;
    }
#endif



#if NETCOREAPP3_0_OR_GREATER
    [Fact]
    public void Format_when_the_member_is_a_value_type_allocates_less_than_the_reflection_formatter()
    {
        var property = typeof(AllTypes).GetProperty(nameof(AllTypes.Amount))!;
        var typed = CsvFieldFormatter.Create(property);
        var reflection = CsvFieldFormatter.CreateReflection(property);
        var record = new AllTypes();

        var typedBytes = MeasureAllocatedBytes(typed, record);
        var reflectionBytes = MeasureAllocatedBytes(reflection, record);

        Assert.True
        (
            typedBytes < reflectionBytes,
            $"typed {typedBytes} bytes, reflection {reflectionBytes} bytes"
        );
    }



    private static long MeasureAllocatedBytes(CsvFieldFormatter formatter, object record)
    {
        // Warm up so the JIT and any one-time caches are out of the measurement.
        formatter.Format(record, format: null, Invariant);

        var before = GC.GetAllocatedBytesForCurrentThread();
        for (var i = 0; i < 1_000; i++)
        {
            formatter.Format(record, format: null, Invariant);
        }

        return GC.GetAllocatedBytesForCurrentThread() - before;
    }
#endif



    public enum Kind
    {
        First = 1,
        Second = 2,
    }



    [ExcludeFromCodeCoverage]
    public sealed class AllTypes
    {
        public string Text { get; set; } = "abc";

        public string? NullText { get; set; }

        public int Number { get; set; } = 42;

        public decimal Amount { get; set; } = 1234.5m;

        public double? NullableAmount { get; set; } = 2.5;

        public double? EmptyNullableAmount { get; set; }

        public DateTime When { get; set; } = new(2026, 11, 29, 13, 45, 0, DateTimeKind.Unspecified);

        public bool Flag { get; set; } = true;

        public bool? NullableFlag { get; set; } = false;

        public bool? EmptyNullableFlag { get; set; }

        public char Letter { get; set; } = 'z';

        public Guid Id { get; set; } = new("0f8fad5b-d9cb-469f-a165-70867728950e");

        public Kind Kind { get; set; } = Kind.Second;

        public object Boxed { get; set; } = 1.5;

        public CustomFormattable Custom { get; set; } = new();

        public CustomFormattable? NullCustom { get; set; }

        public PlainClass Plain { get; set; } = new();

        public PlainStruct Point { get; set; } = new(1, 2);

        public NullTextStruct NullTextPoint { get; set; }
    }



    [ExcludeFromCodeCoverage]
    public sealed class CustomFormattable : IFormattable
    {
        public string ToString(string? format, IFormatProvider? formatProvider) =>
            string.Equals(format, "upper", StringComparison.Ordinal) ? "CUSTOM" : "custom";
    }



    [ExcludeFromCodeCoverage]
    public sealed class PlainClass
    {
        public override string ToString() => "plain";
    }



    [ExcludeFromCodeCoverage]
    public readonly record struct PlainStruct(int X, int Y)
    {
        public override string ToString() => $"({X},{Y})";
    }



    [ExcludeFromCodeCoverage]
    public readonly record struct NullTextStruct
    {
        public override string? ToString() => null;
    }



    public interface INumbered
    {
        int Number { get; }
    }



    [ExcludeFromCodeCoverage]
    public class BaseRecord : INumbered
    {
        public int Number { get; set; } = 7;

        public virtual string Virtual => "base";
    }



    [ExcludeFromCodeCoverage]
    public sealed class DerivedRecord : BaseRecord
    {
        public override string Virtual => "derived";
    }



    [ExcludeFromCodeCoverage]
    public readonly record struct StructRecord(int Number);



    [ExcludeFromCodeCoverage]
    public sealed class ThrowingRecord
    {
        public int Number => throw new InvalidOperationException("getter failed");
    }
}
