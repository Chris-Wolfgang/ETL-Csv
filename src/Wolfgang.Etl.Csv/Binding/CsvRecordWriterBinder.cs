using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Dynamic;
using System.Linq;
using System.Linq.Expressions;
using System.Reflection;
using System.Runtime.CompilerServices;
using Microsoft.CSharp.RuntimeBinder;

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
/// <item>a collection-typed member writes one field per item, or per value for a dictionary (see
/// <see cref="CsvCollectionConverter"/>), and a <see langword="null"/> collection one empty field;</item>
/// <item>a primitive record type is written as one field;</item>
/// <item>a record of type <see cref="object"/> is written as its runtime type, and the header of
/// <see cref="object"/> is empty;</item>
/// <item>a dictionary record (<see cref="IDictionary{TKey,TValue}"/> of <see cref="string"/> and
/// <see cref="object"/>) writes its values, and any other dynamic record (an
/// <see cref="IDynamicMetaObjectProvider"/>) the values of its dynamic member names, each value converted
/// by its runtime type; a collection value writes one field per item.</item>
/// </list>
/// <para>
/// A record that cannot be written raises <see cref="CsvWriteFailure"/>, carrying the exception from the
/// record type's own code (a getter) when that is the cause. The fields written before the failure stay
/// written, as they did. A record written through the layout of a type that implements
/// <see cref="System.Collections.IEnumerable"/> and has no registered layout throws
/// <see cref="InvalidOperationException"/> before any of its fields is written (see
/// <see cref="CsvBindingRegistry.RejectCollection"/>).
/// </para>
/// </remarks>
internal sealed class CsvRecordWriterBinder
{
    private const string UnexpectedFailure = "An unexpected error occurred. See inner exception for details.";

    private readonly ICsvFieldTarget _target;

    private readonly CsvBindingRegistry _registry = new(hasHeaderRecord: true);

    private readonly Dictionary<WriterKey, Action<object?>> _writers = new();

    private readonly Dictionary<string, CallSite<Func<CallSite, object, object?>>> _memberReaders = new(StringComparer.Ordinal);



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
    /// <exception cref="InvalidOperationException">The layout binds nothing.</exception>
    public void Register(CsvRecordBinding binding) => _registry.Register(binding);



    /// <summary>
    /// Marks <paramref name="type"/> as binding with its own layout for this run, never a base type's (#984).
    /// </summary>
    /// <param name="type">The record type.</param>
    public void RequireOwnLayout(Type type) => _registry.RequireOwnLayout(type);



    /// <summary>Writes the header names of <paramref name="type"/>.</summary>
    /// <param name="type">The record type.</param>
    [RequiresUnreferencedCode("Reflects over the public properties and constructors of the record type when it has no registered layout.")]
    public void WriteHeader(Type type)
    {
        // A header of object writes nothing, without resolving a layout for object (which every type would
        // then inherit).
        if (type == typeof(object))
        {
            return;
        }

        foreach (var member in _registry.Resolve(type).Flatten().Select(bound => bound.Member).Where(member => member.CanWrite))
        {
            _target.WriteHeaderField(member.Name);
        }
    }



    /// <summary>Writes the fields of <paramref name="record"/> as a <paramref name="type"/>.</summary>
    /// <param name="record">The record.</param>
    /// <param name="type">
    /// The type whose layout the record is written with; <see cref="object"/> writes a record as its
    /// runtime type.
    /// </param>
    /// <exception cref="CsvWriteFailure">The record could not be written.</exception>
    /// <exception cref="InvalidOperationException">
    /// The record is written through the layout of a type that implements
    /// <see cref="System.Collections.IEnumerable"/> and has no registered layout.
    /// </exception>
    [RequiresUnreferencedCode("Reflects over the public properties and constructors of the record type and the types of its properties, and binds the members of dynamic records at run time.")]
    [RequiresDynamicCode("Binds the members of dynamic records at run time.")]
    public void WriteRecord(object? record, Type type)
    {
        var key = new WriterKey(type == typeof(object) && record is not null ? record.GetType() : type, type);

        // A setup mistake, not a bad record (#932): raised before the try, so it reaches the caller as it
        // is. Dictionary and dynamic records are written by their own keys, not through a layout.
        if (!_writers.ContainsKey(key) && !CsvRecordBindings.IsDynamic(key.Record))
        {
            _registry.RejectCollection(key.Record);
        }

        try
        {
            if (!_writers.TryGetValue(key, out var writer))
            {
                writer = CreateWriter(key.Record, type);
                _writers[key] = writer;
            }

            writer(record);
        }
        catch (Exception ex) when (ex is not CsvWriteFailure && !_target.IsTargetFailure(ex))
        {
            throw new CsvWriteFailure(UnexpectedFailure, ex);
        }
    }



    [RequiresUnreferencedCode("Reflects over the public properties and constructors of the record type and the types of its properties, and binds the members of dynamic records at run time.")]
    [RequiresDynamicCode("Binds the members of dynamic records at run time.")]
    private Action<object?> CreateWriter(Type type, Type declaredType)
    {
        if (type.IsPrimitive)
        {
            var converter = CsvValueConverter.For(type);
            var culture = _target.Culture;
            return record => _target.WriteConvertedField(ToText(converter, record, culture, format: null), type);
        }

        if (typeof(IDictionary<string, object>).IsAssignableFrom(type))
        {
            return WriteDictionary;
        }

        if (CsvRecordBindings.IsDynamic(type))
        {
            return record => WriteDynamic(record, declaredType);
        }

        return CreateLayoutWriter(type);
    }



    // Writes a record through its type's layout.
    [RequiresUnreferencedCode("Reflects over the public properties and constructors of the record type and the types of its properties.")]
    private Action<object?> CreateLayoutWriter(Type type)
    {
        var members = _registry.Resolve(type).Flatten();

        if (members.Count == 0)
        {
            // Stryker disable once String : the writer raises a CsvDataException with its own text in place of this message, so no caller sees this one; it is kept word for word as CsvHelper raised it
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
            var collection = CsvConverterKinds.Of(fieldType) == CsvConverterKind.Collection
                ? CsvCollectionConverter.For(fieldType)
                : null;

            fields.Add
            (
                record =>
                {
                    string? text;
                    if (recordIsClass && record is null)
                    {
                        text = string.Empty;
                    }
                    else
                    {
                        var value = getValue(record);
                        text = collection is null
                            ? ToText(converter, value, culture, format)
                            : WriteCollection(collection, value, converter, culture, format);
                    }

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



    [SuppressMessage("Usage", "CA2208:Instantiate argument exceptions correctly", Justification = "Parity with CsvHelper, whose LINQ over a null dictionary record failed on its 'source' argument.")]
    [SuppressMessage("Usage", "MA0015:Specify the parameter name in ArgumentException", Justification = "Parity with CsvHelper, whose LINQ over a null dictionary record failed on its 'source' argument.")]
    [SuppressMessage("Major Code Smell", "S3928:Parameter names used into ArgumentException constructors should match an existing one", Justification = "Parity with CsvHelper, whose LINQ over a null dictionary record failed on its 'source' argument.")]
    private void WriteDictionary(object? record)
    {
        if (record is not IDictionary<string, object?> fields)
        {
            // ReSharper disable once NotResolvedInText -- the name of Enumerable.Select's argument, as CsvHelper's failure gave it
            throw new ArgumentNullException("source");
        }

        foreach (var field in fields)
        {
            WriteValue(field.Value);
        }
    }



    [SuppressMessage("Usage", "MA0012:Do not raise reserved exception type", Justification = "Parity with CsvHelper, which dereferenced a null dynamic record.")]
    [SuppressMessage("Major Code Smell", "S112:General or reserved exceptions should never be thrown", Justification = "Parity with CsvHelper, which dereferenced a null dynamic record.")]
    [RequiresUnreferencedCode("Binds the members of dynamic records at run time.")]
    [RequiresDynamicCode("Binds the members of dynamic records at run time.")]
    private void WriteDynamic(object? record, Type declaredType)
    {
        if (record is not IDynamicMetaObjectProvider provider)
        {
            throw new NullReferenceException();
        }

        // Stryker disable once String : the parameter's name only shows in a debugger view of the expression
        var names = provider.GetMetaObject(Expression.Parameter(declaredType, "record")).GetDynamicMemberNames();

        foreach (var name in names)
        {
            WriteValue(ReadMember(provider, name));
        }
    }



    // Reads a dynamic member as C# does for `record.Name` on a dynamic record, through one call site per
    // member name for the run.
    [RequiresUnreferencedCode("Binds the members of dynamic records at run time.")]
    [RequiresDynamicCode("Binds the members of dynamic records at run time.")]
    private object? ReadMember(object record, string name)
    {
        if (!_memberReaders.TryGetValue(name, out var site))
        {
            var binder = Microsoft.CSharp.RuntimeBinder.Binder.GetMember
            (
                CSharpBinderFlags.None,
                name,
                typeof(CsvRecordWriterBinder),
                new[] { CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, name: null) }
            );

            site = CallSite<Func<CallSite, object, object?>>.Create(binder);
            _memberReaders[name] = site;
        }

        return site.Target(site, record);
    }



    // Writes one value of a dictionary or dynamic record, or of a dictionary member, converted by its runtime
    // type (a null value as an empty string). A collection with no conversion of its own writes its items as
    // fields (see WriteCollection): an array, List<T> or Collection<T> each item's text, a
    // Dictionary<TKey, TValue> each value converted the same way; any other collection cannot be written.
    private void WriteValue(object? value)
    {
        if (value is null)
        {
            _target.WriteConvertedField(string.Empty, typeof(string));
            return;
        }

        var type = value.GetType();
        var converter = CsvValueConverter.For(type);

        var text = CsvValueConverter.HasConversion(type) || value is not IEnumerable
            ? ToText(converter, value, _target.Culture, format: null)
            : WriteCollection(CsvCollectionConverter.For(type), value, converter, _target.Culture, format: null);

        _target.WriteConvertedField(text, type);
    }



    // Writes a collection as CsvHelper's collection converters did: a null collection as one empty field; a
    // dictionary each value converted by its runtime type (a value that is not a dictionary, of a type that
    // only declares the generic interface, as its text); any other each item's text. A collection that wrote
    // its own fields returns null, so its type stays the type of the next field written as text. A
    // collection type with no converter cannot be written, null or not.
    private string? WriteCollection(CsvCollectionConverter collection, object? value, CsvValueConverter converter, System.Globalization.CultureInfo culture, string? format)
    {
        if (!collection.CanWrite)
        {
            // Stryker disable once String : the writer raises a CsvDataException with its own text in place of this message, so no caller sees this one; it is kept word for word as CsvHelper raised it
            throw new CsvWriteFailure("Converting IEnumerable types is not supported for a single field.", caller: null);
        }

        if (value is null)
        {
            return string.Empty;
        }

        if (!collection.WritesValues)
        {
            WriteItems((IEnumerable)value);
            return null;
        }

        if (value is not IDictionary entries)
        {
            return ToText(converter, value, culture, format);
        }

        foreach (DictionaryEntry entry in entries)
        {
            WriteValue(entry.Value);
        }

        return null;
    }



    [SuppressMessage("Usage", "MA0012:Do not raise reserved exception type", Justification = "Parity with CsvHelper, which called ToString() on each item.")]
    [SuppressMessage("Major Code Smell", "S112:General or reserved exceptions should never be thrown", Justification = "Parity with CsvHelper, which called ToString() on each item.")]
    private void WriteItems(IEnumerable items)
    {
        foreach (var item in items)
        {
            // Stryker disable once Statement,Block : without it the ToString() call below throws the same NullReferenceException
            if (item is null)
            {
                throw new NullReferenceException();
            }

            _target.WriteField(item.ToString());
        }
    }



    // Reads a member through the nested objects on its path. A missing nested object (a null reference of
    // a class type) gives the member's default: a value type's zero value, or null.
    private Func<object?, object?> PlanGetValue(CsvBoundMember bound)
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
    private Func<object?, object?> CreateGetter(PropertyInfo property)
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
            // Stryker disable once String : the writer raises a CsvDataException with its own text in place of this message, so no caller sees this one; it is kept word for word as CsvHelper raised it
            throw new CsvWriteFailure("The conversion cannot be performed.", caller: null);
        }
    }



    [SuppressMessage("Usage", "MA0012:Do not raise reserved exception type", Justification = "Parity with CsvHelper, whose compiled access dereferenced a null record.")]
    [SuppressMessage("Major Code Smell", "S112:General or reserved exceptions should never be thrown", Justification = "Parity with CsvHelper, whose compiled access dereferenced a null record.")]
    private object? GetValue(PropertyInfo property, object? instance)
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
            throw _target.IsTargetFailure(ex.InnerException)
                ? ex.InnerException
                : new CsvWriteFailure(UnexpectedFailure, ex.InnerException);
        }
    }



    // A writer is built per record type and the type it was declared as: a record declared as object is
    // written as its runtime type, but a dynamic record still sees the declared type (see WriteDynamic).
    private readonly record struct WriterKey(Type Record, Type Declared);
}
