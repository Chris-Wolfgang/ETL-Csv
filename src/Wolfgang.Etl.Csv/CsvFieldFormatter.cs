using System;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.ExceptionServices;

namespace Wolfgang.Etl.Csv;

/// <summary>
/// Reads one member of a record and formats it as field text, with the rules of
/// <see cref="CsvValueConverter.Format"/>.
/// </summary>
/// <remarks>
/// Where the runtime can make generic code at run time and the record is a class, the getter is bound
/// to a typed delegate, so a value-type member is read and formatted without being boxed. Elsewhere
/// (a struct record, an interface, a by-ref or by-ref-like member type, or Native AOT) the member is
/// read through <see cref="PropertyInfo.GetValue(object)"/>.
/// </remarks>
internal abstract class CsvFieldFormatter
{
    private static readonly MethodInfo CreatePlainMethod = GetFactory(nameof(CreatePlain));
    private static readonly MethodInfo CreateFormattableMethod = GetFactory(nameof(CreateFormattable));
    private static readonly MethodInfo CreateNullableFormattableMethod = GetFactory(nameof(CreateNullableFormattable));



    /// <summary>Reads the member of <paramref name="record"/> and formats it.</summary>
    public abstract string Format(object record, string? format, CultureInfo culture);



    /// <summary>The formatter for <paramref name="property"/>, which has a public getter.</summary>
    public static CsvFieldFormatter Create(PropertyInfo property)
    {
        // Every binding member has a public getter (CsvMemberBinding.CanRead), and a property always
        // has a declaring type.
        var getter = property.GetMethod!;
        var declaringType = property.DeclaringType!;

        if
        (
            !IsDynamicCodeSupported
            || declaringType.IsValueType
            || declaringType.IsInterface
            || !CanBeTypeArgument(property.PropertyType)
        )
        {
            return new ReflectionFormatter(property);
        }

        return CreateTyped(declaringType, property.PropertyType, getter);
    }



    /// <summary>The formatter that reads <paramref name="property"/> through reflection, boxing value types.</summary>
    internal static CsvFieldFormatter CreateReflection(PropertyInfo property) => new ReflectionFormatter(property);



#if NETSTANDARD2_1_OR_GREATER || NETCOREAPP
    private static bool IsDynamicCodeSupported => RuntimeFeature.IsDynamicCodeSupported;
#else
    // .NET Framework and .NET Standard 2.0 consumers always run with a JIT.
    private static bool IsDynamicCodeSupported => true;
#endif



    private static bool CanBeTypeArgument(Type type)
    {
#if NETSTANDARD2_1_OR_GREATER || NETCOREAPP
        if (type.IsByRefLike)
        {
            return false;
        }
#endif
        return !type.IsByRef && !type.IsPointer;
    }



    [UnconditionalSuppressMessage("AOT", "IL3050", Justification = "Reached only when RuntimeFeature.IsDynamicCodeSupported is true; under Native AOT Create returns the reflection formatter.")]
    private static CsvFieldFormatter CreateTyped(Type declaringType, Type propertyType, MethodInfo getter)
    {
        var underlying = Nullable.GetUnderlyingType(propertyType);

        MethodInfo factory;
        Type valueType;
        if (underlying is not null && typeof(IFormattable).IsAssignableFrom(underlying))
        {
            factory = CreateNullableFormattableMethod;
            valueType = underlying;
        }
        else if (typeof(IFormattable).IsAssignableFrom(propertyType))
        {
            factory = CreateFormattableMethod;
            valueType = propertyType;
        }
        else
        {
            factory = CreatePlainMethod;
            valueType = propertyType;
        }

        return (CsvFieldFormatter)factory
            .MakeGenericMethod(declaringType, valueType)
            .Invoke(null, new object[] { getter })!;
    }



    private static MethodInfo GetFactory(string name) =>
        typeof(CsvFieldFormatter).GetMethod(name, BindingFlags.NonPublic | BindingFlags.Static)!;



    private static CsvFieldFormatter CreatePlain<TRecord, TValue>(MethodInfo getter)
        where TRecord : class =>
        new PlainFormatter<TRecord, TValue>(Bind<TRecord, TValue>(getter));



    private static CsvFieldFormatter CreateFormattable<TRecord, TValue>(MethodInfo getter)
        where TRecord : class
        where TValue : IFormattable =>
        new FormattableFormatter<TRecord, TValue>(Bind<TRecord, TValue>(getter));



    private static CsvFieldFormatter CreateNullableFormattable<TRecord, TValue>(MethodInfo getter)
        where TRecord : class
        where TValue : struct, IFormattable =>
        new NullableFormattableFormatter<TRecord, TValue>(Bind<TRecord, TValue?>(getter));



    private static Func<TRecord, TValue> Bind<TRecord, TValue>(MethodInfo getter) =>
        (Func<TRecord, TValue>)getter.CreateDelegate(typeof(Func<TRecord, TValue>));



    private static string? NormalizeFormat(string? format) => string.IsNullOrEmpty(format) ? null : format;



    // A member whose type is not IFormattable: string, bool, char, a non-formattable struct or class, or
    // a nullable of one. A reference-type value can still be IFormattable at run time (a member typed
    // object, say), so that is checked on the value, as CsvValueConverter.Format does.
    private sealed class PlainFormatter<TRecord, TValue> : CsvFieldFormatter
        where TRecord : class
    {
        private static readonly bool IsValueType = typeof(TValue).IsValueType;
        private readonly Func<TRecord, TValue> _getter;



        public PlainFormatter(Func<TRecord, TValue> getter) => _getter = getter;



        public override string Format(object record, string? format, CultureInfo culture)
        {
            var value = _getter((TRecord)record);
            if (value is null)
            {
                return string.Empty;
            }

            if (IsValueType)
            {
                // A constrained call: the struct (or the nullable's value) is not boxed when it overrides ToString.
                // ReSharper disable once NullCoalescingConditionIsAlwaysNotNullAccordingToAPIContract
                return value.ToString() ?? string.Empty;
            }

            return CsvValueConverter.Format(value, format, culture);
        }
    }



    private sealed class FormattableFormatter<TRecord, TValue> : CsvFieldFormatter
        where TRecord : class
        where TValue : IFormattable
    {
        private readonly Func<TRecord, TValue> _getter;



        public FormattableFormatter(Func<TRecord, TValue> getter) => _getter = getter;



        public override string Format(object record, string? format, CultureInfo culture)
        {
            var value = _getter((TRecord)record);
            return value is null
                ? string.Empty
                : value.ToString(NormalizeFormat(format), culture);
        }
    }



    private sealed class NullableFormattableFormatter<TRecord, TValue> : CsvFieldFormatter
        where TRecord : class
        where TValue : struct, IFormattable
    {
        private readonly Func<TRecord, TValue?> _getter;



        public NullableFormattableFormatter(Func<TRecord, TValue?> getter) => _getter = getter;



        public override string Format(object record, string? format, CultureInfo culture)
        {
            var value = _getter((TRecord)record);
            return value.HasValue
                ? value.GetValueOrDefault().ToString(NormalizeFormat(format), culture)
                : string.Empty;
        }
    }



    private sealed class ReflectionFormatter : CsvFieldFormatter
    {
        private readonly PropertyInfo _property;



        public ReflectionFormatter(PropertyInfo property) => _property = property;



        public override string Format(object record, string? format, CultureInfo culture)
        {
            object? value = null;
            try
            {
                value = _property.GetValue(record);
            }
            catch (TargetInvocationException ex) when (ex.InnerException is not null)
            {
                // Surface what the getter threw, not the reflection wrapper.
                ExceptionDispatchInfo.Capture(ex.InnerException).Throw();
            }

            return CsvValueConverter.Format(value, format, culture);
        }
    }
}
