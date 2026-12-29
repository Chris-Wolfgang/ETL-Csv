using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using CsvHelper;
using CsvHelper.Configuration;

namespace Wolfgang.Etl.Csv.Engine;

/// <summary>
/// Registers the record maps the extractor and loader bind through, on either side of the engine seam (#930).
/// </summary>
internal static class CsvRecordMaps
{
    /// <summary>
    /// Registers the base record map and, for a polymorphic file, one map per concrete type.
    /// </summary>
    /// <typeparam name="TRecord">The base record type.</typeparam>
    /// <param name="context">The engine context to register the maps on.</param>
    /// <param name="columns">
    /// The explicit column mapping, or <see langword="null"/> to map from <typeparamref name="TRecord"/>'s
    /// attributes (or by convention when it has none).
    /// </param>
    /// <param name="discriminator">The discriminator, when records have different concrete types.</param>
    // The requirement cannot move further out: the callers are reached from ExtractorBase / LoaderBase worker
    // overrides, unannotated base members where [RequiresUnreferencedCode] would be IL2046. It is surfaced
    // instead at every public CsvExtractor / CsvLoader constructor (and the EtlPipeline factory extensions).
    [UnconditionalSuppressMessage("Trimming", "IL2026", Justification = "Reached only through a CsvExtractor or CsvLoader instance, whose public constructors carry [RequiresUnreferencedCode]; TRecord is annotated with PublicProperties and CsvClassMapFactory reflects only public properties of TRecord.")]
    [UnconditionalSuppressMessage("AOT", "IL3050", Justification = "Reached only by the parity tests, which compare CsvHelper's class maps with the library's binder; no extract or load registers class maps.")]
    public static void Register<[DynamicallyAccessedMembers(DynamicallyAccessedMemberTypes.PublicProperties)] TRecord>
    (
        CsvContext context,
        IReadOnlyList<CsvColumnMap>? columns,
        CsvDiscriminator<TRecord>? discriminator
    )
        where TRecord : notnull
    {
        // Always register the base TRecord map. When a discriminator is set this backs
        // CsvDiscriminatorAction.YieldAsBase: a record read or written as TRecord then uses the intended
        // base mapping instead of CsvHelper's default conventions. The map is null for an attribute-less
        // type with no explicit columns, in which case CsvHelper auto-maps.
        ClassMap? baseMap = columns is not null
            ? CsvClassMapFactory.BuildFromColumnMaps<TRecord>(columns)
            : CsvClassMapFactory.GetMap<TRecord>();

        if (baseMap is not null)
        {
            context.RegisterClassMap(baseMap);
        }

        if (discriminator is not null)
        {
            RegisterDiscriminatorMaps(context, discriminator);
        }
    }



    // One class map per concrete type, built from the same layouts the library's binder registers: the
    // discriminator holds no CsvHelper maps (#931), so each type's map is closed over its runtime type with
    // MakeGenericMethod. GetBindings validates the mapped types and yields them in mapping order.
    [RequiresUnreferencedCode("Reflects over each mapped type's public properties to build a CsvHelper ClassMap.")]
    [RequiresDynamicCode("Closes CsvClassMapFactory's generic map builders over each mapped type with MakeGenericMethod.")]
    private static void RegisterDiscriminatorMaps<TRecord>(CsvContext context, CsvDiscriminator<TRecord> discriminator)
        where TRecord : notnull
    {
        var perTypeColumnMaps = discriminator.PerTypeColumnMaps;

        foreach (var type in discriminator.GetBindings().Select(pair => pair.Key))
        {
            var columns = perTypeColumnMaps is not null && perTypeColumnMaps.TryGetValue(type, out var maps)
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
}
