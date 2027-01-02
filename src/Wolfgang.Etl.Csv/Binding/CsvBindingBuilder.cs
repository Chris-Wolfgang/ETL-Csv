using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Reflection;

namespace Wolfgang.Etl.Csv.Binding;

/// <summary>
/// Builds the <see cref="CsvRecordBinding"/> of a record type (#931): by convention from its public
/// properties, from its <see cref="CsvColumnAttribute"/> / <see cref="CsvIgnoreAttribute"/> attributes, or
/// from a list of <see cref="CsvColumnMap"/>s.
/// </summary>
/// <remarks>
/// The convention is the one CsvHelper 33's auto-mapping applied, so a record type keeps the columns,
/// column order and constructor binding it had while CsvHelper bound it:
/// <list type="bullet">
/// <item>every public instance property is a column, numbered in reflection order (the type's own
/// properties first, then each base type's); a property hidden with <c>new</c> counts once;</item>
/// <item>a property whose type has no value conversion (see <see cref="CsvConverterKinds"/>) binds to
/// the columns of its own properties, numbered after the columns before it;</item>
/// <item>a collection-typed property is left out when columns are matched by header;</item>
/// <item>a class without a public parameterless constructor is read through its public constructor with
/// the most parameters, each parameter bound to the column of its own name.</item>
/// </list>
/// </remarks>
internal static class CsvBindingBuilder
{
    private const BindingFlags PublicInstance = BindingFlags.Public | BindingFlags.Instance;

    /// <summary>
    /// Throws when <paramref name="type"/> implements <see cref="IEnumerable"/>, which has no convention
    /// layout: a setup mistake, not bad data, so it reaches the caller on every path (#932).
    /// </summary>
    /// <param name="type">The record type.</param>
    /// <exception cref="InvalidOperationException"><paramref name="type"/> implements <see cref="IEnumerable"/>.</exception>
    public static void RejectCollection(Type type)
    {
        if (typeof(IEnumerable).IsAssignableFrom(type))
        {
            throw new InvalidOperationException
            (
                "The type " + type.Name + " cannot be mapped to columns because it implements IEnumerable."
            );
        }
    }



    /// <summary>
    /// Returns the convention layout of <paramref name="type"/>.
    /// </summary>
    /// <param name="type">The record type.</param>
    /// <param name="hasHeaderRecord">Whether columns are matched by header, which leaves collection-typed properties out.</param>
    /// <returns>The layout.</returns>
    /// <exception cref="InvalidOperationException">
    /// <paramref name="type"/> implements <see cref="IEnumerable"/>, or a constructor parameter refers back to a type that contains it.
    /// </exception>
    [RequiresUnreferencedCode("Reflects over the public properties and constructors of the record type and of the types of its properties.")]
    public static CsvRecordBinding Convention(Type type, bool hasHeaderRecord)
    {
        RejectCollection(type);

        var binding = new CsvRecordBinding(type);
        var parents = new LinkedList<Type>();

        if (ShouldUseConstructorParameters(type))
        {
            MapConstructorParameters(binding, hasHeaderRecord, parents, indexStart: 0);
        }

        MapMembers(binding, hasHeaderRecord, parents, indexStart: 0);

        return binding;
    }



    /// <summary>
    /// Returns the layout of <paramref name="type"/> given by its <see cref="CsvColumnAttribute"/> and
    /// <see cref="CsvIgnoreAttribute"/> attributes on top of the convention, or <see langword="null"/>
    /// when no property carries either attribute (the convention then applies at run time).
    /// </summary>
    /// <param name="type">The record type.</param>
    /// <returns>The layout, or <see langword="null"/>.</returns>
    /// <exception cref="InvalidOperationException">Two properties bind the same index or, when bound by name, the same column name.</exception>
    [RequiresUnreferencedCode("Reflects over the public properties and constructors of the record type and of the types of its properties.")]
    public static CsvRecordBinding? FromAttributes([DynamicallyAccessedMembers(DynamicallyAccessedMemberTypes.PublicProperties)] Type type)
    {
        var properties = type.GetProperties(PublicInstance);

        // Attribute.IsDefined walks overridden properties; PropertyInfo.IsDefined ignores 'inherit'.
        var hasAnyAttributes = properties.Any
        (
            p => Attribute.IsDefined(p, typeof(CsvColumnAttribute), inherit: true)
              || Attribute.IsDefined(p, typeof(CsvIgnoreAttribute), inherit: true)
        );

        if (!hasAnyAttributes)
        {
            return null;
        }

        var binding = Convention(type, hasHeaderRecord: true);

        // Index the convention's members by declaring type + name once, so each property is an O(1)
        // lookup. The PropertyInfo from Type.GetProperties and the one the convention holds differ in
        // ReflectedType for inherited properties, so they are not Equal.
        var membersByKey = binding.Members.ToDictionary(m => MemberKey(m.Property), StringComparer.Ordinal);
        foreach (var property in properties)
        {
            ApplyAttributes(binding, membersByKey, property);
        }

        ValidateNoDuplicateAttributes(type, properties, binding);

        return binding;
    }



    /// <summary>
    /// Returns the layout of <paramref name="type"/> given by <paramref name="columnMaps"/>: only the
    /// listed properties, each placed at the next free index unless its map sets one.
    /// </summary>
    /// <param name="type">The record type.</param>
    /// <param name="columnMaps">The column maps; already checked for duplicates.</param>
    /// <returns>The layout.</returns>
    /// <exception cref="ArgumentException">A column map names a property the type does not have.</exception>
    [RequiresUnreferencedCode("Reflects over the public properties of the record type.")]
    public static CsvRecordBinding FromColumnMaps
    (
        [DynamicallyAccessedMembers(DynamicallyAccessedMemberTypes.PublicProperties)] Type type,
        IReadOnlyList<CsvColumnMap> columnMaps
    )
    {
        // A 'new'-shadowed property appears once per declaring type and an overloaded indexer once per
        // overload, so key by name and keep the most-derived non-indexer declaration — the member a
        // caller reaches through the type.
        var properties = type
            .GetProperties(PublicInstance)
            .Where(p => p.GetIndexParameters().Length == 0)
            .GroupBy(p => p.Name, StringComparer.Ordinal)
            .ToDictionary
            (
                g => g.Key,
                // Stryker disable once Linq : a GroupBy group always has at least one element, so First and FirstOrDefault return the same property
                g => g.OrderByDescending(p => InheritanceDepth(p.DeclaringType)).First(),
                StringComparer.Ordinal
            );

        var binding = new CsvRecordBinding(type);
        foreach (var column in columnMaps)
        {
            if (!properties.TryGetValue(column.PropertyName, out var property))
            {
                throw new ArgumentException
                (
                    $"Property '{column.PropertyName}' was not found on type '{type.FullName}'.",
                    nameof(columnMaps)
                );
            }

            var member = binding.Map(property);
            ApplyColumnSettings(member, column.Index, column.Name, column.Optional, column.Format, column.Default);
            binding.MarkConfigured(member);
        }

        return binding;
    }



    /// <summary>
    /// Returns a message naming the first property, index or name that <paramref name="columnMaps"/>
    /// maps twice, or <see langword="null"/> when there is none.
    /// </summary>
    /// <param name="columnMaps">The column maps.</param>
    /// <returns>The message, or <see langword="null"/>.</returns>
    /// <remarks>
    /// Shared by the runtime column-map path (which throws <see cref="ArgumentException"/>) and the
    /// <see cref="CsvSchema"/> constructor (which throws <see cref="InvalidOperationException"/> from
    /// <c>Build()</c> / <c>For&lt;T&gt;()</c>, so a bad schema fails where it is made, not at the first read; #562).
    /// </remarks>
    public static string? FindDuplicateColumn(IReadOnlyList<CsvColumnMap> columnMaps)
    {
        // HashSet<T> takes no capacity with a comparer on net462 or netstandard2.0, so only the dictionaries are pre-sized.
        var seenProperties = new HashSet<string>(StringComparer.Ordinal);
        var seenIndices = new Dictionary<int, string>(columnMaps.Count);
        var seenNames = new Dictionary<string, string>(columnMaps.Count, StringComparer.Ordinal);

        foreach (var col in columnMaps)
        {
            if (!seenProperties.Add(col.PropertyName))
            {
                return $"Duplicate column map for property '{col.PropertyName}'.";
            }

            if (col.Index != CsvColumnMap.IndexNotSet && seenIndices.TryGetValue(col.Index, out var firstProperty))
            {
                return $"Duplicate column index {col.Index} on property '{col.PropertyName}' (already bound by '{firstProperty}').";
            }

            if (col.Index != CsvColumnMap.IndexNotSet)
            {
                seenIndices.Add(col.Index, col.PropertyName);
            }
            else if (col.Name is { Length: > 0 } name)
            {
                if (seenNames.TryGetValue(name, out var firstByName))
                {
                    return $"Duplicate column name '{name}' on property '{col.PropertyName}' (already bound by '{firstByName}').";
                }

                seenNames.Add(name, col.PropertyName);
            }
        }

        return null;
    }



    /// <summary>Returns the number of types from <paramref name="type"/> up to and including <see cref="object"/>.</summary>
    /// <param name="type">The type, or <see langword="null"/>.</param>
    /// <returns>The depth; 0 for <see langword="null"/>.</returns>
    public static int InheritanceDepth(Type? type)
    {
        var depth = 0;
        for (var current = type; current is not null; current = current.BaseType)
        {
            depth++;
        }

        return depth;
    }



    /// <summary>
    /// Returns whether a type with no value conversion is built through its constructor parameters:
    /// a class that has a public constructor but no public parameterless one.
    /// </summary>
    /// <param name="type">The type.</param>
    /// <returns><see langword="true"/> to bind the constructor's parameters.</returns>
    [RequiresUnreferencedCode("Reflects over the public constructors of the type.")]
    internal static bool ShouldUseConstructorParameters(Type type) =>
        !HasParameterlessConstructor(type)
        && HasConstructor(type)
        && !type.IsValueType
        && !type.IsPrimitive
        && !type.IsEnum
        && !type.IsInterface
        && Type.GetTypeCode(type) == TypeCode.Object;



    /// <summary>Returns the public constructor with the most parameters (the first declared, on a tie).</summary>
    /// <param name="type">The type.</param>
    /// <returns>The constructor.</returns>
    /// <exception cref="InvalidOperationException">The type has no public constructor.</exception>
    [RequiresUnreferencedCode("Reflects over the public constructors of the type.")]
    internal static ConstructorInfo GetConstructorWithMostParameters(Type type) =>
        type
            .GetConstructors()
            .OrderByDescending(c => c.GetParameters().Length)
            .First();



    [RequiresUnreferencedCode("Reflects over the public properties and constructors of the bound types.")]
    private static void MapMembers(CsvRecordBinding binding, bool hasHeaderRecord, LinkedList<Type> parents, int indexStart)
    {
        var recordType = binding.RecordType;
        // GetUniqueProperties already keeps one property per name, most-derived first.
        var properties = GetUniqueProperties(recordType)
            .Select(property => GetDeclaringProperty(recordType, property))
            .ToList();

        foreach (var property in properties)
        {
            var propertyType = property.PropertyType;
            var kind = CsvConverterKinds.Of(propertyType);

            if (hasHeaderRecord && kind == CsvConverterKind.Collection)
            {
                continue;
            }

            if (kind != CsvConverterKind.None)
            {
                binding.AddMember(new CsvMemberBinding(property) { Index = binding.GetMaxIndex() + 1 });
                continue;
            }

            if (IsCircularReference(propertyType, parents))
            {
                continue;
            }

            _ = parents.AddLast(recordType);

            var nested = new CsvRecordBinding(propertyType);
            var nestedStart = Math.Max(binding.GetMaxIndex() + 1, indexStart);

            if (HasConstructor(propertyType) && !HasParameterlessConstructor(propertyType) && !IsUserDefinedStruct(propertyType))
            {
                MapConstructorParameters(nested, hasHeaderRecord, parents, nestedStart);
            }

            MapMembers(nested, hasHeaderRecord, parents, nestedStart);
            Drop(parents, parents.Find(recordType)!);

            if (nested.Members.Count > 0 || nested.References.Count > 0)
            {
                binding.AddReference(new CsvReferenceBinding(property, nested));
            }
        }

        binding.ReIndex(indexStart);
    }



    [RequiresUnreferencedCode("Reflects over the public properties and constructors of the bound types.")]
    private static void MapConstructorParameters(CsvRecordBinding binding, bool hasHeaderRecord, LinkedList<Type> parents, int indexStart)
    {
        var recordType = binding.RecordType;
        var constructor = GetConstructorWithMostParameters(recordType);
        binding.Constructor = constructor;

        foreach (var parameter in constructor.GetParameters())
        {
            var parameterBinding = new CsvParameterBinding(parameter);
            var parameterType = parameter.ParameterType;
            var hasNoConversion = CsvConverterKinds.Of(parameterType) == CsvConverterKind.None;

            if (hasNoConversion && (HasParameterlessConstructor(parameterType) || IsUserDefinedStruct(parameterType)))
            {
                if (IsCircularReference(parameterType, parents))
                {
                    throw new InvalidOperationException
                    (
                        // The text CsvHelper 33 used, kept so the exception reads the same.
                        $"A circular reference was detected in constructor paramter '{parameter.Name}'.Since all parameters must be supplied for a constructor, this parameter can't be skipped."
                    );
                }

                _ = parents.AddLast(recordType);
                var nested = new CsvRecordBinding(parameterType);
                MapMembers(nested, hasHeaderRecord, parents, Math.Max(binding.GetMaxIndex(isParameter: true) + 1, indexStart));
                // Stryker disable once Statement : the record type has no public parameterless constructor, so no parameter can name it again and it is never in the parents a later parameter or property checks; the drop keeps the parents as CsvHelper 33 did
                Drop(parents, parents.Find(recordType)!);
                parameterBinding.ReferenceBinding = nested;
            }
            else if (hasNoConversion && ShouldUseConstructorParameters(parameterType))
            {
                _ = parents.AddLast(recordType);
                var nested = new CsvRecordBinding(parameterType);
                MapConstructorParameters(nested, hasHeaderRecord, parents, Math.Max(binding.GetMaxIndex(isParameter: true) + 1, indexStart));
                // Stryker disable once Statement : the record type has no public parameterless constructor, so no parameter can name it again and it is never in the parents a later parameter or property checks; the drop keeps the parents as CsvHelper 33 did
                Drop(parents, parents.Find(recordType)!);
                parameterBinding.ConstructorBinding = nested;
            }
            else
            {
                parameterBinding.Index = binding.GetMaxIndex(isParameter: true) + 1;
            }

            binding.AddParameter(parameterBinding);
        }

        binding.ReIndex(indexStart);
    }



    private static void ApplyAttributes
    (
        CsvRecordBinding binding,
        IReadOnlyDictionary<string, CsvMemberBinding> membersByKey,
        PropertyInfo property
    )
    {
        var key = MemberKey(property);

        if (Attribute.IsDefined(property, typeof(CsvIgnoreAttribute), inherit: true))
        {
            if (membersByKey.TryGetValue(key, out var ignored))
            {
                ignored.Ignore = true;
                binding.MarkConfigured(ignored);
            }

            return;
        }

        var column = CsvColumnAttribute.Read(property);
        if (column is null)
        {
            return;
        }

        var member = membersByKey.TryGetValue(key, out var existing)
            ? existing
            : binding.Map(property);

        ApplyColumnSettings(member, column.Index, column.Name, column.Optional, column.Format, column.Default);
        binding.MarkConfigured(member);
    }



    // The settings CsvColumnMap and [CsvColumn] share. Index takes precedence over Name (per both types'
    // docs), so only one of them binds the column.
    private static void ApplyColumnSettings
    (
        CsvMemberBinding member,
        int index,
        string? name,
        bool optional,
        string? format,
        string? defaultValue
    )
    {
        if (index != CsvColumnMap.IndexNotSet)
        {
            member.Index = index;
            member.IsIndexSet = true;
        }
        else if (name is not null && name.Length > 0)
        {
            member.ExplicitName = name;
        }

        if (optional)
        {
            member.Optional = true;
        }

        if (format is not null && format.Length > 0)
        {
            member.Format = format;
        }

        if (defaultValue is not null)
        {
            member.Default = defaultValue;
        }
    }



    // The attribute path's counterpart of FindDuplicateColumn: two [CsvColumn] properties bound to the
    // same index (or, when header-bound, the same name) would silently read the same field. The members
    // the attributes leave to the convention count too (#989): one bound by its property name must not
    // share a [CsvColumn] name, and its position (its column when the file has no header) must not be a
    // [CsvColumn] index.
    private static void ValidateNoDuplicateAttributes(Type type, PropertyInfo[] properties, CsvRecordBinding binding)
    {
        var seenIndices = new Dictionary<int, string>();
        var seenNames = new Dictionary<string, string>(StringComparer.Ordinal);

        foreach (var property in properties)
        {
            if (Attribute.IsDefined(property, typeof(CsvIgnoreAttribute), inherit: true))
            {
                continue;
            }

            var column = CsvColumnAttribute.Read(property);
            if (column is null)
            {
                continue;
            }

            if (column.Index != CsvColumnMap.IndexNotSet)
            {
                if (seenIndices.TryGetValue(column.Index, out var first))
                {
                    throw new InvalidOperationException
                    (
                        $"Duplicate [CsvColumn] index {column.Index} on property '{property.Name}' of type '{type.FullName}' (already bound by '{first}')."
                    );
                }

                seenIndices.Add(column.Index, property.Name);
            }
            else if (column.Name is { Length: > 0 } name)
            {
                if (seenNames.TryGetValue(name, out var first))
                {
                    throw new InvalidOperationException
                    (
                        $"Duplicate [CsvColumn] name '{name}' on property '{property.Name}' of type '{type.FullName}' (already bound by '{first}')."
                    );
                }

                seenNames.Add(name, property.Name);
            }
        }

        ValidateNoConventionDuplicates(type, binding, seenIndices, seenNames);
    }



    // The members left to the convention against the [CsvColumn] indexes and names (#989).
    private static void ValidateNoConventionDuplicates
    (
        Type type,
        CsvRecordBinding binding,
        Dictionary<int, string> seenIndices,
        Dictionary<string, string> seenNames
    )
    {
        foreach (var member in binding.Members.Where(m => !m.Ignore && !m.IsIndexSet && !m.IsNameSet))
        {
            if (seenNames.TryGetValue(member.Name, out var firstByName))
            {
                throw new InvalidOperationException
                (
                    $"Duplicate column name '{member.Name}' on property '{member.Property.Name}' of type '{type.FullName}' (already bound by [CsvColumn] on '{firstByName}')."
                );
            }

            if (seenIndices.TryGetValue(member.Index, out var firstByIndex))
            {
                throw new InvalidOperationException
                (
                    $"Duplicate column index {member.Index} on property '{member.Property.Name}' of type '{type.FullName}' (its position by convention; already bound by [CsvColumn] on '{firstByIndex}')."
                );
            }
        }
    }



    // Public instance properties, the type's own first and then each base type's, the first declaration
    // of a name winning (so a property hidden with 'new' counts once, as its most derived declaration).
    [RequiresUnreferencedCode("Reflects over the public properties of the type and its base types.")]
    private static List<PropertyInfo> GetUniqueProperties(Type type)
    {
        var byName = new Dictionary<string, PropertyInfo>(StringComparer.Ordinal);
        var order = new List<PropertyInfo>();

        for (var current = type; current is not null; current = current.BaseType)
        {
            foreach (var property in current
                .GetProperties(PublicInstance | BindingFlags.DeclaredOnly)
                .Where(property => !byName.ContainsKey(property.Name)))
            {
                byName.Add(property.Name, property);
                order.Add(property);
            }
        }

        return order;
    }



    // The property as reflected from the type that declares it.
    [RequiresUnreferencedCode("Reflects over the public properties of the declaring type.")]
    private static PropertyInfo GetDeclaringProperty(Type type, PropertyInfo property)
    {
        var declaringType = property.DeclaringType!;
        if (declaringType == type)
        {
            return property;
        }

        return GetDeclaringProperty(declaringType, declaringType.GetProperty(property.Name, PublicInstance)!);
    }



    private static bool IsCircularReference(Type type, LinkedList<Type> parents) => parents.Contains(type);



    // Removes the parents from the last back to and including node, which the caller has just added.
    private static void Drop(LinkedList<Type> parents, LinkedListNode<Type> node)
    {
        LinkedListNode<Type> last;
        do
        {
            last = parents.Last!;
            parents.RemoveLast();
        }
        while (last != node);
    }



    [RequiresUnreferencedCode("Reflects over the public constructors of the type.")]
    private static bool HasParameterlessConstructor(Type type) => type.GetConstructor(Type.EmptyTypes) is not null;



    [RequiresUnreferencedCode("Reflects over the public constructors of the type.")]
    private static bool HasConstructor(Type type) => type.GetConstructors().Length != 0;



    private static bool IsUserDefinedStruct(Type type) => type.IsValueType && !type.IsPrimitive && !type.IsEnum;



    // Stable across reflected types. A string rather than a tuple: net462 has no ValueTuple.
    private static string MemberKey(MemberInfo member) => member.DeclaringType + "." + member.Name;
}
