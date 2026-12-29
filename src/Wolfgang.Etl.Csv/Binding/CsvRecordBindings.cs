using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Runtime.CompilerServices;

namespace Wolfgang.Etl.Csv.Binding;

/// <summary>
/// Builds and caches the <see cref="CsvRecordBinding"/> of each record type (#931), and holds the
/// checks a layout must pass: no empty or duplicated column maps, and no two
/// <see cref="CsvColumnAttribute"/>s on the same column.
/// </summary>
/// <remarks>
/// An attribute layout is cached per type: the first lookup pays the reflection cost and later ones
/// return the same binding. A column-map layout is cached per list instance and type, held weakly (the
/// entry dies with the list) and revalidated against a snapshot of the list's contents, so a list that
/// is repopulated for a different layout is rebuilt rather than served a stale binding.
/// </remarks>
internal static class CsvRecordBindings
{
    // The value is nullable on purpose: null means "this type has no Wolfgang.Etl.Csv attributes, so the
    // convention applies". Caching the negative result avoids re-reflecting on every run.
    private static readonly ConcurrentDictionary<Type, CsvRecordBinding?> AttributeCache = new();

    private static readonly ConditionalWeakTable<IReadOnlyList<CsvColumnMap>, ConcurrentDictionary<Type, Entry>> ColumnMapCache = new();



    /// <summary>
    /// Returns the layout given by <paramref name="type"/>'s <see cref="CsvColumnAttribute"/> and
    /// <see cref="CsvIgnoreAttribute"/> attributes, or <see langword="null"/> when it has neither.
    /// </summary>
    /// <param name="type">The record type.</param>
    /// <returns>The cached layout, or <see langword="null"/>.</returns>
    /// <exception cref="InvalidOperationException">Two properties bind the same index or, when bound by name, the same column name.</exception>
    [RequiresUnreferencedCode("Reflects over the public properties of the record type and of the types of its properties.")]
    public static CsvRecordBinding? FromAttributes([DynamicallyAccessedMembers(DynamicallyAccessedMemberTypes.PublicProperties)] Type type)
    {
        // Stryker disable once Block : without the fast path GetOrAdd still hands back the cached binding; the lookup only saves building one to throw away
        if (AttributeCache.TryGetValue(type, out var cached))
        {
            return cached;
        }

        // Two threads racing for the same type may both build; GetOrAdd publishes one of the results, so
        // every caller sees the same binding.
        return AttributeCache.GetOrAdd(type, CsvBindingBuilder.FromAttributes(type));
    }



    /// <summary>
    /// Returns the layout of <paramref name="type"/> given by <paramref name="columnMaps"/>.
    /// </summary>
    /// <param name="type">The record type.</param>
    /// <param name="columnMaps">Runtime column descriptors. Must be non-empty.</param>
    /// <returns>The cached layout.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="columnMaps"/> is <see langword="null"/>.</exception>
    /// <exception cref="ArgumentException">
    /// <paramref name="columnMaps"/> is empty, two descriptors name the same property, the same
    /// non-negative index or the same column name, or a descriptor names a property that does not exist
    /// on <paramref name="type"/>.
    /// </exception>
    [RequiresUnreferencedCode("Reflects over the public properties of the record type.")]
    public static CsvRecordBinding FromColumnMaps
    (
        [DynamicallyAccessedMembers(DynamicallyAccessedMemberTypes.PublicProperties)] Type type,
        IReadOnlyList<CsvColumnMap> columnMaps
    )
    {
        Validate(columnMaps);

        var byType = ColumnMapCache.GetValue(columnMaps, static _ => new ConcurrentDictionary<Type, Entry>());
        var current = columnMaps.ToArray();

        if (byType.TryGetValue(type, out var cached) && cached.Snapshot.SequenceEqual(current))
        {
            return cached.Binding;
        }

        var built = CsvBindingBuilder.FromColumnMaps(type, columnMaps);
        byType[type] = new Entry(current, built);
        return built;
    }



    /// <summary>
    /// Returns the layout of <paramref name="type"/> given by <paramref name="columnMaps"/> when there are
    /// any, else by its attributes; <see langword="null"/> when it has neither (it binds by convention).
    /// </summary>
    /// <param name="type">The record type.</param>
    /// <param name="columnMaps">The column maps, or <see langword="null"/>.</param>
    /// <returns>The cached layout, or <see langword="null"/>.</returns>
    [RequiresUnreferencedCode("Reflects over the public properties of the record type.")]
    public static CsvRecordBinding? For
    (
        [DynamicallyAccessedMembers(DynamicallyAccessedMemberTypes.PublicProperties)] Type type,
        IReadOnlyList<CsvColumnMap>? columnMaps
    ) =>
        columnMaps is not null
            ? FromColumnMaps(type, columnMaps)
            : FromAttributes(type);



    /// <summary>
    /// Returns whether a layout the run may use binds a collection-typed member or constructor parameter:
    /// the record shapes that were bound through the parser's own class maps until the library's binder
    /// read and wrote collections. No run consults it any more; it goes with that fallback.
    /// </summary>
    /// <param name="recordType">The record type.</param>
    /// <param name="recordBinding">Its layout, or <see langword="null"/> when it binds by convention.</param>
    /// <param name="typeBindings">The discriminator types and their layouts.</param>
    /// <param name="hasHeaderRecord">Whether the file has a header record.</param>
    /// <returns><see langword="true"/> when a layout binds a collection.</returns>
    [RequiresUnreferencedCode("Reflects over the public properties and constructors of the record types.")]
    public static bool NeedsParserBinding
    (
        Type recordType,
        CsvRecordBinding? recordBinding,
        IReadOnlyList<KeyValuePair<Type, CsvRecordBinding?>> typeBindings,
        bool hasHeaderRecord
    )
    {
        if (BindsCollection(recordType, recordBinding, hasHeaderRecord))
        {
            return true;
        }

        // A discriminator type without a layout of its own binds by its convention or through a registered
        // base type's layout, and every registered layout is checked here.
        return typeBindings.Any(pair => BindsCollection(pair.Key, pair.Value, hasHeaderRecord));
    }



    /// <summary>
    /// Returns whether records of <paramref name="type"/> are written as dictionaries or dynamic objects
    /// (by their own keys) rather than through a layout.
    /// </summary>
    /// <param name="type">The record type.</param>
    /// <returns><see langword="true"/> when the type is a dictionary of objects or a dynamic object.</returns>
    public static bool IsDynamic(Type type) =>
        typeof(IDictionary<string, object>).IsAssignableFrom(type)
        || typeof(System.Dynamic.IDynamicMetaObjectProvider).IsAssignableFrom(type);



    /// <summary>
    /// Throws when <paramref name="columnMaps"/> is <see langword="null"/>, empty, or maps a property,
    /// index or column name twice.
    /// </summary>
    /// <param name="columnMaps">The column maps.</param>
    /// <exception cref="ArgumentNullException"><paramref name="columnMaps"/> is <see langword="null"/>.</exception>
    /// <exception cref="ArgumentException"><paramref name="columnMaps"/> is empty or has a duplicate.</exception>
    public static void Validate(IReadOnlyList<CsvColumnMap> columnMaps)
    {
        if (columnMaps is null)
        {
            throw new ArgumentNullException(nameof(columnMaps));
        }

        if (columnMaps.Count == 0)
        {
            throw new ArgumentException("columnMaps must contain at least one entry.", nameof(columnMaps));
        }

        var duplicate = CsvBindingBuilder.FindDuplicateColumn(columnMaps);

        if (duplicate is not null)
        {
            throw new ArgumentException(duplicate, nameof(columnMaps));
        }
    }



    [RequiresUnreferencedCode("Reflects over the public properties and constructors of the record type.")]
    private static bool BindsCollection(Type type, CsvRecordBinding? binding, bool hasHeaderRecord)
    {
        if (binding is null)
        {
            try
            {
                binding = CsvBindingBuilder.Convention(type, hasHeaderRecord);
            }
#pragma warning disable CA1031 // a type the convention rejects fails the same way when the run binds it
            catch (Exception)
#pragma warning restore CA1031
            {
                return false;
            }
        }

        return BindsCollection(binding);
    }



    // Stryker disable once Logical : a constructor parameter with a reference or constructor binding never has a collection type, so splitting its first condition differently gives the same result
    private static bool BindsCollection(CsvRecordBinding binding) =>
        binding.Members.Any(m => CsvConverterKinds.Of(m.Type) == CsvConverterKind.Collection)
        || binding.References.Any(r => BindsCollection(r.Binding))
        || binding.Parameters.Any
        (
            p => (p.ReferenceBinding is null && p.ConstructorBinding is null && CsvConverterKinds.Of(p.Parameter.ParameterType) == CsvConverterKind.Collection)
              || (p.ReferenceBinding is not null && BindsCollection(p.ReferenceBinding))
              || (p.ConstructorBinding is not null && BindsCollection(p.ConstructorBinding))
        );



    private sealed class Entry
    {
        public Entry(CsvColumnMap[] snapshot, CsvRecordBinding binding)
        {
            Snapshot = snapshot;
            Binding = binding;
        }



        public CsvColumnMap[] Snapshot { get; }



        public CsvRecordBinding Binding { get; }
    }
}
