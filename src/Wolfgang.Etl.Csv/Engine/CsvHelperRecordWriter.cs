using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.IO;
using System.Reflection;
using System.Runtime.ExceptionServices;
using System.Threading.Tasks;
using CsvHelper;
using CsvHelper.Configuration;

namespace Wolfgang.Etl.Csv.Engine;

/// <summary>
/// The CsvHelper implementation of <see cref="ICsvRecordWriter{TRecord}"/> (#930): the only place on the
/// write side that names a CsvHelper type. It builds the engine configuration from
/// <see cref="CsvWriteSettings"/>, registers the record maps, dispatches a polymorphic record to its
/// runtime type's mapping, and turns every <see cref="CsvHelperException"/> into the library's
/// <see cref="CsvDataException"/>.
/// </summary>
/// <typeparam name="TRecord">The base record type the loader writes.</typeparam>
internal sealed class CsvHelperRecordWriter<[DynamicallyAccessedMembers(DynamicallyAccessedMemberTypes.PublicProperties)] TRecord>
    : ICsvRecordWriter<TRecord>
    where TRecord : notnull
{
    // CsvWriter.WriteRecord<T> binds the map from the static T, so writing a mixed file requires
    // dispatching to the record's runtime type. Cache the open generic method once, and each closed
    // generic per runtime type so high-volume loads don't re-pay MakeGenericMethod per row.
    private static readonly MethodInfo WriteRecordMethod =
        typeof(CsvWriter).GetMethod(nameof(CsvWriter.WriteRecord))!;

    private static readonly ConcurrentDictionary<Type, MethodInfo> WriteRecordByType = new();

    private readonly CsvWriter _csvWriter;
    private readonly CsvDiscriminator<TRecord>? _discriminator;
    private readonly Func<int> _lineBeingWritten;



    /// <summary>
    /// Initializes a new instance of the <see cref="CsvHelperRecordWriter{TRecord}"/> class.
    /// </summary>
    /// <param name="writer">The destination.</param>
    /// <param name="settings">The dialect settings.</param>
    /// <param name="leaveOpen">Whether disposing this writer leaves <paramref name="writer"/> open.</param>
    /// <param name="columns">
    /// The explicit column mapping, or <see langword="null"/> to map from <typeparamref name="TRecord"/>'s
    /// attributes (or by convention when it has none).
    /// </param>
    /// <param name="discriminator">The discriminator, when records have different concrete types.</param>
    /// <param name="lineBeingWritten">Returns the physical line the row being written starts on, for error reports.</param>
    public CsvHelperRecordWriter
    (
        TextWriter writer,
        CsvWriteSettings settings,
        bool leaveOpen,
        IReadOnlyList<CsvColumnMap>? columns,
        CsvDiscriminator<TRecord>? discriminator,
        Func<int> lineBeingWritten
    )
    {
        _discriminator = discriminator;
        _lineBeingWritten = lineBeingWritten;
        _csvWriter = new CsvWriter(writer, BuildConfiguration(settings), leaveOpen);
        CsvRecordMaps.Register(_csvWriter.Context, columns, discriminator);
    }



    /// <inheritdoc />
    public void WriteHeader()
    {
        try
        {
            _csvWriter.WriteHeader<TRecord>();
        }
        catch (CsvHelperException ex)
        {
            throw Translate(ex);
        }
    }



    /// <inheritdoc />
    public void WriteRecord(TRecord record)
    {
        try
        {
            _csvWriter.WriteRecord(record);
        }
        catch (CsvHelperException ex)
        {
            throw Translate(ex);
        }
    }



    /// <inheritdoc />
    [UnconditionalSuppressMessage("Trimming", "IL2026", Justification = "Only reached for a direct-init CsvDiscriminator (no builder-captured writer); CsvLoader is already [RequiresUnreferencedCode].")]
    [UnconditionalSuppressMessage("AOT", "IL3050", Justification = "Only reached for a direct-init CsvDiscriminator; the builder path uses a statically-rooted write delegate and does not hit MakeGenericMethod.")]
    public void WriteRecordAsRuntimeType(TRecord record)
    {
        var type = record.GetType();

        try
        {
            // Prefer the builder-captured write delegate — CsvWriter.WriteRecord<T> rooted at a compile-time
            // T, so this path is trim/AOT-safe. Only the direct-init discriminator (no captured writers) needs
            // the reflective fallback below.
            // Stryker disable once Equality : this method runs only when a Discriminator is set; with the check flipped every record takes the reflective fallback, which writes the same output (the captured writer only matters for trimming and AOT)
            if (_discriminator is not null && _discriminator.TryGetWriter(type, out var writer))
            {
                writer(_csvWriter, record);
                return;
            }

            WriteRecordByRuntimeTypeReflective(_csvWriter, record, type);
        }
        catch (CsvHelperException ex)
        {
            throw Translate(ex);
        }
    }



    /// <inheritdoc />
    public async Task NextRecordAsync()
    {
        try
        {
            // Stryker disable once Boolean : ConfigureAwait only changes which context the continuation resumes on; no test or caller of this library-internal await can observe it
            await _csvWriter.NextRecordAsync().ConfigureAwait(false);
        }
        catch (CsvHelperException ex)
        {
            throw Translate(ex);
        }
    }



    /// <inheritdoc />
    public Task FlushAsync() => _csvWriter.FlushAsync();



    /// <inheritdoc />
    public ValueTask DisposeAsync() => _csvWriter.DisposeAsync();



    // The direct-init discriminator path: closes CsvWriter.WriteRecord<T> over the runtime type with
    // MakeGenericMethod. This is the documented reflection path, so it carries the requirements itself
    // (covering the MakeGenericMethod call inside the cache lambda); WriteRecordAsRuntimeType is the seam
    // where the builder path (captured writers) and this path meet.
    [RequiresUnreferencedCode("CsvLoader uses CsvHelper, which reflects over TRecord's members beyond what DynamicallyAccessedMembers can express (type converter constructors, non-public getters in some flows). The library is not trim/NativeAOT safe.")]
    [RequiresDynamicCode("CsvLoader uses CsvHelper, which reflects over TRecord's members beyond what DynamicallyAccessedMembers can express (type converter constructors, non-public getters in some flows). The library is not trim/NativeAOT safe.")]
    private static void WriteRecordByRuntimeTypeReflective(CsvWriter csvWriter, object item, Type type)
    {
        var method = WriteRecordByType.GetOrAdd(type, static t => WriteRecordMethod.MakeGenericMethod(t));

        try
        {
            _ = method.Invoke(csvWriter, new[] { item });
        }
        catch (TargetInvocationException ex) when (ex.InnerException is not null)
        {
            // Surface the CsvHelper exception, not the reflection wrapper, so it is translated like a
            // direct WriteRecord<TRecord> failure.
            ExceptionDispatchInfo.Capture(ex.InnerException).Throw();
        }
    }



    private static CsvConfiguration BuildConfiguration(CsvWriteSettings settings)
    {
        var shouldQuote = settings.ShouldQuote;

        return new CsvConfiguration(settings.Culture)
        {
            Delimiter = settings.Delimiter,
            Escape = settings.Escape,
            Encoding = settings.Encoding,
            NewLine = settings.NewLine,
            Quote = settings.Quote,
            ShouldQuote = args => shouldQuote(args.Field, args.FieldType),
            TrimOptions = settings.TrimOptions.ToCsvHelper(),
        };
    }



    // The caller sees the library's exception, never the engine's (#797).
    private CsvDataException Translate(CsvHelperException exception) =>
        CsvParserErrors.FromWrite(exception, _lineBeingWritten());
}
