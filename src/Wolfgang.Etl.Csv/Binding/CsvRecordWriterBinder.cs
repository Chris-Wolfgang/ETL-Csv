using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Linq.Expressions;
using System.Reflection;

namespace Wolfgang.Etl.Csv.Binding;

/// <summary>
/// Writes header records and records through their <see cref="CsvRecordBinding"/> and the
/// <see cref="CsvValueConverter"/>s (#931). One binder serves one run.
/// </summary>
/// <remarks>
/// <para>
/// The binder reproduces how CsvHelper 33 wrote records, so files come out exactly as before:
/// </para>
/// <list type="bullet">
/// <item>a type's layout is resolved as for reading (see <see cref="CsvBindingRegistry"/>), the convention
/// being the header one;</item>
/// <item>the header and each record write the layout's members, nested objects' included, in column order,
/// leaving out members with no public getter;</item>
/// <item>a missing nested object writes its value-type members as their default and the rest as empty;</item>
/// <item>a primitive record type is written as one field.</item>
/// </list>
/// <para>
/// A record that cannot be written raises <see cref="CsvWriteFailure"/>, carrying the exception from the
/// record type's own code (a getter) when that is the cause. The fields written before the failure stay
/// written, as they did.
/// </para>
/// </remarks>
internal sealed class CsvRecordWriterBinder
{
    private const string UnexpectedFailure = "An unexpected error occurred. See inner exception for details.";

    private readonly ICsvFieldTarget _target;

    private readonly CsvBindingRegistry _registry = new(hasHeaderRecord: true);

    private readonly Dictionary<Type, Action<object?>> _writers = new();



    /// <summary>
    /// Initializes a new instance of the <see cref="CsvRecordWriterBinder"/> class.
    /// </summary>
    /// <param name="target">The fields of the record being written.</param>
    public CsvRecordWriterBinder(ICsvFieldTarget target)
    {
        _target = target;
    }



    /// <summary>Registers the layout of its record type for this run, replacing any earlier one.</summary>
    /// <param name="binding">The layout.</param>
    /// <exception cref="CsvHelper.Configuration.ConfigurationException">The layout binds nothing.</exception>
    public void Register(CsvRecordBinding binding) => _registry.Register(binding);



    /// <summary>Writes the header names of <paramref name="type"/>.</summary>
    /// <param name="type">The record type.</param>
    [RequiresUnreferencedCode("Reflects over the public properties and constructors of the record type when it has no registered layout.")]
    public void WriteHeader(Type type)
    {
        foreach (var member in _registry.Resolve(type).Flatten().Select(bound => bound.Member).Where(member => member.CanWrite))
        {
            _target.WriteHeaderField(member.Name);
        }
    }



    /// <summary>Writes the fields of <paramref name="record"/> as a <paramref name="type"/>.</summary>
    /// <param name="record">The record.</param>
    /// <param name="type">The type whose layout the record is written with.</param>
    /// <exception cref="CsvWriteFailure">The record could not be written.</exception>
    [RequiresUnreferencedCode("Reflects over the public properties and constructors of the record type and the types of its properties.")]
    public void WriteRecord(object? record, Type type)
    {
        try
        {
            if (!_writers.TryGetValue(type, out var writer))
            {
                writer = CreateWriter(type);
                _writers[type] = writer;
            }

            writer(record);
        }
        catch (Exception ex) when (ex is not CsvHelper.CsvHelperException and not CsvWriteFailure)
        {
            throw new CsvWriteFailure(UnexpectedFailure, ex);
        }
    }



    [RequiresUnreferencedCode("Reflects over the public properties and constructors of the record type and the types of its properties.")]
    private Action<object?> CreateWriter(Type type)
    {
        if (type.IsPrimitive)
        {
            var converter = CsvValueConverter.For(type);
            var culture = _target.Culture;
            return record => _target.WriteConvertedField(ToText(converter, record, culture, format: null), type);
        }

        var members = _registry.Resolve(type).Flatten();

        if (members.Count == 0)
        {
            // Stryker disable once String : CsvParserErrors.FromWrite writes its own text in place of the WriterException message, so no caller sees this one; it is kept word for word as CsvHelper raised it
            throw new CsvWriteFailure("No properties are mapped for type '" + type.FullName + "'.", caller: null);
        }

        var fields = new List<Action<object?>>();
        var recordIsClass = type.IsClass;

        foreach (var bound in members)
        {
            var member = bound.Member;
            if (!member.CanWrite)
            {
                continue;
            }

            var getValue = PlanGetValue(bound);
            var converter = CsvValueConverter.For(member.Type);
            var culture = member.PinCulture(_target.Culture);
            var format = member.Format;
            var fieldType = member.Type;

            fields.Add
            (
                record =>
                {
                    var text = recordIsClass && record is null
                        ? string.Empty
                        : ToText(converter, getValue(record), culture, format);

                    _target.WriteConvertedField(text, fieldType);
                }
            );
        }

        return record =>
        {
            foreach (var field in fields)
            {
                field(record);
            }
        };
    }



    // Reads a member through the nested objects on its path. A missing nested object (a null reference of
    // a class type) gives the member's default: a value type's zero value, or null.
    private static Func<object?, object?> PlanGetValue(CsvBoundMember bound)
    {
        var member = bound.Member;
        var getMember = CreateGetter(member.Property);

        var path = bound.Path;
        var whenMissing = member.Type.IsValueType && !member.Type.IsGenericType
            ? CreateDefault(member.Type)
            : null;

        return record =>
        {
            var current = record;
            foreach (var reference in path)
            {
                current = GetValue(reference.Property, current);
                if (current is null)
                {
                    return whenMissing;
                }
            }

            return getMember(current);
        };
    }



    // The parser read each member through a compiled member access, which an indexer cannot be. The same
    // access fails as it did, with the framework's own exception: building it throws on some frameworks;
    // on others it builds and the compiled access fails when the field is written.
    private static Func<object?, object?> CreateGetter(PropertyInfo property)
    {
        if (property.GetIndexParameters().Length == 0)
        {
            return instance => GetValue(property, instance);
        }

        // Stryker disable once String : the parameter's name only shows in a debugger view of the expression
        var record = Expression.Parameter(typeof(object), "record");
        var access = Expression.Property(Expression.Convert(record, property.DeclaringType!), property);
        var getter = Expression.Lambda<Func<object?, object?>>(Expression.Convert(access, typeof(object)), record).Compile();

        return instance => getter(instance);
    }



    [UnconditionalSuppressMessage("Trimming", "IL2067", Justification = "Only value types reach here, and a value type always has its implicit parameterless constructor.")]
    private static object? CreateDefault(Type valueType) => Activator.CreateInstance(valueType);



    private static string ToText(CsvValueConverter converter, object? value, System.Globalization.CultureInfo culture, string? format)
    {
        try
        {
            return converter.ToText(value, culture, format);
        }
        catch (CsvConversionException)
        {
            // Stryker disable once String : CsvParserErrors.FromWrite writes its own text in place of the WriterException message, so no caller sees this one; it is kept word for word as CsvHelper raised it
            throw new CsvWriteFailure("The conversion cannot be performed.", caller: null);
        }
    }



    [SuppressMessage("Usage", "MA0012:Do not raise reserved exception type", Justification = "Parity with CsvHelper, whose compiled access dereferenced a null record.")]
    [SuppressMessage("Major Code Smell", "S112:General or reserved exceptions should never be thrown", Justification = "Parity with CsvHelper, whose compiled access dereferenced a null record.")]
    private static object? GetValue(PropertyInfo property, object? instance)
    {
        if (instance is null)
        {
            // A null record of a type that is not a class (an interface): the parser's compiled access
            // dereferenced it.
            throw new NullReferenceException();
        }

        try
        {
            return property.GetValue(instance);
        }
        catch (TargetInvocationException ex) when (ex.InnerException is not null)
        {
            // The parser called the getter directly, so its exception reached the parser unwrapped.
            throw ex.InnerException is CsvHelper.CsvHelperException helper
                ? helper
                : new CsvWriteFailure(UnexpectedFailure, ex.InnerException);
        }
    }
}
