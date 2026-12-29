using System;
using System.Collections.Concurrent;
using System.Diagnostics.CodeAnalysis;
using System.Reflection;
using CsvHelper;

namespace Wolfgang.Etl.Csv.Engine;

/// <summary>
/// Closes <see cref="CsvWriter.WriteRecord{T}(T)"/> over a record's runtime type for
/// <see cref="CsvHelperRecordWriter{TRecord}"/> (#930). The cache lives in this non-generic class so
/// every loader shares one open method and one closed method per runtime type, whatever its
/// <c>TRecord</c>.
/// </summary>
internal static class CsvWriterRuntimeTypeDispatch
{
    private static readonly MethodInfo WriteRecordMethod =
        typeof(CsvWriter).GetMethod(nameof(CsvWriter.WriteRecord))!;

    private static readonly ConcurrentDictionary<Type, MethodInfo> WriteRecordByType = new();



    /// <summary>
    /// Gets <see cref="CsvWriter.WriteRecord{T}(T)"/> closed over <paramref name="type"/>, building it
    /// once per type.
    /// </summary>
    /// <param name="type">The record's runtime type.</param>
    /// <returns>The closed generic method.</returns>
    [RequiresUnreferencedCode("CsvLoader uses CsvHelper, which reflects over TRecord's members beyond what DynamicallyAccessedMembers can express (type converter constructors, non-public getters in some flows). The library is not trim/NativeAOT safe.")]
    [RequiresDynamicCode("CsvLoader uses CsvHelper, which reflects over TRecord's members beyond what DynamicallyAccessedMembers can express (type converter constructors, non-public getters in some flows). The library is not trim/NativeAOT safe.")]
    internal static MethodInfo WriteRecordFor(Type type) =>
        WriteRecordByType.GetOrAdd(type, static t => WriteRecordMethod.MakeGenericMethod(t));
}
