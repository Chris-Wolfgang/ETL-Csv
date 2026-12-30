using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;
using CsvHelper;
using CsvHelper.Configuration;
using Wolfgang.Etl.Csv.Binding;

namespace Wolfgang.Etl.Csv.Tests.Unit.Legacy;

/// <summary>
/// The CsvHelper class maps the library bound records through before its own binder (#931), kept here
/// as the CsvHelper side of the parity suites: it projects a library <see cref="CsvRecordBinding"/>
/// onto a CsvHelper <see cref="ClassMap{T}"/> exactly as the library's CsvClassMapFactory did, with the
/// same caching, and registers the maps a run used.
/// </summary>
internal static class LegacyClassMaps
{
    // A null entry means the type has no Wolfgang.Etl.Csv attributes, so CsvHelper auto-maps it.
    private static readonly ConcurrentDictionary<Type, ClassMap?> Cache = new();

    // Keyed weakly by the binding, which CsvRecordBindings caches per ColumnMaps list instance.
    private static readonly ConditionalWeakTable<CsvRecordBinding, ClassMap> RuntimeMapCache = new();



    /// <summary>
    /// Registers the base record map and, for a polymorphic file, one map per concrete type, as the
    /// library's CsvRecordMaps did.
    /// </summary>
    /// <typeparam name="TRecord">The base record type.</typeparam>
    /// <param name="context">The engine context to register the maps on.</param>
    /// <param name="columns">The explicit column mapping, or <see langword="null"/>.</param>
    /// <param name="discriminator">The discriminator, when records have different concrete types.</param>
    public static void Register<TRecord>
    (
        CsvContext context,
        IReadOnlyList<CsvColumnMap>? columns,
        CsvDiscriminator<TRecord>? discriminator
    )
        where TRecord : notnull
    {
        ClassMap? baseMap = columns is not null
            ? BuildFromColumnMaps<TRecord>(columns)
            : GetMap<TRecord>();

        if (baseMap is not null)
        {
            context.RegisterClassMap(baseMap);
        }

        if (discriminator is null)
        {
            return;
        }

        var perTypeColumnMaps = discriminator.PerTypeColumnMaps;

        foreach (var type in discriminator.GetBindings().Select(pair => pair.Key))
        {
            var typeColumns = perTypeColumnMaps is not null && perTypeColumnMaps.TryGetValue(type, out var maps)
                ? maps
                : null;

            var map = typeColumns is { Count: > 0 }
                ? Invoke(nameof(BuildFromColumnMaps), type, typeColumns)
                : Invoke(nameof(GetMap), type);

            if (map is not null)
            {
                context.RegisterClassMap(map);
            }
        }
    }



    /// <summary>
    /// Returns the map given by <typeparamref name="T"/>'s attributes, or <see langword="null"/> when it
    /// has none.
    /// </summary>
    /// <typeparam name="T">The record type.</typeparam>
    /// <returns>The cached map, or <see langword="null"/>.</returns>
    public static ClassMap<T>? GetMap<T>() =>
        (ClassMap<T>?)Cache.GetOrAdd(typeof(T), static _ => BuildMap<T>());



    /// <summary>
    /// Returns the map given by <paramref name="columnMaps"/>, cached with its binding.
    /// </summary>
    /// <typeparam name="T">The record type.</typeparam>
    /// <param name="columnMaps">The column maps.</param>
    /// <returns>The cached map.</returns>
    public static ClassMap<T> BuildFromColumnMaps<T>(IReadOnlyList<CsvColumnMap> columnMaps)
    {
        var binding = CsvRecordBindings.FromColumnMaps(typeof(T), columnMaps);

        return (ClassMap<T>)RuntimeMapCache.GetValue
        (
            binding,
            static b => ApplyRegistrationDefaults(Project(new DefaultClassMap<T>(), b))
        );
    }



    // Closes GetMap<T> or BuildFromColumnMaps<T> over a discriminator's runtime type.
    private static ClassMap? Invoke(string name, Type type, params object[] arguments)
    {
        var method = typeof(LegacyClassMaps)
            .GetMethods(BindingFlags.Public | BindingFlags.Static)
            .Single(m => string.Equals(m.Name, name, StringComparison.Ordinal))
            .MakeGenericMethod(type);

        return (ClassMap?)method.Invoke(null, arguments);
    }



    private static ClassMap<T>? BuildMap<T>()
    {
        var binding = CsvRecordBindings.FromAttributes(typeof(T));

        if (binding is null)
        {
            return null;
        }

        // The binding's convention layout is CsvHelper's auto-map, so start from it and lay the configured
        // members over it.
        var map = new DefaultClassMap<T>();
        map.AutoMap(CultureInfo.CurrentCulture);

        return ApplyRegistrationDefaults(Project(map, binding));
    }



    // Lays the binding's configured members over map, in the order they were configured, so each member
    // a map adds takes the same next-free index the binding gave it.
    private static TMap Project<TMap>(TMap map, CsvRecordBinding binding)
        where TMap : ClassMap
    {
        var memberMaps = map.MemberMaps.ToDictionary(mm => MemberKey(mm.Data.Member!));

        foreach (var member in binding.Configured)
        {
            var property = member.Property;

            var memberMap = memberMaps.TryGetValue(MemberKey(property), out var existing)
                ? existing
                : map.Map(property.DeclaringType!, property);

            ApplySettings(memberMap, member);
        }

        return map;
    }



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
            // MemberMap.Default(object) rejects a string default on a member of another type; CsvHelper
            // converts the text with the member's converter when the data is set directly (#946).
            memberMap.Data.Default = defaultValue;
            memberMap.Data.IsDefaultSet = true;
        }
    }



    // ClassMapCollection.Add fills in member-map defaults every time a map is registered. A cached map is
    // shared by every run, so it is registered once into a private context before it is published.
    private static TMap ApplyRegistrationDefaults<TMap>(TMap map)
        where TMap : ClassMap
    {
        new CsvContext(new CsvConfiguration(CultureInfo.InvariantCulture)).RegisterClassMap(map);
        return map;
    }



    // Stable across reflected types. A string rather than a tuple: net462 has no ValueTuple.
    private static string MemberKey(MemberInfo member) => member.DeclaringType + "." + member.Name;
}
