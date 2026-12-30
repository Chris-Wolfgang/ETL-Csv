using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using CsvHelper;
using CsvHelper.Configuration;
using Wolfgang.Etl.Csv.Binding;

namespace Wolfgang.Etl.Csv.Engine;

/// <summary>
/// The CsvHelper implementation of <see cref="ICsvRecordWriter{TRecord}"/> (#930): the only place on the
/// write side that names a CsvHelper type. It builds the engine configuration from
/// <see cref="CsvWriteSettings"/>, hands each record to the library's <see cref="CsvRecordWriterBinder"/>
/// (a polymorphic record by its runtime type's layout), and raises the library's
/// <see cref="CsvDataException"/> where a <see cref="CsvHelperException"/> or a <see cref="CsvWriteFailure"/>
/// from the binder happens, so nothing outside the engine handles a CsvHelper exception (#932).
/// </summary>
/// <typeparam name="TRecord">The base record type the loader writes.</typeparam>
internal sealed class CsvHelperRecordWriter<[DynamicallyAccessedMembers(DynamicallyAccessedMemberTypes.PublicProperties)] TRecord>
    : ICsvRecordWriter<TRecord>, ICsvFieldTarget
    where TRecord : notnull
{
    private readonly CsvWriter _csvWriter;
    private readonly Func<int> _lineBeingWritten;
    private readonly CultureInfo _culture;
    private readonly CsvRecordWriterBinder _binder;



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



    /// <inheritdoc />
    public void WriteHeaderField(string name) => _csvWriter.WriteField(name);



    /// <inheritdoc />
    public void WriteConvertedField(string? text, Type fieldType) => _csvWriter.WriteConvertedField(text, fieldType);



    /// <inheritdoc />
    public void WriteField(string? text) => _csvWriter.WriteField(text);



    /// <inheritdoc />
    public bool IsTargetFailure(Exception exception) => exception is CsvHelperException;



    /// <inheritdoc />
    [UnconditionalSuppressMessage("Trimming", "IL2026", Justification = "Reached only through a CsvLoader, whose public constructors carry [RequiresUnreferencedCode]; TRecord is annotated with PublicProperties.")]
    public void WriteHeader()
    {
        try
        {
            _binder.WriteHeader(typeof(TRecord));
        }
        // Stryker disable once Statement,Block : writing a header name raises no CsvHelperException of its own (a collection record type's failure is the guard below), so no test can reach this guard
        catch (CsvHelperException ex)
        {
            throw Translate(ex);
        }
        catch (InvalidOperationException ex) when (CsvBindingBuilder.IsRecordTypeFailure(ex))
        {
            throw CsvParserErrors.FromRecordTypeWrite(_lineBeingWritten());
        }
    }



    /// <inheritdoc />
    public void WriteRecord(TRecord record) => Write(record, typeof(TRecord));



    /// <inheritdoc />
    public void WriteRecordAsRuntimeType(TRecord record) => Write(record, record.GetType());



    /// <inheritdoc />
    public async Task NextRecordAsync()
    {
        try
        {
            // Stryker disable once Boolean : ConfigureAwait only changes which context the continuation resumes on; no test or caller of this library-internal await can observe it
            await _csvWriter.NextRecordAsync().ConfigureAwait(false);
        }
        // Stryker disable once Statement,Block : CsvWriter.NextRecordAsync raises no CsvHelperException of its own (a failing destination surfaces its own IOException untranslated), so no test can reach this guard
        catch (CsvHelperException ex)
        {
            throw Translate(ex);
        }
    }



    /// <inheritdoc />
    public Task FlushAsync() => _csvWriter.FlushAsync();



    /// <inheritdoc />
    public ValueTask DisposeAsync() => _csvWriter.DisposeAsync();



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



    // Writes a record through the library's binder. A failure is raised here as the library's exception,
    // located at the field being written, as CsvHelper's WriterException was.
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
            throw CsvParserErrors.FromWriteFailure(failure, _lineBeingWritten(), _csvWriter.Index);
        }
        catch (CsvHelperException ex)
        {
            throw Translate(ex);
        }
        catch (InvalidOperationException ex) when (CsvBindingBuilder.IsRecordTypeFailure(ex))
        {
            throw CsvParserErrors.FromRecordTypeWrite(_lineBeingWritten());
        }
    }



    // The caller sees the library's exception, never the engine's (#797).
    private CsvDataException Translate(CsvHelperException exception) =>
        CsvParserErrors.FromWrite(exception, _lineBeingWritten());
}
