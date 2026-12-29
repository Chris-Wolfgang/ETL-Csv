using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;
using CsvHelper.Configuration;
using Wolfgang.Etl.Csv.Binding;

namespace Wolfgang.Etl.Csv;

/// <summary>
/// Projects a library-owned <see cref="CsvRecordBinding"/> (#931) onto a CsvHelper
/// <see cref="ClassMap{T}"/>, and caches the result.
/// </summary>
/// <remarks>
/// Every decision about a layout (which properties are columns, their names, indexes and settings, and
/// the duplicate and missing-property checks) is made by <see cref="CsvRecordBindings"/>; this class only
/// turns the result into the class map CsvHelper reads and writes through. Caching is per
/// <see cref="Type"/> for attribute layouts, and per list instance and type for column-map layouts.
/// </remarks>
internal static class CsvClassMapFactory
{
    // The value type is intentionally nullable: a null entry means "this type has no Wolfgang.Etl.Csv
    // attributes, defer to the parser's default conventions". Caching the negative result avoids
    // re-reflecting on every extraction.
    private static readonly ConcurrentDictionary<Type, ClassMap?> Cache = new();

    // Keyed weakly by the binding, which CsvRecordBindings caches per ColumnMaps list instance and
    // rebuilds when the list's contents change: a cached class map lives exactly as long as its binding.
    private static readonly ConditionalWeakTable<CsvRecordBinding, ClassMap> RuntimeMapCache = new();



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
        var binding = CsvRecordBindings.FromAttributes(typeof(T));

        // No Wolfgang.Etl.Csv attributes: defer to the parser's default behaviour rather than
        // registering a map.
        if (binding is null)
        {
            return null;
        }

        // The binding's convention layout is CsvHelper's auto-map, so start from it: it also carries the
        // nested reference and constructor-parameter maps the convention binds. The configured members
        // are then laid over it.
        var map = new DefaultClassMap<T>();
        map.AutoMap(System.Globalization.CultureInfo.CurrentCulture);

        return ApplyRegistrationDefaults(Project(map, binding));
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
        var binding = CsvRecordBindings.FromColumnMaps(typeof(T), columnMaps);

        return (ClassMap<T>)RuntimeMapCache.GetValue
        (
            binding,
            static b => ApplyRegistrationDefaults(Project(new DefaultClassMap<T>(), b))
        );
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



    internal static int InheritanceDepth(Type? type) => CsvBindingBuilder.InheritanceDepth(type);



    // Lays the binding's configured members over map, in the order they were configured, so each member
    // a map adds takes the same next-free index the binding gave it.
    private static TMap Project<TMap>(TMap map, CsvRecordBinding binding)
        where TMap : ClassMap
    {
        // Index the map's members by declaring type + name once, so each member is an O(1) lookup. The
        // PropertyInfo the binding holds and the one CsvHelper holds differ in ReflectedType for inherited
        // properties, so they are not Equal. MemberMap.Data.Member is always set for auto-mapped entries.
        var memberMaps = map.MemberMaps.ToDictionary(mm => MemberKey(mm.Data.Member!));

        foreach (var member in binding.Configured)
        {
            var property = member.Property;

            // Stryker disable once NullCoalescing : a bound property always has a DeclaringType, so the ReflectedType fallback is never taken
            var memberMap = memberMaps.TryGetValue(MemberKey(property), out var existing)
                ? existing
                : map.Map(property.DeclaringType ?? property.ReflectedType!, property);

            ApplySettings(memberMap, member);
        }

        return map;
    }



    // Index takes precedence over Name (per CsvColumnMap's and CsvColumnAttribute's docs): the binding
    // sets only one of them, so CsvHelper never sees an ambiguous configuration.
    private static void ApplySettings(MemberMap memberMap, CsvMemberBinding member)
    {
        if (member.Ignore)
        {
            memberMap.Ignore();
        }

        if (member.IsIndexSet)
        {
            memberMap.Index(member.Index);
        }
        else if (member.ExplicitName is { } name)
        {
            memberMap.Name(name);
        }

        if (member.Optional)
        {
            memberMap.Optional();
        }

        if (member.Format is { } format)
        {
            memberMap.TypeConverterOption.Format(format);
        }

        if (member.Default is { } defaultValue)
        {
            // MemberMap.Default(object) requires the value's type to match the member's, so it rejects a
            // string default on any other type. Set the data directly instead: the engine then converts the
            // text with the member's type converter (honouring Format and the culture) when the column is
            // missing or empty, as CsvColumnAttribute.Default documents (#946).
            memberMap.Data.Default = defaultValue;
            memberMap.Data.IsDefaultSet = true;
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



    // Stable across reflected types. A string rather than a tuple: net462 has no ValueTuple.
    private static string MemberKey(MemberInfo member) => member.DeclaringType + "." + member.Name;
}
