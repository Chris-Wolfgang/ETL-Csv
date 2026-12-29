using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Runtime.ExceptionServices;
using System.Threading.Tasks;
using CsvHelper;
using CsvHelper.Configuration;
using Wolfgang.Etl.Csv.Binding;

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
    : ICsvRecordWriter<TRecord>, ICsvFieldTarget
    where TRecord : notnull
{
    // CsvWriter.WriteRecord<T> binds the map from the static T, so writing a mixed file requires
    // dispatching to the record's runtime type; CsvWriterRuntimeTypeDispatch caches the closed generic
    // per runtime type so high-volume loads don't re-pay MakeGenericMethod per row.
    private readonly CsvWriter _csvWriter;
    private readonly Func<int> _lineBeingWritten;
    private readonly CultureInfo _culture;
    private readonly CsvRecordWriterBinder _binder;

    // Set when the run writes through CsvHelper's class maps instead of the library's binder (#931). No run
    // does since the binder covers every record shape; the parity tests still register the maps to compare.
    private bool _parserBinding;



    /// <summary>
    /// Initializes a new instance of the <see cref="CsvHelperRecordWriter{TRecord}"/> class.
    /// </summary>
    /// <param name="writer">The destination.</param>
    /// <param name="settings">The dialect settings.</param>
    /// <param name="leaveOpen">Whether disposing this writer leaves <paramref name="writer"/> open.</param>
    /// <param name="lineBeingWritten">Returns the physical line the row being written starts on, for error reports.</param>
    public CsvHelperRecordWriter
    (
        TextWriter writer,
        CsvWriteSettings settings,
        bool leaveOpen,
        Func<int> lineBeingWritten
    )
    {
        _lineBeingWritten = lineBeingWritten;
        _culture = settings.Culture;
        _csvWriter = new CsvWriter(writer, BuildConfiguration(settings), leaveOpen);
        _binder = new CsvRecordWriterBinder(this);
    }



    /// <inheritdoc />
    public CultureInfo Culture => _culture;



    /// <summary>
    /// Registers the run's layouts with the library's binder (#931): the record type's own (null when it
    /// binds by convention) and each discriminator type's.
    /// </summary>
    /// <param name="recordBinding">The record type's layout, or <see langword="null"/>.</param>
    /// <param name="typeBindings">The discriminator types' layouts, null entries for convention types.</param>
    public void RegisterBindings(CsvRecordBinding? recordBinding, IReadOnlyList<KeyValuePair<Type, CsvRecordBinding?>> typeBindings)
    {
        if (recordBinding is not null)
        {
            _binder.Register(recordBinding);
        }

        foreach (var binding in typeBindings.Select(pair => pair.Value).OfType<CsvRecordBinding>())
        {
            _binder.Register(binding);
        }
    }



    /// <summary>
    /// Registers CsvHelper class maps for the run instead, so CsvHelper writes the records: only for the
    /// parity tests, which compare CsvHelper's output with the library's binder; no run registers them.
    /// </summary>
    /// <param name="columns">The record type's column maps, or <see langword="null"/>.</param>
    /// <param name="discriminator">The discriminator, when rows are written from different concrete types.</param>
    public void RegisterRecordMaps(IReadOnlyList<CsvColumnMap>? columns, CsvDiscriminator<TRecord>? discriminator)
    {
        _parserBinding = true;
        CsvRecordMaps.Register(_csvWriter.Context, columns, discriminator);
    }



    /// <inheritdoc />
    public void WriteHeaderField(string name) => _csvWriter.WriteField(name);



    /// <inheritdoc />
    public void WriteConvertedField(string? text, Type fieldType) => _csvWriter.WriteConvertedField(text, fieldType);



    /// <inheritdoc />
    public void WriteField(string? text) => _csvWriter.WriteField(text);



    /// <inheritdoc />
    [UnconditionalSuppressMessage("Trimming", "IL2026", Justification = "Reached only through a CsvLoader, whose public constructors carry [RequiresUnreferencedCode]; TRecord is annotated with PublicProperties.")]
    public void WriteHeader()
    {
        try
        {
            if (_parserBinding)
            {
                _csvWriter.WriteHeader<TRecord>();
                return;
            }

            _binder.WriteHeader(typeof(TRecord));
        }
        catch (CsvHelperException ex)
        {
            throw Translate(ex);
        }
    }



    /// <inheritdoc />
    public void WriteRecord(TRecord record)
    {
        if (!_parserBinding)
        {
            Write(record, typeof(TRecord));
            return;
        }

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
    [UnconditionalSuppressMessage("Trimming", "IL2026", Justification = "The reflective dispatch is reached only after RegisterRecordMaps, which only the parity tests call; CsvLoader is already [RequiresUnreferencedCode].")]
    [UnconditionalSuppressMessage("AOT", "IL3050", Justification = "The reflective dispatch is reached only after RegisterRecordMaps, which only the parity tests call; every load writes through the library's binder.")]
    public void WriteRecordAsRuntimeType(TRecord record)
    {
        var type = record.GetType();

        if (!_parserBinding)
        {
            Write(record, type);
            return;
        }

        try
        {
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



    // The class-map path's runtime-type dispatch: closes CsvWriter.WriteRecord<T> over the runtime type with
    // MakeGenericMethod, so it carries the requirements itself (covering the MakeGenericMethod call inside
    // the cache lambda). Only the parity tests reach it; every load writes through the library's binder.
    [RequiresUnreferencedCode("CsvLoader uses CsvHelper, which reflects over TRecord's members beyond what DynamicallyAccessedMembers can express (type converter constructors, non-public getters in some flows). The library is not trim/NativeAOT safe.")]
    [RequiresDynamicCode("CsvLoader uses CsvHelper, which reflects over TRecord's members beyond what DynamicallyAccessedMembers can express (type converter constructors, non-public getters in some flows). The library is not trim/NativeAOT safe.")]
    private static void WriteRecordByRuntimeTypeReflective(CsvWriter csvWriter, object item, Type type)
    {
        var method = CsvWriterRuntimeTypeDispatch.WriteRecordFor(type);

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



    // Writes a record through the library's binder. A failure is reported as CsvHelper's WriterException
    // was, located at the field being written.
    [UnconditionalSuppressMessage("Trimming", "IL2026", Justification = "Reached only through a CsvLoader, whose public constructors carry [RequiresUnreferencedCode]; the record types are annotated with PublicProperties.")]
    [UnconditionalSuppressMessage("AOT", "IL3050", Justification = "Only a dictionary or dynamic record binds members at run time; CsvLoader's public constructors carry [RequiresUnreferencedCode], and the library is not NativeAOT safe for those records.")]
    private void Write(object record, Type type)
    {
        try
        {
            _binder.WriteRecord(record, type);
        }
        catch (CsvWriteFailure failure)
        {
            // Stryker disable once Conditional : passing a null inner exception builds the same WriterException as leaving it out
            var exception = failure.InnerException is null
                ? new WriterException(_csvWriter.Context, failure.Message)
                : new WriterException(_csvWriter.Context, failure.Message, failure.InnerException);

            throw Translate(exception);
        }
        catch (CsvHelperException ex)
        {
            throw Translate(ex);
        }
    }



    // The caller sees the library's exception, never the engine's (#797).
    private CsvDataException Translate(CsvHelperException exception) =>
        CsvParserErrors.FromWrite(exception, _lineBeingWritten());
}
