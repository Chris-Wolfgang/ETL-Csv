using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Numerics;
using CsvHelper;
using CsvHelper.Configuration;
using CsvHelper.TypeConversion;
using Wolfgang.Etl.Csv.Binding;
using Xunit;

namespace Wolfgang.Etl.Csv.Tests.Unit;

// The library-owned value converters (#931) must read and write every supported type exactly as
// CsvHelper 33's converters did. These tests run both over the same matrix of texts, values, cultures
// and formats and compare the results, failures included.
public class CsvValueConverterParityTests
{
    private static readonly CultureInfo[] Cultures =
    {
        CultureInfo.InvariantCulture,
        CultureInfo.GetCultureInfo("en-US"),
        CultureInfo.GetCultureInfo("de-DE"),
        CultureInfo.GetCultureInfo("fr-FR"),
    };

    private static readonly string?[] Integers = { null, "", "12", " 12 ", "-5", "+7", "1,234", "1.234", "1 234", "12a", "0x1F", "300", "-129", "99999999999999999999999" };

    private static readonly string?[] Reals = { null, "", "1234,5", "1234.5", "1,234.5", "1.234,5", "1e3", " 7 ", "-0", "NaN", "Infinity", "abc", "1 234,5" };



    public static IEnumerable<object[]> ReadCases()
    {
        yield return Case(typeof(int), Integers);
        yield return Case(typeof(short), Integers);
        yield return Case(typeof(long), Integers);
        yield return Case(typeof(byte), Integers);
        yield return Case(typeof(sbyte), Integers);
        yield return Case(typeof(ushort), Integers);
        yield return Case(typeof(uint), Integers);
        yield return Case(typeof(ulong), Integers);
        yield return Case(typeof(BigInteger), Integers);
        yield return Case(typeof(decimal), Reals);
        yield return Case(typeof(double), Reals);
        yield return Case(typeof(float), Reals);
        yield return Case(typeof(bool), null, "", "true", "False", " true ", "TRUE", "1", "0", " 1 ", "2", "-1", "yes", "no", "y", "t");
        yield return Case(typeof(char), null, "", " ", "a", " a ", "ab", "\t");
        yield return Formatted(typeof(DateTime), new[] { null, "yyyyMMdd", "dd/MM/yyyy HH:mm" }, null, "", "2024-01-02", "02/01/2024", "01/02/2024", "2024-01-02T03:04:05.678Z", "2024-01-02 10:00:00+02:00", "20240102", "02/01/2024 10:30", "xx");
        yield return Formatted(typeof(DateTimeOffset), new[] { null, "yyyyMMdd" }, null, "", "2024-01-02", "02/01/2024", "2024-01-02T03:04:05.678Z", "2024-01-02 10:00:00+02:00", "20240102", "xx");
        yield return Formatted(typeof(TimeSpan), new[] { null, @"hh\:mm" }, null, "", "01:02:03", "1.02:03:04", "1:2", "10:30", "1,5", "abc");
        // The "N" form is built, not written out: a 32-digit hex literal reads to secret scanners as a key.
        yield return Case(typeof(Guid), null, "", "3f2504e0-4f89-11d3-9a0c-0305e82c3301", new Guid("3f2504e0-4f89-11d3-9a0c-0305e82c3301").ToString("N").ToUpperInvariant(), "{3f2504e0-4f89-11d3-9a0c-0305e82c3301}", "nope");
        yield return Case(typeof(string), null, "", " x ");
        yield return Case(typeof(Uri), null, "", "https://example.com/a?b=c", "relative/path", "https://[bad", " ");
        yield return Case(typeof(byte[]), null, "", "0x0A0B", "0A0B", "0x0", "0xzz", "0x0a0b");
        yield return Case(typeof(Type), null, "", "System.String");
        yield return Case(typeof(Shade), null, "", "Red", "red", "Green", "1", "99", "-1", " Red ", "Red,Green", "1.5", "Blue");
        yield return Case(typeof(int?), null, "", " ", "5", "x");
        yield return Case(typeof(Shade?), null, "", "Green", "green");
        yield return Formatted(typeof(DateTime?), new[] { null, "yyyyMMdd" }, null, "", "20240102", "2024-01-02");
        yield return Case(typeof(double?), null, "", "1234,5");
        yield return Case(typeof(bool?), null, "", "1", "maybe");
        yield return Case(typeof(object), null, "", "x");
        yield return Case(typeof(Payload), null, "", "x");
#if NET8_0_OR_GREATER
        yield return Formatted(typeof(DateOnly), new[] { null, "yyyyMMdd" }, null, "", "2024-01-02", "02/01/2024", "20240102", "bad");
        yield return Formatted(typeof(TimeOnly), new[] { null, "HHmm" }, null, "", "10:30", "1030", "bad");
#endif
    }



    public static IEnumerable<object[]> WriteCases()
    {
        yield return Values(typeof(int), new[] { null, "N2", "X" }, 0, 1234567, -42);
        yield return Values(typeof(long), new[] { null, "N0" }, long.MaxValue);
        yield return Values(typeof(short), null, (short)-3);
        yield return Values(typeof(byte), new[] { null, "X2" }, (byte)10);
        yield return Values(typeof(sbyte), null, (sbyte)-3);
        yield return Values(typeof(ushort), null, (ushort)3);
        yield return Values(typeof(uint), null, 3u);
        yield return Values(typeof(ulong), null, ulong.MaxValue);
        yield return Values(typeof(BigInteger), new[] { null, "N0" }, BigInteger.Pow(10, 25), BigInteger.MinusOne);
        yield return Values(typeof(decimal), new[] { null, "N2", "0.000" }, 1234.5m, -0.125m, 0m);
        yield return Values(typeof(double), new[] { null, "N2", "F1" }, 0.1, 1d / 3, double.MaxValue, double.NaN, double.NegativeInfinity, 1234.5, -0d);
        yield return Values(typeof(float), new[] { null, "N2" }, 0.1f, 1f / 3, float.MaxValue, 1234.5f);
        yield return Values(typeof(bool), null, true, false);
        yield return Values(typeof(char), null, 'a', ',');
        yield return Values(typeof(DateTime), new[] { null, "yyyyMMdd", "o" }, new DateTime(2024, 1, 2, 3, 4, 5, 678, DateTimeKind.Utc), new DateTime(2024, 1, 2));
        yield return Values(typeof(DateTimeOffset), new[] { null, "yyyyMMdd HH:mm zzz" }, new DateTimeOffset(2024, 1, 2, 3, 4, 5, TimeSpan.FromHours(2)));
        yield return Values(typeof(TimeSpan), new[] { null, @"hh\:mm", "g" }, new TimeSpan(1, 2, 3, 4, 5));
        yield return Values(typeof(Guid), new[] { null, "N", "B" }, Guid.Parse("3f2504e0-4f89-11d3-9a0c-0305e82c3301"));
        yield return Values(typeof(string), new[] { null, "N2" }, "x", "", null);
        yield return Values(typeof(Uri), null, new Uri("https://example.com/a b"), new Uri("relative", UriKind.Relative), null);
        yield return Values(typeof(byte[]), null, new byte[] { 10, 11, 255 }, Array.Empty<byte>(), null);
        yield return Values(typeof(Type), null, typeof(string));
        yield return Values(typeof(Shade), new[] { null, "D", "X" }, Shade.Green, (Shade)99);
        yield return Values(typeof(int?), new[] { null, "N2" }, 5);
        yield return Values(typeof(double?), null, 0.1);
        yield return Values(typeof(Shade?), null, Shade.Red);
        yield return Values(typeof(object), new[] { null, "N2" }, new Payload(), 12.5);
#if NET8_0_OR_GREATER
        yield return Values(typeof(DateOnly), new[] { null, "yyyyMMdd" }, new DateOnly(2024, 1, 2));
        yield return Values(typeof(TimeOnly), new[] { null, "HHmm" }, new TimeOnly(10, 30, 15));
#endif
    }



    [Theory]
    [MemberData(nameof(ReadCases))]
    public void Every_field_reads_as_CsvHelper_read_it(Type type, string?[] formats, string?[] texts)
    {
        var cases =
            from culture in Cultures
            from format in formats
            from text in texts
            select $"{culture.Name}|{format}|{text}";
        var keys = cases.ToList();

        var expected = keys.Zip(Run(type, formats, texts, CsvHelperRead), Join).ToList();
        var actual = keys.Zip(Run(type, formats, texts, LibraryRead), Join).ToList();

        Assert.Equal(expected, actual);
    }



    [Theory]
    [MemberData(nameof(WriteCases))]
    public void Every_value_writes_as_CsvHelper_wrote_it(Type type, string?[] formats, object?[] values)
    {
        var cases =
            from culture in Cultures
            from format in formats
            from value in values
            select (culture, format, value);
        var all = cases.ToList();

        var expected = all.Select(c => CsvHelperWrite(type, c.value, c.culture, c.format)).ToList();
        var actual = all.Select(c => LibraryWrite(type, c.value, c.culture, c.format)).ToList();

        Assert.Equal(expected, actual);
    }



    [Fact]
    public void A_null_value_writes_as_an_empty_field()
    {
        var converter = CsvValueConverter.For(typeof(int?));

        Assert.Equal(string.Empty, converter.ToText(null, CultureInfo.InvariantCulture, format: null));
    }



    [Fact]
    public void A_value_with_no_text_writes_as_an_empty_field()
    {
        var converter = CsvValueConverter.For(typeof(object));

        Assert.Equal(string.Empty, converter.ToText(new NoText(), CultureInfo.InvariantCulture, format: null));
    }



    [Fact]
    public void A_failed_conversion_carries_the_text_and_CsvHelper_message()
    {
        var exception = new CsvConversionException("12a");

        Assert.Equal
        (
            "12a|The conversion cannot be performed.",
            $"{exception.Text}|{exception.Message}"
        );
    }



    [Fact]
    public void Each_type_has_one_shared_converter()
    {
        Assert.Same(CsvValueConverter.For(typeof(Shade?)), CsvValueConverter.For(typeof(Shade?)));
    }



    private static object[] Case(Type type, params string?[] texts) => Formatted(type, new string?[] { null }, texts);



    private static object[] Formatted(Type type, string?[] formats, params string?[] texts) => new object[] { type, formats, texts };



    private static object[] Values(Type type, string?[]? formats, params object?[] values) => new object[] { type, formats ?? new string?[] { null }, values };



    private static string Join(string key, string result) => key + " => " + result;



    private static IEnumerable<string> Run(Type type, string?[] formats, string?[] texts, Func<Type, string?, CultureInfo, string?, string> read) =>
        from culture in Cultures
        from format in formats
        from text in texts
        select read(type, text, culture, format);



    private static string CsvHelperRead(Type type, string? text, CultureInfo culture, string? format)
    {
        using var reader = new CsvReader(new StringReader(string.Empty), new CsvConfiguration(culture));
        var converter = reader.Context.TypeConverterCache.GetConverter(type);

        try
        {
            return Describe(converter.ConvertFromString(text, reader, MemberData(culture, format)));
        }
        catch (TypeConverterException ex)
        {
            return "rejected '" + ex.Text + "'";
        }
        catch (Exception ex)
        {
            return "threw " + ex.GetType().Name;
        }
    }



    private static string LibraryRead(Type type, string? text, CultureInfo culture, string? format)
    {
        try
        {
            return Describe(CsvValueConverter.For(type).FromText(text, culture, format));
        }
        catch (CsvConversionException ex)
        {
            return "rejected '" + ex.Text + "'";
        }
        catch (Exception ex)
        {
            return "threw " + ex.GetType().Name;
        }
    }



    private static string CsvHelperWrite(Type type, object? value, CultureInfo culture, string? format)
    {
        using var writer = new CsvWriter(new StringWriter(CultureInfo.InvariantCulture), new CsvConfiguration(culture));
        var converter = writer.Context.TypeConverterCache.GetConverter(type);

        try
        {
            return "'" + converter.ConvertToString(value, writer, MemberData(culture, format)) + "'";
        }
        catch (TypeConverterException)
        {
            return "rejected";
        }
    }



    private static string LibraryWrite(Type type, object? value, CultureInfo culture, string? format)
    {
        try
        {
            return "'" + CsvValueConverter.For(type).ToText(value, culture, format) + "'";
        }
        catch (CsvConversionException)
        {
            return "rejected";
        }
    }



    private static MemberMapData MemberData(CultureInfo culture, string? format) =>
        new(member: null)
        {
            TypeConverterOptions = new TypeConverterOptions
            {
                CultureInfo = culture,
                Formats = format is null ? null : new[] { format },
            },
        };



    private static string Describe(object? value) => value switch
    {
        null => "null",
        byte[] bytes => "byte[] " + BitConverter.ToString(bytes),
        DateTime date => $"DateTime {date.Ticks} {date.Kind}",
        DateTimeOffset date => $"DateTimeOffset {date.Ticks} {date.Offset}",
        double number => "Double " + number.ToString("R", CultureInfo.InvariantCulture),
        float number => "Single " + number.ToString("R", CultureInfo.InvariantCulture),
        IFormattable formattable => formattable.GetType().Name + " " + formattable.ToString(null, CultureInfo.InvariantCulture),
        _ => value.GetType().Name + " " + value,
    };



    public enum Shade
    {
        Red,
        Green,
    }



    [ExcludeFromCodeCoverage]
    public sealed class Payload
    {
        public override string ToString() => "payload";
    }



    [ExcludeFromCodeCoverage]
    public sealed class NoText
    {
        public override string? ToString() => null;
    }
}
