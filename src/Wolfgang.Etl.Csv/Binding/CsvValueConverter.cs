using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Globalization;
using System.Numerics;
using System.Text;

namespace Wolfgang.Etl.Csv.Binding;

/// <summary>
/// Converts one field's text to a member's value and back (#931). One converter exists per member type;
/// <see cref="For"/> returns it.
/// </summary>
/// <remarks>
/// <para>
/// The rules are the ones CsvHelper 33 applied, so a file reads and writes exactly as before, quirks
/// included:
/// </para>
/// <list type="bullet">
/// <item>numbers parse with the run's culture (<c>NumberStyles.Integer</c> for integers, <c>Number</c> for
/// <see cref="decimal"/>, <c>Float | AllowThousands</c> for <see cref="double"/> and <see cref="float"/>), so
/// under the invariant culture <c>"1234,5"</c> reads as 12345;</item>
/// <item><see cref="bool"/> accepts what <see cref="bool.TryParse(string, out bool)"/> accepts, plus
/// <c>"1"</c> and <c>"0"</c> (parsed with the current thread culture); it writes <c>True</c> / <c>False</c>;</item>
/// <item>enums parse by name, case-sensitively, or by number, including numbers no member defines;</item>
/// <item><see cref="double"/> and <see cref="float"/> write round-trippable text unless a format is set;</item>
/// <item>an empty field reads as <see langword="null"/> for a nullable type and as an empty string for
/// <see cref="string"/>; <see langword="null"/> writes as an empty field;</item>
/// <item><see cref="byte"/> arrays read and write as <c>0x</c>-prefixed upper-case hex;</item>
/// <item>a set format is used both ways: <c>TryParseExact</c> for dates and times, the format string when
/// writing any <see cref="IFormattable"/> value.</item>
/// </list>
/// <para>
/// A field that is not a valid value throws <see cref="CsvConversionException"/>. <c>DateOnly</c>
/// and <c>TimeOnly</c>, and a malformed hex string, throw the framework's own parsing exception
/// instead, as they did before.
/// </para>
/// </remarks>
internal abstract class CsvValueConverter
{
    private static readonly ConcurrentDictionary<Type, CsvValueConverter> Cache = new();

    private static readonly CsvValueConverter NoConversion = new Unconvertible();

    // The types with a conversion of their own. DateOnly and TimeOnly have one only on the targets where
    // CsvHelper 33 had one (its net8.0 build); elsewhere they bind like any other struct.
    private static readonly Dictionary<Type, CsvValueConverter> Scalars = new()
    {
        [typeof(BigInteger)] = new BigIntegerConverter(),
        [typeof(bool)] = new Parsed(ParseBoolean),
        [typeof(byte)] = Number<byte>(byte.TryParse, NumberStyles.Integer),
        [typeof(byte[])] = new ByteArrayConverter(),
        [typeof(char)] = new Parsed(ParseChar),
        [typeof(DateTime)] = new Parsed(ParseDateTime),
        [typeof(DateTimeOffset)] = new Parsed(ParseDateTimeOffset, failWithText: false),
        [typeof(decimal)] = Number<decimal>(decimal.TryParse, NumberStyles.Number),
        [typeof(double)] = new DoubleConverter(),
        [typeof(float)] = new SingleConverter(),
        [typeof(Guid)] = new Parsed(ParseGuid),
        [typeof(short)] = Number<short>(short.TryParse, NumberStyles.Integer),
        [typeof(int)] = Number<int>(int.TryParse, NumberStyles.Integer),
        [typeof(long)] = Number<long>(long.TryParse, NumberStyles.Integer),
        [typeof(sbyte)] = Number<sbyte>(sbyte.TryParse, NumberStyles.Integer),
        [typeof(string)] = new StringConverter(),
        [typeof(TimeSpan)] = new Parsed(ParseTimeSpan),
        [typeof(Type)] = new NotSupported(),
        [typeof(ushort)] = Number<ushort>(ushort.TryParse, NumberStyles.Integer),
        [typeof(uint)] = Number<uint>(uint.TryParse, NumberStyles.Integer),
        [typeof(ulong)] = Number<ulong>(ulong.TryParse, NumberStyles.Integer),
        [typeof(Uri)] = new Parsed(ParseUri),
#if NET8_0_OR_GREATER
        [typeof(DateOnly)] = new DateOnlyConverter(),
        [typeof(TimeOnly)] = new TimeOnlyConverter(),
#endif
    };



    private delegate bool Parser(string? text, CultureInfo culture, string[]? formats, out object? value);



    private delegate bool NumberParser<T>(string? text, NumberStyles style, IFormatProvider provider, out T result);



    /// <summary>
    /// Returns the converter for <paramref name="type"/>. A type with no conversion of its own gets one
    /// that rejects every field and writes the value's text.
    /// </summary>
    /// <param name="type">The member type.</param>
    /// <returns>The converter.</returns>
    public static CsvValueConverter For(Type type) => Cache.GetOrAdd(type, static t => Create(t));



    /// <summary>
    /// Returns whether <paramref name="type"/> converts to and from one field: it has a conversion of its
    /// own, is an enum, or is a nullable value type.
    /// </summary>
    /// <param name="type">The member type.</param>
    /// <returns><see langword="true"/> when the type has a conversion.</returns>
    public static bool HasConversion(Type type) =>
        Scalars.ContainsKey(type) || typeof(Enum).IsAssignableFrom(type) || Nullable.GetUnderlyingType(type) is not null;



    /// <summary>Converts a field's text to a value.</summary>
    /// <param name="text">The field, or <see langword="null"/> when there is none.</param>
    /// <param name="culture">The culture of the run.</param>
    /// <param name="format">The member's format, or <see langword="null"/>.</param>
    /// <returns>The value.</returns>
    /// <exception cref="CsvConversionException">The text is not a valid value of the type.</exception>
    public abstract object? FromText(string? text, CultureInfo culture, string? format);



    /// <summary>Converts a value to a field's text.</summary>
    /// <param name="value">The value, or <see langword="null"/>.</param>
    /// <param name="culture">The culture of the run.</param>
    /// <param name="format">The member's format, or <see langword="null"/>.</param>
    /// <returns>The text; empty for <see langword="null"/>.</returns>
    /// <exception cref="CsvConversionException">The type cannot be written.</exception>
    public virtual string ToText(object? value, CultureInfo culture, string? format) => Format(value, culture, format);



    // How a value with no special handling is written: IFormattable values with the format and culture,
    // anything else through ToString().
    private static string Format(object? value, CultureInfo culture, string? format) => value switch
    {
        null => string.Empty,
        IFormattable formattable => formattable.ToString(format, culture),
        // ReSharper disable once NullCoalescingConditionIsAlwaysNotNullAccordingToAPIContract -- an override of ToString() can still return null; it writes as an empty field
        _ => value.ToString() ?? string.Empty,
    };



    private static CsvValueConverter Create(Type type)
    {
        if (Scalars.TryGetValue(type, out var converter))
        {
            return converter;
        }

        if (typeof(Enum).IsAssignableFrom(type))
        {
            return new EnumConverter(type);
        }

        var underlying = Nullable.GetUnderlyingType(type);

        return underlying is not null
            ? new NullableConverter(For(underlying))
            : NoConversion;
    }



    private static CsvValueConverter Number<T>(NumberParser<T> parse, NumberStyles style) =>
        new Parsed
        (
            (text, culture, _, out value) =>
            {
                var parsed = parse(text, style, culture, out var result);
                value = result;
                return parsed;
            }
        );



    // bool.TryParse first, then "1" / "0" read as a short with the current thread culture (not the run's),
    // as CsvHelper's BooleanConverter does.
    private static bool ParseBoolean(string? text, CultureInfo culture, string[]? formats, out object? value)
    {
        if (bool.TryParse(text, out var result))
        {
            value = result;
            return true;
        }

        value = null;

#pragma warning disable CA1305 // the parser used the current thread culture here; kept so the same text is accepted
        if (!short.TryParse(text, out var number))
#pragma warning restore CA1305
        {
            return false;
        }

        value = number switch
        {
            0 => false,
            1 => true,
            _ => null,
        };

        return value is not null;
    }



    private static bool ParseChar(string? text, CultureInfo culture, string[]? formats, out object? value)
    {
        if (text is { Length: > 1 })
        {
            text = text.Trim();
        }

        var parsed = char.TryParse(text, out var result);
        value = result;
        return parsed;
    }



    private static bool ParseDateTime(string? text, CultureInfo culture, string[]? formats, out object? value)
    {
        value = null;
        if (text is null)
        {
            return false;
        }

        var provider = DateTimeProvider(culture);
        var parsed = formats is null
            ? DateTime.TryParse(text, provider, DateTimeStyles.None, out var result)
            : DateTime.TryParseExact(text, formats, provider, DateTimeStyles.None, out result);

        value = result;
        return parsed;
    }



    private static bool ParseDateTimeOffset(string? text, CultureInfo culture, string[]? formats, out object? value)
    {
        value = null;
        if (text is null)
        {
            return false;
        }

        var provider = DateTimeProvider(culture);
        var parsed = formats is null
            ? DateTimeOffset.TryParse(text, provider, DateTimeStyles.None, out var result)
            : DateTimeOffset.TryParseExact(text, formats, provider, DateTimeStyles.None, out result);

        value = result;
        return parsed;
    }



    // With a format, only that format is accepted; without one, the culture's general parse.
    private static bool ParseTimeSpan(string? text, CultureInfo culture, string[]? formats, out object? value)
    {
        var parsed = formats is null
            ? TimeSpan.TryParse(text, culture, out var result)
            : TimeSpan.TryParseExact(text, formats, culture, TimeSpanStyles.None, out result);

        value = result;
        return parsed;
    }



    private static bool ParseGuid(string? text, CultureInfo culture, string[]? formats, out object? value)
    {
        var parsed = Guid.TryParse(text, out var result);
        value = result;
        return parsed;
    }



    private static bool ParseUri(string? text, CultureInfo culture, string[]? formats, out object? value)
    {
        var parsed = Uri.TryCreate(text, UriKind.RelativeOrAbsolute, out var result);
        value = result;
        return parsed;
    }



    private static IFormatProvider DateTimeProvider(CultureInfo culture) =>
        // Stryker disable once NullCoalescing : parsing with a culture looks up the same DateTimeFormatInfo the culture hands back here, so either provider parses alike
        (IFormatProvider?)culture.GetFormat(typeof(DateTimeFormatInfo)) ?? culture;



    // A type with a TryParse-style parser and the default formatting.
    private sealed class Parsed : CsvValueConverter
    {
        private readonly Parser _parse;

        private readonly bool _failWithText;



        // Stryker disable once Block : each converter is built once into the shared cache, so Stryker's reused test process never rebuilds one with the mutant active; every read case runs this constructor's converter
        public Parsed(Parser parse, bool failWithText = true)
        {
            _parse = parse;
            _failWithText = failWithText;
        }



        // DateTimeOffset reports a rejected field with no text, as CsvHelper's converter did.
        public override object? FromText(string? text, CultureInfo culture, string? format)
        {
            if (_parse(text, culture, Formats(format), out var value))
            {
                return value;
            }

            throw new CsvConversionException(_failWithText ? text : null);
        }



        private static string[]? Formats(string? format) => format is null ? null : new[] { format };
    }



    private sealed class StringConverter : CsvValueConverter
    {
        public override object FromText(string? text, CultureInfo culture, string? format) => text ?? string.Empty;
    }



    private sealed class DoubleConverter : CsvValueConverter
    {
        // "R" unless the runtime's "R" text for double.MaxValue does not parse back (old frameworks).
        private static readonly Lazy<string> DefaultFormat = new
        (
            // Stryker disable once String,Conditional : on net7.0+ (the TFM Stryker runs) "R" and the general format both write the shortest text that round-trips, so the fallback and its format strings only change anything on the older TFMs, where the write parity cases cover them
            static () => double.TryParse(double.MaxValue.ToString("R", CultureInfo.CurrentCulture), NumberStyles.Float | NumberStyles.AllowThousands, CultureInfo.CurrentCulture, out _) ? "R" : "G17"
        );



        public override object FromText(string? text, CultureInfo culture, string? format) =>
            double.TryParse(text, NumberStyles.Float | NumberStyles.AllowThousands, culture, out var value)
                ? value
                : throw new CsvConversionException(text);



        public override string ToText(object? value, CultureInfo culture, string? format) =>
            value is double number
                ? number.ToString(format ?? DefaultFormat.Value, culture)
                : base.ToText(value, culture, format);
    }



    private sealed class SingleConverter : CsvValueConverter
    {
        // "R" unless the runtime's "R" text for float.MaxValue does not parse back (old frameworks).
        private static readonly Lazy<string> DefaultFormat = new
        (
            // Stryker disable once String,Conditional : on net7.0+ (the TFM Stryker runs) "R" and the general format both write the shortest text that round-trips, so the fallback and its format strings only change anything on the older TFMs, where the write parity cases cover them
            static () => float.TryParse(float.MaxValue.ToString("R", CultureInfo.CurrentCulture), NumberStyles.Float | NumberStyles.AllowThousands, CultureInfo.CurrentCulture, out _) ? "R" : "G9"
        );



        public override object FromText(string? text, CultureInfo culture, string? format) =>
            float.TryParse(text, NumberStyles.Float | NumberStyles.AllowThousands, culture, out var value)
                ? value
                : throw new CsvConversionException(text);



        public override string ToText(object? value, CultureInfo culture, string? format) =>
            value is float number
                ? number.ToString(format ?? DefaultFormat.Value, culture)
                : base.ToText(value, culture, format);
    }



    private sealed class BigIntegerConverter : CsvValueConverter
    {
        public override object FromText(string? text, CultureInfo culture, string? format) =>
            BigInteger.TryParse(text, NumberStyles.Integer, culture, out var value)
                ? value
                : throw new CsvConversionException(text);



        // Stryker disable once String : BigInteger has no shorter form; "R" and the empty format both write every digit
        public override string ToText(object? value, CultureInfo culture, string? format) =>
            value is BigInteger number && format is null
                // ReSharper disable once AssignNullToNotNullAttribute -- BigInteger.ToString is not null-annotated on the older targets; it never returns null
                ? number.ToString("R", culture)
                : base.ToText(value, culture, format);
    }



    // 0x-prefixed upper-case hex. The reader keeps the parser's sizing: without the prefix the array is
    // as long as the text (zero-padded), and an odd or non-hex text throws the framework's exception.
    private sealed class ByteArrayConverter : CsvValueConverter
    {
        public override object FromText(string? text, CultureInfo culture, string? format)
        {
            if (text is null)
            {
                throw new CsvConversionException(text);
            }

#pragma warning disable CA1310, MA0074 // the parser compared with the current culture; kept so the same text is accepted
            var hasPrefix = text.StartsWith("0x");
#pragma warning restore CA1310, MA0074
            var start = hasPrefix ? 1 : 0;
            var bytes = new byte[hasPrefix ? (text.Length - 1) / 2 : text.Length];

            for (var i = start * 2; i < text.Length; i += 2)
            {
                bytes[(i - start) / 2] = Convert.ToByte(text.Substring(i, 2), 16);
            }

            return bytes;
        }



        public override string ToText(object? value, CultureInfo culture, string? format)
        {
            if (value is not byte[] bytes)
            {
                return base.ToText(value, culture, format);
            }

            // Stryker disable once Arithmetic : the capacity is only a size hint; the text is the same at any capacity
            var builder = new StringBuilder("0x", 2 + (bytes.Length * 2));
            foreach (var b in bytes)
            {
                builder.Append(b.ToString("X2", CultureInfo.InvariantCulture));
            }

            return builder.ToString();
        }
    }



    // System.Type: neither direction is supported.
    private sealed class NotSupported : CsvValueConverter
    {
        public override object FromText(string? text, CultureInfo culture, string? format) => throw new CsvConversionException(text);



        public override string ToText(object? value, CultureInfo culture, string? format) => throw new CsvConversionException(text: null);
    }



    // A type with no conversion: every field is rejected; a value writes as its text.
    private sealed class Unconvertible : CsvValueConverter
    {
        public override object FromText(string? text, CultureInfo culture, string? format) => throw new CsvConversionException(text);
    }



    // By name (case-sensitive) or by number, including numbers no member defines.
    private sealed class EnumConverter : CsvValueConverter
    {
        private readonly Type _type;



        public EnumConverter(Type type)
        {
            _type = type;
        }



        public override object FromText(string? text, CultureInfo culture, string? format)
        {
            try
            {
                if (text is not null)
                {
                    return Enum.Parse(_type, text, ignoreCase: false);
                }
            }
            catch (ArgumentException)
            {
                // Not a name or number of the enum (or no text): rejected below.
            }
            catch (OverflowException)
            {
                // A number outside the underlying type's range: rejected below.
            }
            throw new CsvConversionException(text);
        }
    }



    // An empty field is null; anything else goes to the underlying type's converter, which also writes.
    private sealed class NullableConverter : CsvValueConverter
    {
        private readonly CsvValueConverter _underlying;



        public NullableConverter(CsvValueConverter underlying)
        {
            _underlying = underlying;
        }



        public override object? FromText(string? text, CultureInfo culture, string? format) =>
            string.IsNullOrEmpty(text) ? null : _underlying.FromText(text, culture, format);



        public override string ToText(object? value, CultureInfo culture, string? format) =>
            _underlying.ToText(value, culture, format);
    }

#if NET8_0_OR_GREATER


    // Parse rather than TryParse: a bad field throws FormatException, as it did before.
    private sealed class DateOnlyConverter : CsvValueConverter
    {
        public override object FromText(string? text, CultureInfo culture, string? format)
        {
            if (text is null)
            {
                throw new CsvConversionException(text);
            }

            var provider = DateTimeProvider(culture);
            return format is null
                ? DateOnly.Parse(text, provider, DateTimeStyles.None)
                : DateOnly.ParseExact(text, new[] { format }, provider);
        }
    }



    // Parse rather than TryParse: a bad field throws FormatException, as it did before.
    private sealed class TimeOnlyConverter : CsvValueConverter
    {
        public override object FromText(string? text, CultureInfo culture, string? format)
        {
            if (text is null)
            {
                throw new CsvConversionException(text);
            }

            var provider = DateTimeProvider(culture);
            return format is null
                ? TimeOnly.Parse(text, provider, DateTimeStyles.None)
                : TimeOnly.ParseExact(text, new[] { format }, provider);
        }
    }
#endif
}
