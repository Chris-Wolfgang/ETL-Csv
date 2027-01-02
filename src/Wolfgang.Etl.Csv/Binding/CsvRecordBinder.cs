using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Linq.Expressions;
using System.Reflection;
#if NET5_0_OR_GREATER
using System.Runtime.CompilerServices;
#endif

namespace Wolfgang.Etl.Csv.Binding;

/// <summary>
/// Binds the current record of a file to a record type through its <see cref="CsvRecordBinding"/> and
/// the <see cref="CsvValueConverter"/>s (#931). One binder serves one run.
/// </summary>
/// <remarks>
/// <para>
/// The binder reproduces how CsvHelper 33 bound records, so files read exactly as before:
/// </para>
/// <list type="bullet">
/// <item>a type's layout is the one registered for it or, failing that, for its nearest base type; a type
/// with neither gets the convention layout, which is then registered for it (and so for its derived
/// types) for the rest of the run; a discriminator type with no layout of its own binds with its own
/// convention layout, never its base type's (#984), where CsvHelper dropped its columns;</item>
/// <item>the column each member reads is looked up once per type, on the first record bound to it;</item>
/// <item>a type with constructor parameters is built through its constructor alone; any other type is
/// created and its settable members filled in layout order, nested objects after the members;</item>
/// <item>a primitive record type is read from the first field;</item>
/// <item>an empty or missing field with a <see cref="CsvMemberBinding.Default"/> takes the default.</item>
/// </list>
/// <para>
/// A field that does not convert raises <see cref="CsvReadFailure"/> of kind
/// <see cref="CsvDataErrorKind.Conversion"/>; an exception from the record type's own code (a
/// constructor or setter) raises one of kind <see cref="CsvDataErrorKind.Other"/>. Failures the parser
/// raises while fields are read propagate unchanged (see <see cref="ICsvFieldSource.IsSourceFailure"/>). A
/// record type that implements <see cref="System.Collections.IEnumerable"/> and has no registered layout
/// throws <see cref="InvalidOperationException"/> before a record is bound (see
/// <see cref="CsvBindingRegistry.RejectCollection"/>).
/// </para>
/// </remarks>
internal sealed class CsvRecordBinder
{
    private const string StringTypeName = "String";

    private readonly ICsvFieldSource _source;

    private readonly CsvBindingRegistry _registry;

    private readonly Dictionary<Type, Func<object?>> _creators = new();

    // Indexer assignments of the creator being planned, checked once it is planned (see CheckIndexers).
    private readonly List<Expression<Action>> _indexerAssignments = new();



    /// <summary>
    /// Initializes a new instance of the <see cref="CsvRecordBinder"/> class.
    /// </summary>
    /// <param name="source">The fields of the current record.</param>
    public CsvRecordBinder(ICsvFieldSource source)
    {
        _source = source;
        _registry = new CsvBindingRegistry(source.HasHeaderRecord);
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



    /// <summary>
    /// Returns the names of the header columns <paramref name="type"/> requires that the header lacks,
    /// registering the type's convention layout first when it has none.
    /// </summary>
    /// <param name="type">The record type.</param>
    /// <returns>The missing names, in the order they were checked.</returns>
    [RequiresUnreferencedCode("Reflects over the public properties and constructors of the record type when it has no registered layout.")]
    public IReadOnlyList<string> FindMissingHeaders(Type type)
    {
        var missing = new List<string>();
        FindMissingHeaders(_registry.Resolve(type), missing);
        return missing;
    }



    /// <summary>Binds the current record to <paramref name="type"/>.</summary>
    /// <param name="type">The record type.</param>
    /// <param name="asObject">
    /// Whether the record is requested as <see cref="object"/> rather than as <paramref name="type"/>
    /// (a discriminated row). The parser could not hand a value type back that way.
    /// </param>
    /// <returns>The record.</returns>
    /// <exception cref="CsvReadFailure">The record could not be bound.</exception>
    /// <exception cref="InvalidOperationException">
    /// <paramref name="type"/> implements <see cref="System.Collections.IEnumerable"/> and has no registered layout.
    /// </exception>
    [RequiresUnreferencedCode("Reflects over the public properties and constructors of the record type and the types of its properties.")]
    [RequiresDynamicCode("Creates the collection types of collection-typed members and parameters at run time.")]
    public object? Read(Type type, bool asObject)
    {
        // A setup mistake, not a bad record (#932): raised before the try, so it reaches the caller as it is.
        if (!_creators.ContainsKey(type))
        {
            _registry.RejectCollection(type);
        }

        try
        {
            if (!_creators.TryGetValue(type, out var creator))
            {
                // Stryker disable once Statement : on net10.0 (the TFM Stryker runs) building the indexer access throws, so no assignment is ever queued; the older TFMs, where it builds, run this
                _indexerAssignments.Clear();
                creator = CreateCreator(type);
                // Stryker disable once Statement : on net10.0 (the TFM Stryker runs) building the indexer access throws, so no assignment is ever queued; the older TFMs, where it builds, run this
                CheckIndexers();
                _creators[type] = creator;
            }

            if (asObject && type.IsValueType)
            {
                throw CsvReadFailure.Unreadable(new InvalidCastException($"Unable to cast object of type 'System.Func`1[{type}]' to type 'System.Func`1[System.Object]'."));
            }

            return creator();
        }
        catch (Exception ex) when (ex is not CsvReadFailure && !_source.IsSourceFailure(ex))
        {
            throw CsvReadFailure.Unreadable(ex);
        }
    }



    // A row read as object: each field keyed by its header name (a later duplicate name overwrites the
    // field but keeps the first one's place), or by Field1, Field2, ... when the file has no header. With a
    // header, a field past the end of the record reads as null and one past the end of the header is left
    // out; without one, every field of the record is kept. Each field stays text.
    private object CreateDynamicRecord()
    {
        var record = new FastDynamicObject();
        IDictionary<string, object?> fields = record;
        var header = _source.HeaderRecord;

        if (header is not null)
        {
            for (var i = 0; i < header.Count; i++)
            {
                _ = _source.TryGetField(i, out var field);
                fields[header[i]] = field;
            }

            return record;
        }

        for (var i = 0; i < _source.FieldCount; i++)
        {
            fields["Field" + (i + 1).ToString(System.Globalization.CultureInfo.InvariantCulture)] = _source.GetField(i);
        }

        return record;
    }



    private void FindMissingHeaders(CsvRecordBinding binding, List<string> missing)
    {
        foreach (var parameter in binding.Parameters)
        {
            if (parameter.ConstructorBinding is not null)
            {
                FindMissingHeaders(parameter.ConstructorBinding, missing);
            }
            else if (parameter.ReferenceBinding is not null)
            {
                FindMissingHeaders(parameter.ReferenceBinding, missing);
            }
            else if (_source.GetFieldIndex(parameter.Name, 0, isTryGet: true, isOptional: false) == -1)
            {
                missing.Add(parameter.Name);
            }
        }

        foreach (var member in binding.Members)
        {
            if (member.CanRead && (!member.IsIndexSet || member.IsNameSet) && !member.Optional && _source.GetFieldIndex(member.Name, 0, isTryGet: true, isOptional: false) == -1)
            {
                missing.Add(member.Name);
            }
        }

        foreach (var reference in binding.References)
        {
            if (reference.CanRead)
            {
                FindMissingHeaders(reference.Binding, missing);
            }
        }
    }



    [RequiresUnreferencedCode("Reflects over the public properties and constructors of the record type and the types of its properties.")]
    [SuppressMessage("Usage", "MA0015:Specify the parameter name in ArgumentException", Justification = "The message must match CsvHelper's word for word (the parity suite checks it); a parameter name would append \"(Parameter 'type')\".")]
    [RequiresDynamicCode("Creates the collection types of collection-typed members and parameters at run time.")]
    private Func<object?> CreateCreator(Type type)
    {
        if (type.IsPrimitive)
        {
            var converter = CsvValueConverter.For(type);
            var culture = _source.Culture;
            var typeName = type.Name;

            // CsvHelper named String here whatever the record type; the library names the type the field
            // failed to convert to (#1019).
            return () => Convert(converter, _source.GetField(0), culture, format: null, typeName);
        }

        if (type == typeof(object))
        {
            return CreateDynamicRecord;
        }

        var binding = _registry.Resolve(type);

        if (binding.Parameters.Count > 0)
        {
            var construct = PlanConstruction(binding);

            if (binding.RecordType != type)
            {
                // The base type's constructor builds a base instance, which cannot be returned as the type.
                throw new ArgumentException($"Expression of type '{binding.RecordType}' cannot be used for return type '{type}'");
            }

            return construct;
        }

        var assignments = PlanAssignments(binding, out var indexers);

        if (assignments.Count == 0)
        {
            throw CsvReadFailure.Unreadable();
        }

        AssignIndexers(indexers, type);

        return () =>
        {
            var instance = CreateInstance(type, _source);
            foreach (var assign in assignments)
            {
                assign(instance);
            }

            return instance;
        };
    }



    // The type's constructor with the most parameters, called with an argument per bound parameter. A
    // parameter whose column the header lacks has no argument, which fails like a constructor call with
    // too few arguments.
    [RequiresUnreferencedCode("Reflects over the public properties and constructors of the bound types.")]
    [RequiresDynamicCode("Creates the collection types of collection-typed members and parameters at run time.")]
    private Func<object?> PlanConstruction(CsvRecordBinding binding)
    {
        var arguments = PlanArguments(binding, out var argumentTypes);
        var constructor = CsvBindingBuilder.GetConstructorWithMostParameters(binding.RecordType);

        // The parser compiled a constructor call here; building one checks the argument count, and compiling
        // it that the type can be constructed, with the framework's own exceptions when not.
        EnsureConstructible(constructor, argumentTypes);

        return () =>
        {
            var values = new object?[arguments.Count];
            for (var i = 0; i < values.Length; i++)
            {
                values[i] = arguments[i]();
            }

            return Invoke(constructor, values, _source);
        };
    }



    [RequiresUnreferencedCode("Reflects over the public properties and constructors of the bound types.")]
    [RequiresDynamicCode("Creates the collection types of collection-typed parameters at run time.")]
    private List<Func<object?>> PlanArguments(CsvRecordBinding binding, out List<Type> argumentTypes)
    {
        var arguments = new List<Func<object?>>();
        argumentTypes = new List<Type>();

        foreach (var parameter in binding.Parameters)
        {
            var parameterType = parameter.Parameter.ParameterType;

            if (parameter.ConstructorBinding is not null)
            {
                arguments.Add(PlanConstruction(parameter.ConstructorBinding));
            }
            else if (parameter.ReferenceBinding is not null)
            {
                var assignments = PlanAssignments(parameter.ReferenceBinding, out var indexers);
                AssignIndexers(indexers, parameterType);
                arguments.Add(() => CreateAndAssign(parameterType, assignments));
            }
            else
            {
                int index;
                if (_source.HasHeaderRecord)
                {
                    // Stryker disable once Boolean : the header check has already failed for a missing column, and polymorphic rows set MissingFieldFound to null, so a column the header lacks reads as -1 whatever the flags say
                    index = _source.GetFieldIndex(parameter.Name, 0, isTryGet: false, isOptional: false);
                    if (index == -1)
                    {
                        continue;
                    }
                }
                else
                {
                    index = parameter.Index;
                }

                var culture = _source.Culture;

                if (CsvConverterKinds.Of(parameterType) == CsvConverterKind.Collection)
                {
                    // The parser gave a parameter's converter no member, so it reports as String.
                    var collection = CsvCollectionConverter.For(parameterType);
                    var field = new CsvCollectionField(memberType: null, parameter.Name, parameter.Index, _source.HasHeaderRecord, culture, format: null, StringTypeName);
                    arguments.Add(() => collection.Read(field, _source, _source.GetField(index)));
                }
                else
                {
                    var converter = CsvValueConverter.For(parameterType);
                    arguments.Add(() => Convert(converter, _source.GetField(index), culture, format: null, StringTypeName));
                }
            }

            argumentTypes.Add(parameterType);
        }

        return arguments;
    }



    [RequiresUnreferencedCode("Reflects over the public properties and constructors of the bound types.")]
    [RequiresDynamicCode("Creates the collection types of collection-typed members and parameters at run time.")]
    private List<Action<object>> PlanAssignments(CsvRecordBinding binding, out List<PropertyInfo> indexers)
    {
        var assignments = new List<Action<object>>();
        indexers = new List<PropertyInfo>();

        foreach (var member in binding.Members)
        {
            if (PlanValue(member) is { } value)
            {
                var property = member.Property;
                if (property.GetIndexParameters().Length > 0)
                {
                    // The parser bound each member it read; an indexer binds, but cannot be assigned.
                    _ = Expression.Bind(property, Expression.Default(property.PropertyType));
                    indexers.Add(property);
                }

                assignments.Add(instance => SetValue(property, instance, value(), _source));
            }
        }

        foreach (var reference in binding.References)
        {
            if (!reference.CanRead)
            {
                continue;
            }

            Func<object?> value;
            if (reference.Binding.Parameters.Count > 0)
            {
                value = PlanConstruction(reference.Binding);
            }
            else
            {
                var propertyType = reference.Property.PropertyType;
                var nested = PlanAssignments(reference.Binding, out var nestedIndexers);
                AssignIndexers(nestedIndexers, propertyType);
                value = () => CreateAndAssign(propertyType, nested);
            }

            var property = reference.Property;
            assignments.Add(instance => SetValue(property, instance, value(), _source));
        }

        return assignments;
    }



    // How a member is read, or null when the read leaves it alone: not settable, or matched by name to a
    // column the header lacks and with no default.
    [RequiresUnreferencedCode("Creates the collection types of collection-typed members at run time.")]
    [RequiresDynamicCode("Creates the collection types of collection-typed members at run time.")]
    private Func<object?>? PlanValue(CsvMemberBinding member)
    {
        if (!member.CanRead)
        {
            return null;
        }

        var index = member.Index;
        if (_source.HasHeaderRecord && (member.IsNameSet || !member.IsIndexSet))
        {
            // Stryker disable once Boolean : the header check has already failed for a missing column, and polymorphic rows set MissingFieldFound to null, so a column the header lacks reads as -1 whatever the flags say
            index = _source.GetFieldIndex(member.Name, 0, isTryGet: false, isOptional: member.Optional);
            if (index == -1 && !member.IsDefaultSet)
            {
                return null;
            }
        }

        var convert = PlanConversion(member);

        if (!member.IsDefaultSet)
        {
            return () => convert(_source.GetField(index));
        }

        // An empty field, or a column the header lacks, takes the default, converted with the member's
        // format (the string converter hands the text back as is).
        var defaultText = member.Default!;

        return () =>
        {
            var field = index == -1 ? string.Empty : _source.GetField(index);

            if ((field ?? string.Empty).Length != 0)
            {
                return convert(field);
            }

            return convert(defaultText);
        };
    }



    // How the member's field converts. A collection-typed member reads its own run of fields, starting
    // from its place in the layout (not the header column its name matched), and sees the field only to
    // report a failure.
    [RequiresUnreferencedCode("Creates the collection types of collection-typed members at run time.")]
    [RequiresDynamicCode("Creates the collection types of collection-typed members at run time.")]
    private Func<string?, object?> PlanConversion(CsvMemberBinding member)
    {
        var culture = _source.Culture;
        var format = member.Format;
        var typeName = member.Type.Name;

        if (CsvConverterKinds.Of(member.Type) == CsvConverterKind.Collection)
        {
            var collection = CsvCollectionConverter.For(member.Type);
            var byName = member.IsNameSet || (_source.HasHeaderRecord && !member.IsIndexSet);
            var field = new CsvCollectionField(member.Type, member.Name, member.Index, byName, culture, format, typeName);
            return text => collection.Read(field, _source, text);
        }

        var converter = CsvValueConverter.For(member.Type);
        return text => Convert(converter, text, culture, format, typeName);
    }



    private static object? Convert(CsvValueConverter converter, string? text, System.Globalization.CultureInfo culture, string? format, string typeName)
    {
        try
        {
            return converter.FromText(text, culture, format);
        }
        catch (CsvConversionException ex)
        {
            throw CsvReadFailure.Conversion(ex.Text, typeName);
        }
    }



    // The parser assigned the members of each new instance through a member access, which an indexer
    // cannot be. It fails as the parser did, with the framework's own exception: building the access
    // throws on some frameworks; on others the access builds and the compiled creator fails when it
    // first runs, before it reads a field.
    private void AssignIndexers(List<PropertyInfo> indexers, Type instanceType)
    {
        foreach (var property in indexers)
        {
            // Stryker disable once String : the variable's name only shows in a debugger view of the expression
            var instance = Expression.Variable(instanceType, "instance");
            var assign = Expression.Assign
            (
                Expression.MakeMemberAccess(instance, property),
                Expression.Default(property.PropertyType)
            );

            // Stryker disable once Statement,Initializer : on net10.0 (the TFM Stryker runs) building the indexer access throws, so no assignment is ever queued; the older TFMs, where it builds, run this
            _indexerAssignments.Add(Expression.Lambda<Action>(Expression.Block(new[] { instance }, new List<Expression> { assign })));
        }
    }



    private void CheckIndexers()
    {
        foreach (var assignment in _indexerAssignments)
        {
            // Stryker disable once Statement : on net10.0 (the TFM Stryker runs) building the indexer access throws, so no assignment is ever queued; the older TFMs, where it builds, run this
            assignment.Compile()();
        }
    }



    [RequiresUnreferencedCode("Creates the type through its parameterless constructor.")]
    private object CreateAndAssign(Type type, List<Action<object>> assignments)
    {
        var instance = CreateInstance(type, _source);
        foreach (var assign in assignments)
        {
            assign(instance);
        }

        return instance;
    }



    // A value type is its default; a class is created through its first parameterless constructor of any
    // visibility, as the parser's object creator did.
    [RequiresUnreferencedCode("Creates the type through its parameterless constructor.")]
    [SuppressMessage("Security Hotspot", "S3011:Reflection should not be used to increase accessibility of classes, methods, or fields", Justification = "Parity with CsvHelper's object creator, which builds records through non-public parameterless constructors.")]
    internal static object CreateInstance(Type type, ICsvFieldSource source)
    {
        if (type.IsValueType)
        {
#if NET5_0_OR_GREATER
            return RuntimeHelpers.GetUninitializedObject(type);
#else
            return System.Runtime.Serialization.FormatterServices.GetUninitializedObject(type);
#endif
        }

        var constructor = type
            .GetConstructors(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
            .FirstOrDefault(c => c.GetParameters().Length == 0);

        if (constructor is null)
        {
            throw new MissingMethodException("Constructor '" + type.FullName + "()' was not found.");
        }

        // The parser compiled a call to the constructor; compiling one checks that the type can be
        // constructed (an abstract class cannot), with the framework's own exception when not.
        EnsureConstructible(constructor, Type.EmptyTypes);

        return Invoke(constructor, Array.Empty<object?>(), source);
    }



    private static void EnsureConstructible(ConstructorInfo constructor, IEnumerable<Type> argumentTypes)
    {
        var call = Expression.New(constructor, argumentTypes.Select(Expression.Default));

        if (constructor.DeclaringType!.IsAbstract)
        {
            _ = Expression.Lambda<Func<object>>(call).Compile();
        }
    }



    private static object Invoke(ConstructorInfo constructor, object?[] arguments, ICsvFieldSource source)
    {
        try
        {
            return constructor.Invoke(arguments);
        }
        catch (TargetInvocationException ex) when (ex.InnerException is not null)
        {
            throw Unwrap(ex.InnerException, source);
        }
    }



    private static void SetValue(PropertyInfo property, object instance, object? value, ICsvFieldSource source)
    {
        try
        {
            property.SetValue(instance, value);
        }
        catch (TargetInvocationException ex) when (ex.InnerException is not null)
        {
            throw Unwrap(ex.InnerException, source);
        }
    }



    // The parser called the record type's code directly, so an exception from it reached the parser
    // unwrapped: a parser exception as itself, anything else as the cause of an unreadable record.
    private static Exception Unwrap(Exception inner, ICsvFieldSource source) =>
        source.IsSourceFailure(inner) ? inner : CsvReadFailure.Unreadable(inner);
}
