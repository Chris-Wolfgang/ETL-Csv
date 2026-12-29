using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using CsvHelper;
using CsvHelper.Configuration;
using Wolfgang.Etl.Csv.Binding;

// ReSharper disable once CheckNamespace -- the public surface is one flat namespace; Mapping/ is organisational
namespace Wolfgang.Etl.Csv;

/// <summary>
/// Describes how a single CSV file mixes multiple record shapes, keyed by a discriminator column, so a
/// <see cref="CsvExtractor{TRecord}"/> binds each row to the right concrete type and a
/// <see cref="CsvLoader{TRecord}"/> writes each record with its concrete type's own column mapping. The
/// loader does not emit the discriminator value itself: only the columns the concrete type maps are written,
/// so a file that round-trips needs the discriminator column mapped as a property of each concrete type.
/// Build one with
/// <see cref="CsvDiscriminatorBuilder{TBase}"/> — that path is trim/AOT-safe. Constructing it directly
/// from a <see cref="Mapping"/> dictionary is supported but reflects over the mapped types at run time.
/// </summary>
/// <typeparam name="TBase">The common base type / interface the concrete row types derive from.</typeparam>
public sealed class CsvDiscriminator<TBase>
    where TBase : notnull
{
    private Dictionary<string, Type>? _typeByValue;
    private Dictionary<Type, string>? _valueByType;


    /// <summary>The 0-based index of the discriminator column. Ignored when <see cref="ColumnName"/> is set.</summary>
    public int ColumnIndex { get; init; }


    /// <summary>The header name of the discriminator column. When set, it takes precedence over <see cref="ColumnIndex"/>.</summary>
    public string? ColumnName { get; init; }


    /// <summary>Maps each discriminator value to the concrete record type. Every value type must derive from / implement <typeparamref name="TBase"/>; when the dictionary is set directly (not through <see cref="CsvDiscriminatorBuilder{TBase}"/>), a type that does not is reported as an <see cref="InvalidOperationException"/> at the start of the first extract or load, not at initialization.</summary>
    public IReadOnlyDictionary<string, Type> Mapping { get; init; } = new Dictionary<string, Type>();


    /// <summary>How to handle a discriminator value (read) or record type (write) that isn't in <see cref="Mapping"/>. Defaults to <see cref="CsvDiscriminatorAction.Throw"/>.</summary>
    public CsvDiscriminatorAction UnknownDiscriminator { get; init; } = CsvDiscriminatorAction.Throw;


    /// <summary>Optional per-type runtime column maps, applied instead of the concrete type's attributes.</summary>
    public IReadOnlyDictionary<Type, IReadOnlyList<CsvColumnMap>>? PerTypeColumnMaps
    {
        get => _perTypeColumnMaps;
        init => _perTypeColumnMaps = FrozenColumnMaps.Freeze(value);
    }



    private IReadOnlyDictionary<Type, IReadOnlyList<CsvColumnMap>>? _perTypeColumnMaps;


    /// <summary>The comparer used to match discriminator values. Defaults to <see cref="StringComparer.OrdinalIgnoreCase"/>.</summary>
    public StringComparer Comparer { get; init; } = StringComparer.OrdinalIgnoreCase;


    // Per-type layouts built AOT-safely by the builder, one per mapped type in mapping order; the layout is
    // null for a type with no attributes or column maps (it binds by convention). Null for the direct
    // init-form, in which case GetBindings builds them reflectively.
    internal IReadOnlyList<KeyValuePair<Type, CsvRecordBinding?>>? PrebuiltBindings { get; init; }


    // Per-type CsvHelper ClassMaps built AOT-safely by the builder. Null for the direct init-form,
    // in which case RegisterClassMaps builds them reflectively.
    internal IReadOnlyList<ClassMap>? PrebuiltClassMaps { get; init; }


    // Per-type write delegates captured AOT-safely by the builder (CsvWriter.WriteRecord<T> rooted at a
    // compile-time T). Null for the direct init-form, where the loader falls back to reflective dispatch.
    internal IReadOnlyDictionary<Type, Action<CsvWriter, object>>? PrebuiltWriters { get; init; }


    internal bool TryResolveType(string value, out Type type)
    {
        _typeByValue ??= BuildTypeByValue();
        return _typeByValue.TryGetValue(value, out type!);
    }


    // A builder-captured writer for the runtime type, if any. The direct-init form has none and the
    // loader falls back to reflective WriteRecord dispatch.
    internal bool TryGetWriter(Type type, out Action<CsvWriter, object> writer)
    {
        if (PrebuiltWriters is not null)
        {
            return PrebuiltWriters.TryGetValue(type, out writer!);
        }

        writer = null!;
        return false;
    }


    internal bool TryResolveValue(Type type, out string value)
    {
        _valueByType ??= BuildValueByType();
        return _valueByType.TryGetValue(type, out value!);
    }


    [UnconditionalSuppressMessage("Trimming", "IL2026", Justification = "Builder path pre-builds maps AOT-safely; the reflective fallback is only reached from the [RequiresUnreferencedCode] direct init-form.")]
    [UnconditionalSuppressMessage("AOT", "IL3050", Justification = "Builder path pre-builds maps AOT-safely; the reflective fallback is only reached from the [RequiresUnreferencedCode] direct init-form.")]
    internal void RegisterClassMaps(CsvContext context)
    {
        if (PrebuiltClassMaps is not null)
        {
            foreach (var map in PrebuiltClassMaps)
            {
                context.RegisterClassMap(map);
            }

            // Stryker disable once Statement : the reflective fallback builds the same maps from the same Mapping and PerTypeColumnMaps, and registering a map for a type again replaces the equivalent one
            return;
        }

        RegisterReflectiveClassMaps(context);
    }


    // Each mapped type with its layout (null when it binds by convention), in mapping order.
    [UnconditionalSuppressMessage("Trimming", "IL2026", Justification = "Builder path pre-builds layouts AOT-safely; the reflective fallback is only reached from the [RequiresUnreferencedCode] direct init-form.")]
    internal IReadOnlyList<KeyValuePair<Type, CsvRecordBinding?>> GetBindings() =>
        PrebuiltBindings ?? BuildReflectiveBindings();


    // The direct init-form counterpart of the builder's layouts; see RegisterReflectiveClassMaps.
    [RequiresUnreferencedCode("Reflects over the runtime type's public properties to build its layout. Prefer CsvDiscriminatorBuilder for a trim/AOT-safe path.")]
    [UnconditionalSuppressMessage("Trimming", "IL2067", Justification = "The direct init-form's Mapping values cannot carry [DynamicallyAccessedMembers]; this path is [RequiresUnreferencedCode].")]
    private List<KeyValuePair<Type, CsvRecordBinding?>> BuildReflectiveBindings()
    {
        var bindings = new List<KeyValuePair<Type, CsvRecordBinding?>>();

        foreach (var type in Mapping.Values.Distinct())
        {
            // The builder path guarantees this via a generic constraint; the direct-init Mapping does not,
            // so validate here for a clear failure instead of a later InvalidCastException while reading.
            if (!typeof(TBase).IsAssignableFrom(type))
            {
                throw new InvalidOperationException
                (
                    $"Mapped type '{type}' is not assignable to the discriminator base type '{typeof(TBase)}'."
                );
            }

            var columns = PerTypeColumnMaps is not null && PerTypeColumnMaps.TryGetValue(type, out var maps)
                ? maps
                : null;

            CsvRecordBinding? binding;
            try
            {
                binding = columns is { Count: > 0 }
                    ? CsvRecordBindings.FromColumnMaps(type, columns)
                    : CsvRecordBindings.FromAttributes(type);
            }
            catch (Exception ex)
            {
                // This path used to reach the layout through a reflective generic call, which wrapped a
                // rejected layout in TargetInvocationException; callers see the same exception as before.
                throw new System.Reflection.TargetInvocationException(ex);
            }

            bindings.Add(new KeyValuePair<Type, CsvRecordBinding?>(type, binding));
        }

        return bindings;
    }


    // The direct init-form path: Mapping is an IReadOnlyDictionary<string, Type> whose values cannot carry
    // [DynamicallyAccessedMembers], so the trimmer cannot see which properties each mapped type needs and
    // CsvClassMapFactory closes its generic map builders over them with MakeGenericMethod. This is the
    // documented reflection path, so it carries the same requirements as the factory bridges it calls;
    // RegisterClassMaps is the seam where the builder path (pre-built maps) and this path meet.
    [RequiresUnreferencedCode("Reflects over the runtime type's public properties to build a CsvHelper ClassMap. Prefer CsvDiscriminatorBuilder for a trim/AOT-safe path.")]
    [RequiresDynamicCode("Reflects over the runtime type's public properties to build a CsvHelper ClassMap. Prefer CsvDiscriminatorBuilder for a trim/AOT-safe path.")]
    private void RegisterReflectiveClassMaps(CsvContext context)
    {
        foreach (var type in Mapping.Values.Distinct())
        {
            // The builder path guarantees this via a generic constraint; the direct-init Mapping does not,
            // so validate here for a clear failure instead of a later InvalidCastException while reading.
            if (!typeof(TBase).IsAssignableFrom(type))
            {
                throw new InvalidOperationException
                (
                    $"Mapped type '{type}' is not assignable to the discriminator base type '{typeof(TBase)}'."
                );
            }

            var columns = PerTypeColumnMaps is not null && PerTypeColumnMaps.TryGetValue(type, out var maps)
                ? maps
                : null;

            var map = columns is { Count: > 0 }
                ? CsvClassMapFactory.BuildFromColumnMaps(type, columns)
                : CsvClassMapFactory.GetMap(type);

            if (map is not null)
            {
                context.RegisterClassMap(map);
            }
        }
    }


    private Dictionary<string, Type> BuildTypeByValue()
    {
        var lookup = new Dictionary<string, Type>(Comparer);
        foreach (var pair in Mapping)
        {
            // Mapping may use a different comparer than Comparer, so two of its keys can collide here.
            // Reject that like CsvDiscriminatorBuilder.Build does instead of letting the last one win.
            if (lookup.ContainsKey(pair.Key))
            {
                throw new InvalidOperationException($"Discriminator value '{pair.Key}' is mapped more than once under the configured Comparer.");
            }

            lookup.Add(pair.Key, pair.Value);
        }

        return lookup;
    }


    private Dictionary<Type, string> BuildValueByType()
    {
        var lookup = new Dictionary<Type, string>();
        foreach (var pair in Mapping)
        {
            // A type mapped to two values would make the loader's type -> value lookup depend on
            // dictionary order; reject it like CsvDiscriminatorBuilder.Build does.
            if (lookup.ContainsKey(pair.Value))
            {
                throw new InvalidOperationException($"Type '{pair.Value}' is mapped to more than one discriminator value.");
            }

            lookup.Add(pair.Value, pair.Key);
        }

        return lookup;
    }
}
