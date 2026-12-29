using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics.CodeAnalysis;

namespace Wolfgang.Etl.Csv.Binding;

/// <summary>
/// Reads and writes a collection-typed member or constructor parameter across a run of fields (#931), as
/// CsvHelper 33's collection converters did. <see cref="For"/> picks the converter by the declared type,
/// as CsvHelper's converter factory did.
/// </summary>
/// <remarks>
/// <para>Reading, by the declared type:</para>
/// <list type="bullet">
/// <item><see cref="IEnumerable"/>, <see cref="IList"/> and <see cref="ICollection"/> read a
/// <see cref="List{T}"/> of the fields' text;</item>
/// <item><see cref="IEnumerable{T}"/>, <see cref="IList{T}"/> and <see cref="ICollection{T}"/> read a
/// <see cref="List{T}"/>, <see cref="List{T}"/> and <see cref="Collection{T}"/> an instance of the type
/// itself, and arrays an array, each item converted from one field;</item>
/// <item><see cref="IDictionary"/> reads a <see cref="Dictionary{TKey,TValue}"/> of text, and
/// <see cref="Dictionary{TKey,TValue}"/> and <see cref="IDictionary{TKey,TValue}"/> a
/// <see cref="Dictionary{TKey,TValue}"/> of converted values, each keyed by its header name;</item>
/// <item>any other collection type cannot be read: the field fails to convert.</item>
/// </list>
/// <para>
/// A list or array matched by name reads every header column of its name, stopping at the first that is
/// missing from the record or does not convert (each item then converts with the run's culture and no
/// format); read by position it reads from its own column to the end of the record, and a field that
/// does not convert fails the record. A dictionary always reads from its own column to the end of the
/// record. A constructor parameter fails as CsvHelper's did, which had no member to give the converters:
/// only the non-generic types read. An item that is itself a collection reads the whole collection again
/// from its parent's column; when that repeats a read already in progress (as for
/// <c>List&lt;List&lt;int&gt;&gt;</c> read by position), the field fails to convert, where CsvHelper's
/// converters overflowed the stack.
/// </para>
/// <para>
/// Writing: a list, array or collection writes each item's <see cref="object.ToString"/> as a field, a
/// dictionary each value converted by its runtime type, and a <see langword="null"/> collection one empty
/// field; any other collection type cannot be written.
/// </para>
/// </remarks>
internal sealed class CsvCollectionConverter
{
    private const string StringTypeName = "String";

    private static readonly CsvCollectionConverter Strings = new(Kind.Strings);

    private static readonly CsvCollectionConverter Items = new(Kind.Items);

    private static readonly CsvCollectionConverter Instance = new(Kind.Instance);

    private static readonly CsvCollectionConverter Arrays = new(Kind.Arrays);

    private static readonly CsvCollectionConverter StringDictionary = new(Kind.StringDictionary);

    private static readonly CsvCollectionConverter ValueDictionary = new(Kind.ValueDictionary);

    private static readonly CsvCollectionConverter NotSupported = new(Kind.NotSupported);

    private readonly Kind _kind;



    private CsvCollectionConverter(Kind kind)
    {
        _kind = kind;
    }



    private enum Kind
    {
        Strings,
        Items,
        Instance,
        Arrays,
        StringDictionary,
        ValueDictionary,
        NotSupported,
    }



    /// <summary>Gets a value indicating whether a value of the type can be written.</summary>
    public bool CanWrite => _kind != Kind.NotSupported;



    /// <summary>
    /// Gets a value indicating whether a value is written as its dictionary values, each converted by its
    /// runtime type, rather than as its items' text.
    /// </summary>
    public bool WritesValues => _kind is Kind.StringDictionary or Kind.ValueDictionary;



    /// <summary>Returns the converter for the collection type <paramref name="type"/>.</summary>
    /// <param name="type">A type that implements <see cref="IEnumerable"/> and has no value conversion.</param>
    /// <returns>The converter.</returns>
    public static CsvCollectionConverter For(Type type)
    {
        if (type == typeof(IDictionary))
        {
            return StringDictionary;
        }

        if (type == typeof(IList) || type == typeof(ICollection) || type == typeof(IEnumerable))
        {
            return Strings;
        }

        if (type.IsArray)
        {
            return Arrays;
        }

        if (!type.IsGenericType)
        {
            return NotSupported;
        }

        var definition = type.GetGenericTypeDefinition();

        if (definition == typeof(Dictionary<,>) || definition == typeof(IDictionary<,>))
        {
            return ValueDictionary;
        }

        if (definition == typeof(List<>) || definition == typeof(Collection<>))
        {
            return Instance;
        }

        return definition == typeof(IList<>) || definition == typeof(ICollection<>) || definition == typeof(IEnumerable<>)
            ? Items
            : NotSupported;
    }



    /// <summary>Reads the collection of the current record.</summary>
    /// <param name="field">The member or parameter filled and the column it starts from.</param>
    /// <param name="source">The fields of the current record.</param>
    /// <param name="text">The field at the member's own column, which only a failure to convert reports.</param>
    /// <returns>The collection.</returns>
    /// <exception cref="CsvReadFailure">The type cannot be read, or a field read by position does not convert.</exception>
    [RequiresUnreferencedCode("Creates collection types and their item converters at run time.")]
    [RequiresDynamicCode("Creates collection types for the item types at run time.")]
    public object Read(CsvCollectionField field, ICsvFieldSource source, string? text) => Read(field, source, text, outer: null);



    // A collection item reads the whole collection again from its parent's field. When that read is one
    // already in progress (the same converter on the same field), it would repeat forever, as CsvHelper's
    // nested converters did until the stack overflowed: it fails to convert instead.
    [RequiresUnreferencedCode("Creates collection types and their item converters at run time.")]
    [RequiresDynamicCode("Creates collection types for the item types at run time.")]
    private object Read(CsvCollectionField field, ICsvFieldSource source, string? text, ReadChain? outer)
    {
        if (ReadChain.Contains(outer, this, field))
        {
            throw CsvReadFailure.Conversion(text, field.TypeName);
        }

        var chain = new ReadChain(this, field, outer);

        return _kind switch
        {
            Kind.Strings => ReadStrings(field, source),
            Kind.Items => ReadList(field, source, created: false, chain),
            Kind.Instance => ReadList(field, source, created: true, chain),
            Kind.Arrays => ReadArray(field, source, chain),
            Kind.StringDictionary => ReadStringDictionary(field, source),
            Kind.ValueDictionary => ReadValueDictionary(field, source, chain),
            _ => throw CsvReadFailure.Conversion(text, field.TypeName),
        };
    }



    private static List<string?> ReadStrings(CsvCollectionField field, ICsvFieldSource source)
    {
        var strings = new List<string?>();

        if (field.ByName)
        {
            for (var occurrence = 0; TryReadNamedText(field, source, occurrence, out var text); occurrence++)
            {
                strings.Add(text);
            }

            return strings;
        }

        for (var index = field.Index; index < source.FieldCount; index++)
        {
            strings.Add(source.GetField(index));
        }

        return strings;
    }



    // The next field of a text collection matched by name, or false once a column of the name is missing
    // from the header or the record.
    private static bool TryReadNamedText(CsvCollectionField field, ICsvFieldSource source, int occurrence, out string? text)
    {
        text = null;
        // Stryker disable once Boolean : a lookup that expects a missing column never reports it, so isOptional changes nothing
        var index = source.GetFieldIndex(field.Name, occurrence, isTryGet: true, isOptional: false);

        return index != -1 && source.TryGetField(index, out text);
    }



    // A List<T> for an interface type, else an instance of the type itself.
    [RequiresUnreferencedCode("Creates collection types and their item converters at run time.")]
    [RequiresDynamicCode("Creates collection types for the item types at run time.")]
    private static IList ReadList(CsvCollectionField field, ICsvFieldSource source, bool created, ReadChain chain)
    {
        var memberType = field.MemberType;
        IList list;
        Type itemType;

        if (created)
        {
            list = (IList)CsvRecordBinder.CreateInstance(memberType, source);
            itemType = memberType.GetGenericArguments()[0];
        }
        else
        {
            itemType = memberType.GetGenericArguments()[0];
            list = (IList)CsvRecordBinder.CreateInstance(typeof(List<>).MakeGenericType(itemType), source);
        }

        if (field.ByName)
        {
            for (var occurrence = 0; TryReadNamed(itemType, field, source, occurrence, out var item); occurrence++)
            {
                list.Add(item);
            }

            return list;
        }

        for (var index = field.Index; index < source.FieldCount; index++)
        {
            list.Add(ReadItem(itemType, source.GetField(index), field, source, chain));
        }

        return list;
    }



    [RequiresUnreferencedCode("Creates collection types and their item converters at run time.")]
    [RequiresDynamicCode("Creates collection types for the item types at run time.")]
    [SuppressMessage("Usage", "CA2208:Instantiate argument exceptions correctly", Justification = "Parity with CsvHelper, whose converter lookup failed on its 'type' argument for a type with no element type.")]
    [SuppressMessage("Usage", "MA0015:Specify the parameter name in ArgumentException", Justification = "Parity with CsvHelper, whose converter lookup failed on its 'type' argument for a type with no element type.")]
    [SuppressMessage("Major Code Smell", "S3928:Parameter names used into ArgumentException constructors should match an existing one", Justification = "Parity with CsvHelper, whose converter lookup failed on its 'type' argument for a type with no element type.")]
    private static Array ReadArray(CsvCollectionField field, ICsvFieldSource source, ReadChain chain)
    {
        var arrayType = field.MemberType;
        // ReSharper disable once NotResolvedInText -- the name of the converter lookup's argument, as CsvHelper's failure gave it
        var itemType = arrayType.GetElementType() ?? throw new ArgumentNullException("type");

        if (field.ByName)
        {
            var items = new List<object?>();
            for (var occurrence = 0; TryReadNamed(itemType, field, source, occurrence, out var item); occurrence++)
            {
                items.Add(item);
            }

            var named = CreateArray(arrayType, itemType, items.Count);
            for (var i = 0; i < items.Count; i++)
            {
                named.SetValue(items[i], i);
            }

            return named;
        }

        var array = CreateArray(arrayType, itemType, source.FieldCount - field.Index);
        for (var index = field.Index; index < source.FieldCount; index++)
        {
            array.SetValue(ReadItem(itemType, source.GetField(index), field, source, chain), index - field.Index);
        }

        return array;
    }



    private static Dictionary<string, string?> ReadStringDictionary(CsvCollectionField field, ICsvFieldSource source)
    {
        var dictionary = new Dictionary<string, string?>();

        for (var index = field.Index; index < source.FieldCount; index++)
        {
            var text = source.GetField(index);
            dictionary.Add(HeaderName(source, index), text);
        }

        return dictionary;
    }



    [RequiresUnreferencedCode("Creates collection types and their item converters at run time.")]
    [RequiresDynamicCode("Creates collection types for the item types at run time.")]
    private static IDictionary ReadValueDictionary(CsvCollectionField field, ICsvFieldSource source, ReadChain chain)
    {
        var arguments = field.MemberType.GetGenericArguments();
        var keyType = arguments[0];
        var valueType = arguments[1];
        var dictionary = (IDictionary)CsvRecordBinder.CreateInstance(typeof(Dictionary<,>).MakeGenericType(keyType, valueType), source);

        for (var index = field.Index; index < source.FieldCount; index++)
        {
            var value = ReadItem(valueType, source.GetField(index), field, source, chain);
            dictionary.Add(HeaderName(source, index), value);
        }

        return dictionary;
    }



    // The next item of a collection matched by name, or false once a column of the name is missing from
    // the header or the record, or its field does not convert: the parser read it through TryGetField,
    // which swallowed every failure. The item converts with the run's culture and no format.
    [RequiresUnreferencedCode("Creates collection types and their item converters at run time.")]
    [RequiresDynamicCode("Creates collection types for the item types at run time.")]
    private static bool TryReadNamed(Type itemType, CsvCollectionField field, ICsvFieldSource source, int occurrence, out object? item)
    {
        item = null;
        // Stryker disable once Boolean : a lookup that expects a missing column never reports it, so isOptional changes nothing
        var index = source.GetFieldIndex(field.Name, occurrence, isTryGet: true, isOptional: false);

        if (index == -1)
        {
            return false;
        }

        try
        {
            // The parser converted the item with a member-less field of its own, positioned on the item's
            // column; a collection item is then read through that field, matched by its (empty) name.
            var itemField = new CsvCollectionField(memberType: null, name: null, index, byName: true, source.Culture, format: null, StringTypeName);
            item = ReadItem(itemType, source.GetField(index), itemField, source, outer: null);
            return true;
        }
#pragma warning disable CA1031 // the parser's TryGetField swallowed every failure and ended the collection
        catch (Exception)
#pragma warning restore CA1031
        {
            return false;
        }
    }



    // One item: a scalar through its value conversion, a collection through its own converter (which
    // reads the whole collection again from the same field, as the parser's nested converters did).
    [RequiresUnreferencedCode("Creates collection types and their item converters at run time.")]
    [RequiresDynamicCode("Creates collection types for the item types at run time.")]
    private static object? ReadItem(Type itemType, string? text, CsvCollectionField field, ICsvFieldSource source, ReadChain? outer)
    {
        if (CsvConverterKinds.Of(itemType) == CsvConverterKind.Collection)
        {
            return For(itemType).Read(field, source, text, outer);
        }

        try
        {
            return CsvValueConverter.For(itemType).FromText(text, field.Culture, field.Format);
        }
        catch (CsvConversionException ex)
        {
            throw CsvReadFailure.Conversion(ex.Text, field.TypeName);
        }
    }



    // The parser created the array through its one-int constructor; a multidimensional array has none.
    [RequiresDynamicCode("Creates an array of the item type at run time.")]
    private static Array CreateArray(Type arrayType, Type itemType, int length)
    {
        if (arrayType.GetArrayRank() != 1)
        {
            throw new MissingMethodException("Constructor '" + arrayType.FullName + "(System.Int32)' was not found.");
        }

        if (length < 0)
        {
            // A record shorter than the collection's own column (only when missing fields are tolerated).
            throw new OverflowException();
        }

        return Array.CreateInstance(itemType, length);
    }



    [SuppressMessage("Usage", "MA0012:Do not raise reserved exception type", Justification = "Parity with CsvHelper, which indexed the header record with no bounds check.")]
    [SuppressMessage("Major Code Smell", "S112:General or reserved exceptions should never be thrown", Justification = "Parity with CsvHelper, which indexed the header record with no bounds check.")]
    private static string HeaderName(ICsvFieldSource source, int index)
    {
        var header = source.HeaderRecord;

        // Stryker disable once Statement,Block : without the check the indexer dereferences the missing header and throws the same NullReferenceException
        if (header is null)
        {
            throw new NullReferenceException();
        }

        if (index >= header.Count)
        {
            throw new IndexOutOfRangeException();
        }

        return header[index];
    }



    // The collection reads in progress, innermost first.
    private sealed class ReadChain
    {
        private readonly CsvCollectionConverter _converter;

        private readonly CsvCollectionField _field;

        private readonly ReadChain? _outer;



        public ReadChain(CsvCollectionConverter converter, CsvCollectionField field, ReadChain? outer)
        {
            _converter = converter;
            _field = field;
            _outer = outer;
        }



        public static bool Contains(ReadChain? chain, CsvCollectionConverter converter, CsvCollectionField field)
        {
            for (var read = chain; read is not null; read = read._outer)
            {
                if (ReferenceEquals(read._converter, converter) && ReferenceEquals(read._field, field))
                {
                    return true;
                }
            }

            return false;
        }
    }
}
