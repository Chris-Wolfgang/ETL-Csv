using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;
using CsvHelper.Configuration;

namespace Wolfgang.Etl.Csv;

/// <summary>
/// Builds and caches CsvHelper <see cref="ClassMap{T}"/> instances from
/// <see cref="CsvColumnAttribute"/> and <see cref="CsvIgnoreAttribute"/>
/// decorations on the target type.
/// </summary>
/// <remarks>
/// Caching is per <see cref="Type"/>: the first call for a given <c>T</c>
/// pays the reflection cost, every subsequent call returns the cached map.
/// </remarks>
internal static class CsvClassMapFactory
{
    // The value type is intentionally nullable: a null entry means "this type has
    // no Wolfgang.Etl.Csv attributes, defer to the parser's default conventions".
    // Caching the negative result avoids re-reflecting on every extraction.
    private static readonly ConcurrentDictionary<Type, ClassMap?> Cache = new();

    // Runtime-maps cache: keyed weakly by the ColumnMaps list instance, so an entry dies with the
    // list (no unbounded growth when a caller builds a fresh list per run). Each entry keeps a
    // snapshot of the list's contents at build time and is revalidated on every hit, so a list that
    // is repopulated for a different layout is rebuilt rather than served a stale ClassMap.
    private static readonly ConditionalWeakTable<IReadOnlyList<CsvColumnMap>, ConcurrentDictionary<Type, RuntimeMapEntry>> RuntimeMapCache = new();



    private sealed class RuntimeMapEntry
    {
        public RuntimeMapEntry(CsvColumnMap[] snapshot, ClassMap map)
        {
            Snapshot = snapshot;
            Map = map;
        }

        public CsvColumnMap[] Snapshot { get; }

        public ClassMap Map { get; }
    }



    /// <summary>
    /// Returns a <see cref="ClassMap{T}"/> derived from the
    /// <see cref="CsvColumnAttribute"/> and <see cref="CsvIgnoreAttribute"/>
    /// decorations on <typeparamref name="T"/>, or <c>null</c> when the type
    /// has no Wolfgang.Etl.Csv attributes (in which case the underlying parser
    /// uses its default conventions).
    /// </summary>
    /// <typeparam name="T">The record type being mapped.</typeparam>
    [RequiresUnreferencedCode("Reflects over the public properties of T to build a CsvHelper ClassMap. Not safe under aggressive trimming or NativeAOT without preserving T's properties.")]
    public static ClassMap<T>? GetMap<[DynamicallyAccessedMembers(DynamicallyAccessedMemberTypes.PublicProperties)] T>()
    {
        // GetOrAdd makes the get/build/cache sequence atomic so two threads racing
        // for the same T can't both pay the reflection cost or, worse, end up with
        // distinct ClassMap instances if CsvHelper ever became sensitive to identity.
        var cached = Cache.GetOrAdd(typeof(T), static _ => BuildMap<T>());
        return (ClassMap<T>?)cached;
    }


    // Non-generic bridge for the polymorphic direct-init path (a CsvDiscriminator built without the
    // builder). Reflects the runtime type into the generic GetMap<T>, so it is RUC, and closes it with
    // MakeGenericMethod, so it is also RequiresDynamicCode — the trim/AOT-safe path is
    // CsvDiscriminatorBuilder.Map<T>, which calls the generic method directly.
    [RequiresUnreferencedCode("Reflects over the runtime type's public properties to build a CsvHelper ClassMap. Prefer CsvDiscriminatorBuilder for a trim/AOT-safe path.")]
    [RequiresDynamicCode("Reflects over the runtime type's public properties to build a CsvHelper ClassMap. Prefer CsvDiscriminatorBuilder for a trim/AOT-safe path.")]
    public static ClassMap? GetMap([DynamicallyAccessedMembers(DynamicallyAccessedMemberTypes.PublicProperties)] Type type)
    {
        var method = typeof(CsvClassMapFactory)
            .GetMethod(nameof(GetMap), BindingFlags.Public | BindingFlags.Static, binder: null, types: Type.EmptyTypes, modifiers: null)!
            .MakeGenericMethod(type);

        return (ClassMap?)method.Invoke(null, parameters: null);
    }



    [RequiresUnreferencedCode("Reflects over the public properties of T to build a CsvHelper ClassMap.")]
    private static ClassMap<T>? BuildMap<[DynamicallyAccessedMembers(DynamicallyAccessedMemberTypes.PublicProperties)] T>()
    {
        var type = typeof(T);
        var properties = type.GetProperties(BindingFlags.Public | BindingFlags.Instance);

        // Quick-out: if no Wolfgang.Etl.Csv attributes are present, defer to
        // the parser's default behaviour rather than registering a map.
        var hasAnyAttributes = properties.Any
        (
            p => Attribute.IsDefined(p, typeof(CsvColumnAttribute), inherit: true)
              || Attribute.IsDefined(p, typeof(CsvIgnoreAttribute), inherit: true)
        );

        if (!hasAnyAttributes)
        {
            return null;
        }

        var map = new DefaultClassMap<T>();
        map.AutoMap(System.Globalization.CultureInfo.CurrentCulture);

        // Index AutoMap's MemberMaps by declaring type + name once so ApplyAttributes can do
        // O(1) lookups instead of an O(N) FirstOrDefault per property — keeping
        // overall map construction O(N) instead of O(N^2) for wide records.
        // MemberMap.Data.Member is typed as MemberInfo? but is always set for entries
        // produced by AutoMap (it's the property/field the map binds to). The
        // null-forgiving operator is safe here. The key is (DeclaringType, Name) rather than the
        // MemberInfo itself: the PropertyInfo from Type.GetProperties and the one CsvHelper holds
        // differ in ReflectedType for inherited properties, so they are not Equal.
        var memberMapsByMember = map.MemberMaps.ToDictionary(mm => MemberKey(mm.Data.Member!));

        foreach (var prop in properties)
        {
            ApplyAttributes(map, memberMapsByMember, prop);
        }

        ValidateNoDuplicateAttributes(type, properties);

        return ApplyRegistrationDefaults(map);
    }



    /// <summary>
    /// Builds a <see cref="ClassMap{T}"/> from a runtime list of
    /// <see cref="CsvColumnMap"/> descriptors. Used when the layout is selected at
    /// runtime (e.g. from configuration or a database) rather than via attributes.
    /// </summary>
    /// <remarks>
    /// Cached per <paramref name="columnMaps"/> instance and <typeparamref name="T"/>: passing the
    /// same list instance with unchanged contents returns the cached <see cref="ClassMap{T}"/>
    /// without re-reflecting. The cache holds the list weakly (it does not keep it alive) and is
    /// revalidated against a snapshot of the list's contents, so a repopulated list is rebuilt.
    /// </remarks>
    /// <typeparam name="T">The record type being mapped.</typeparam>
    /// <param name="columnMaps">Runtime column descriptors. Must be non-empty.</param>
    /// <exception cref="ArgumentNullException"><paramref name="columnMaps"/> is <c>null</c>.</exception>
    /// <exception cref="ArgumentException">
    /// <paramref name="columnMaps"/> is empty, two descriptors name the same property or the same
    /// non-negative index, or a descriptor names a property that doesn't exist on <typeparamref name="T"/>.
    /// </exception>
    [RequiresUnreferencedCode("Reflects over the public properties of T to build a CsvHelper ClassMap from runtime column descriptors.")]
    public static ClassMap<T> BuildFromColumnMaps<[DynamicallyAccessedMembers(DynamicallyAccessedMemberTypes.PublicProperties)] T>
    (
        IReadOnlyList<CsvColumnMap> columnMaps
    )
    {
        if (columnMaps is null)
        {
            throw new ArgumentNullException(nameof(columnMaps));
        }

        if (columnMaps.Count == 0)
        {
            throw new ArgumentException("columnMaps must contain at least one entry.", nameof(columnMaps));
        }

        ValidateNoDuplicates(columnMaps);

        var byType = RuntimeMapCache.GetValue(columnMaps, _ => new ConcurrentDictionary<Type, RuntimeMapEntry>());
        var current = columnMaps.ToArray();

        if (byType.TryGetValue(typeof(T), out var cached) && cached.Snapshot.SequenceEqual(current))
        {
            return (ClassMap<T>)cached.Map;
        }

        var built = ApplyRegistrationDefaults(BuildClassMapFromColumnMaps<T>(columnMaps));
        byType[typeof(T)] = new RuntimeMapEntry(current, built);
        return built;
    }



    // Non-generic bridge for the polymorphic direct-init path — see GetMap(Type). RUC and
    // RequiresDynamicCode for the same reasons (reflection over the runtime type + MakeGenericMethod).
    [RequiresUnreferencedCode("Reflects over the runtime type's public properties to build a CsvHelper ClassMap. Prefer CsvDiscriminatorBuilder for a trim/AOT-safe path.")]
    [RequiresDynamicCode("Reflects over the runtime type's public properties to build a CsvHelper ClassMap. Prefer CsvDiscriminatorBuilder for a trim/AOT-safe path.")]
    public static ClassMap BuildFromColumnMaps([DynamicallyAccessedMembers(DynamicallyAccessedMemberTypes.PublicProperties)] Type type, IReadOnlyList<CsvColumnMap> columnMaps)
    {
        var method = typeof(CsvClassMapFactory)
            .GetMethod(nameof(BuildFromColumnMaps), BindingFlags.Public | BindingFlags.Static, binder: null, types: new[] { typeof(IReadOnlyList<CsvColumnMap>) }, modifiers: null)!
            .MakeGenericMethod(type);

        return (ClassMap)method.Invoke(null, new object[] { columnMaps })!;
    }



    [RequiresUnreferencedCode("Reflects over the public properties of T to build a CsvHelper ClassMap from runtime column descriptors.")]
    private static ClassMap<T> BuildClassMapFromColumnMaps<[DynamicallyAccessedMembers(DynamicallyAccessedMemberTypes.PublicProperties)] T>
    (
        IReadOnlyList<CsvColumnMap> columnMaps
    )
    {
        var type = typeof(T);
        // A 'new'-shadowed property appears once per declaring type and an overloaded indexer once per
        // overload, so key by name and keep the most-derived non-indexer declaration — the member a
        // caller reaches through T.
        var properties = type
            .GetProperties(BindingFlags.Public | BindingFlags.Instance)
            .Where(p => p.GetIndexParameters().Length == 0)
            .GroupBy(p => p.Name, StringComparer.Ordinal)
            .ToDictionary
            (
                g => g.Key,
                // Stryker disable once Linq : a GroupBy group always has at least one element, so First and FirstOrDefault return the same property
                g => g.OrderByDescending(p => InheritanceDepth(p.DeclaringType)).First(),
                StringComparer.Ordinal
            );

        var map = new DefaultClassMap<T>();

        foreach (var col in columnMaps)
        {
            if (!properties.TryGetValue(col.PropertyName, out var prop))
            {
                throw new ArgumentException
                (
                    $"Property '{col.PropertyName}' was not found on type '{type.FullName}'.",
                    nameof(columnMaps)
                );
            }

            // Stryker disable once NullCoalescing : a property always has a DeclaringType, and mapping an inherited property through the reflected type T binds the same member, so no test can tell the two apart
            var memberMap = map.Map(prop.DeclaringType ?? prop.ReflectedType!, prop);
            ApplyColumnSettings(memberMap, col.Index, col.Name, col.Optional, col.Format, col.Default);
        }

        return map;
    }



    // Applies the column settings shared by CsvColumnMap and [CsvColumn]. Index takes precedence over
    // Name (per both types' docs): apply only one binding path so CsvHelper never sees an ambiguous
    // configuration.
    private static void ApplyColumnSettings
    (
        MemberMap memberMap,
        int index,
        string? name,
        bool optional,
        string? format,
        string? defaultValue
    )
    {
        if (index >= 0)
        {
            memberMap.Index(index);
        }
        else if (name is not null && name.Length > 0)
        {
            memberMap.Name(name);
        }

        if (optional)
        {
            memberMap.Optional();
        }

        if (format is not null && format.Length > 0)
        {
            memberMap.TypeConverterOption.Format(format);
        }

        if (defaultValue is not null)
        {
            // MemberMap.Default(object) requires the value's type to match the member's, so it rejects a
            // string default on any other type. Set the data directly instead: the engine then converts the
            // text with the member's type converter (honouring Format and the culture) when the column is
            // missing or empty, as CsvColumnAttribute.Default documents (#946).
            memberMap.Data.Default = defaultValue;
            memberMap.Data.IsDefaultSet = true;
        }
    }



    private static void ValidateNoDuplicates(IReadOnlyList<CsvColumnMap> columnMaps)
    {
        var duplicate = FindDuplicateColumn(columnMaps);

        if (duplicate is not null)
        {
            throw new ArgumentException(duplicate, nameof(columnMaps));
        }
    }



    // Returns a message naming the first property, index or name that is mapped twice, or null when
    // there is none. Shared by the runtime ColumnMaps path (ValidateNoDuplicates, which throws
    // ArgumentException) and the CsvSchema constructor (which throws InvalidOperationException from
    // Build() / For<T>(), so a bad schema fails where it is made, not at the first read; #562).
    internal static string? FindDuplicateColumn(IReadOnlyList<CsvColumnMap> columnMaps)
    {
        var seenProperties = new HashSet<string>(StringComparer.Ordinal);
        var seenIndices = new Dictionary<int, string>();
        var seenNames = new Dictionary<string, string>(StringComparer.Ordinal);

        foreach (var col in columnMaps)
        {
            if (!seenProperties.Add(col.PropertyName))
            {
                return $"Duplicate column map for property '{col.PropertyName}'.";
            }

            if (col.Index >= 0 && seenIndices.TryGetValue(col.Index, out var firstProperty))
            {
                return $"Duplicate column index {col.Index} on property '{col.PropertyName}' (already bound by '{firstProperty}').";
            }

            if (col.Index >= 0)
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



    // The attribute path's counterpart of ValidateNoDuplicates: two [CsvColumn] properties bound to the
    // same index (or, when header-bound, the same name) would silently read the same field.
    private static void ValidateNoDuplicateAttributes(Type type, PropertyInfo[] properties)
    {
        var seenIndices = new Dictionary<int, string>();
        var seenNames = new Dictionary<string, string>(StringComparer.Ordinal);

        foreach (var prop in properties)
        {
            if (Attribute.IsDefined(prop, typeof(CsvIgnoreAttribute), inherit: true))
            {
                continue;
            }

            var col = prop.GetCustomAttribute<CsvColumnAttribute>(inherit: true);
            if (col is null)
            {
                continue;
            }

            if (col.Index >= 0)
            {
                if (seenIndices.TryGetValue(col.Index, out var first))
                {
                    throw new InvalidOperationException
                    (
                        $"Duplicate [CsvColumn] index {col.Index} on property '{prop.Name}' of type '{type.FullName}' (already bound by '{first}')."
                    );
                }

                seenIndices.Add(col.Index, prop.Name);
            }
            else if (col.Name is { Length: > 0 } name)
            {
                if (seenNames.TryGetValue(name, out var first))
                {
                    throw new InvalidOperationException
                    (
                        $"Duplicate [CsvColumn] name '{name}' on property '{prop.Name}' of type '{type.FullName}' (already bound by '{first}')."
                    );
                }

                seenNames.Add(name, prop.Name);
            }
        }
    }



    // CsvHelper's ClassMapCollection.Add fills in member-map defaults (a TypeConverter when none is set,
    // the member name when Names is empty) every time a map is registered. A cached map is shared by
    // every run, so register it once into a private context before publishing it: later registrations
    // then find every default already set and write nothing to the shared instance.
    private static TMap ApplyRegistrationDefaults<TMap>(TMap map)
        where TMap : ClassMap
    {
        new CsvHelper.CsvContext(new CsvConfiguration(System.Globalization.CultureInfo.InvariantCulture)).RegisterClassMap(map);
        return map;
    }



    internal static int InheritanceDepth(Type? type)
    {
        var depth = 0;
        for (var current = type; current is not null; current = current.BaseType)
        {
            depth++;
        }

        return depth;
    }



    // Stable across reflected types. A string rather than a tuple: net462 has no ValueTuple.
    private static string MemberKey(MemberInfo member) => member.DeclaringType + "." + member.Name;



    private static void ApplyAttributes
    (
        ClassMap map,
        IReadOnlyDictionary<string, MemberMap> memberMapsByMember,
        PropertyInfo prop
    )
    {
        var key = MemberKey(prop);

        // Attribute.IsDefined walks overridden properties; PropertyInfo.IsDefined ignores 'inherit'.
        if (Attribute.IsDefined(prop, typeof(CsvIgnoreAttribute), inherit: true))
        {
            if (memberMapsByMember.TryGetValue(key, out var existing))
            {
                existing.Ignore();
            }
            return;
        }

        var col = prop.GetCustomAttribute<CsvColumnAttribute>(inherit: true);
        if (col is null)
        {
            return;
        }

        // Stryker disable once NullCoalescing : a PropertyInfo from Type.GetProperties always has a DeclaringType, so the ReflectedType fallback is never taken
        var memberMap = memberMapsByMember.TryGetValue(key, out var existingMap)
            ? existingMap
            : map.Map(prop.DeclaringType ?? prop.ReflectedType!, prop);

        ApplyColumnSettings(memberMap, col.Index, col.Name, col.Optional, col.Format, col.Default);
    }
}
