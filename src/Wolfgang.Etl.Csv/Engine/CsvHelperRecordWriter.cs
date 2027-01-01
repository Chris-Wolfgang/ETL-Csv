using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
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
/// <remarks>
/// Each row is formatted into a reused row buffer and copied to the destination only when
/// <see cref="NextRecordAsync"/> ends it, so a record that fails partway through can be withdrawn with
/// <see cref="DiscardRecordAsync"/> and leaves nothing in the output (#938). Text still in the buffer when
/// the writer is flushed or disposed reaches the destination as well, as it did when the engine wrote
/// to the destination directly.
/// </remarks>
/// <typeparam name="TRecord">The base record type the loader writes.</typeparam>
internal sealed class CsvHelperRecordWriter<[DynamicallyAccessedMembers(DynamicallyAccessedMemberTypes.PublicProperties)] TRecord>
    : ICsvRecordWriter<TRecord>, ICsvFieldTarget
    where TRecord : notnull
{
    private readonly TextWriter _destination;
    private readonly bool _leaveOpen;
    private readonly StringBuilder _row = new();
    private readonly CsvWriter _csvWriter;
    private readonly Func<int> _lineBeingWritten;
    private readonly CultureInfo _culture;
    private readonly CsvRecordWriterBinder _binder;

    private char[] _copyBuffer = new char[256];



    /// <summary>
    /// Initializes a new instance of the <see cref="CsvHelperRecordWriter{TRecord}"/> class.
    /// </summary>
    /// <param name="writer">The destination.</param>
    /// <param name="settings">The dialect settings.</param>
    /// <param name="leaveOpen">Whether disposing this writer leaves <paramref name="writer"/> open.</param>
    /// <param name="lineBeingWritten">Returns the physical line the row being written starts on, for error reports.</param>
    /// <exception cref="InvalidOperationException">The engine rejects the dialect in <paramref name="settings"/>.</exception>
    public CsvHelperRecordWriter
    (
        TextWriter writer,
        CsvWriteSettings settings,
        bool leaveOpen,
        Func<int> lineBeingWritten
    )
    {
        _destination = writer;
        _leaveOpen = leaveOpen;
        _lineBeingWritten = lineBeingWritten;
        _culture = settings.Culture;
        _csvWriter = Open(new StringWriter(_row, CultureInfo.InvariantCulture), BuildConfiguration(settings));
        _binder = new CsvRecordWriterBinder(this);
    }



    /// <inheritdoc />
    public CultureInfo Culture => _culture;



    /// <summary>
    /// Registers the run's layouts with the library's binder (#931): the record type's own (null when it
    /// binds by convention) and each discriminator type's. A discriminator type with no layout binds with its
    /// own convention layout, never its base type's (#984).
    /// </summary>
    /// <param name="recordBinding">The record type's layout, or <see langword="null"/>.</param>
    /// <param name="typeBindings">The discriminator types' layouts, null entries for convention types.</param>
    public void RegisterBindings(CsvRecordBinding? recordBinding, IReadOnlyList<KeyValuePair<Type, CsvRecordBinding?>> typeBindings)
    {
        if (recordBinding is not null)
        {
            _binder.Register(recordBinding);
        }

        foreach (var pair in typeBindings)
        {
            if (pair.Value is { } binding)
            {
                _binder.Register(binding);
            }
            else
            {
                _binder.RequireOwnLayout(pair.Key);
            }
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
        // Stryker disable once Statement,Block : writing a header name raises no CsvHelperException of its own, so no test can reach this guard
        catch (CsvHelperException ex)
        {
            throw Translate(ex);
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
        // Stryker disable once Statement,Block : CsvWriter.NextRecordAsync raises no CsvHelperException of its own (it writes only to the row buffer; a failing destination surfaces its own exception, untranslated, from the copy below), so no test can reach this guard
        catch (CsvHelperException ex)
        {
            throw Translate(ex);
        }

        // Stryker disable once Boolean : ConfigureAwait only changes which context the continuation resumes on; no test or caller of this library-internal await can observe it
        await CopyRowAsync().ConfigureAwait(false);
    }



    /// <summary>
    /// Withdraws the row being written: the fields written since the last row ended never reach the
    /// destination, and the next record starts a fresh row.
    /// </summary>
    /// <returns>A task that completes when the row is withdrawn.</returns>
    public async Task DiscardRecordAsync()
    {
        // Ending the row resets the engine's field position and moves the row's text into the buffer,
        // where it is dropped.
        // Stryker disable once Boolean : ConfigureAwait only changes which context the continuation resumes on; no test or caller of this library-internal await can observe it
        await _csvWriter.NextRecordAsync().ConfigureAwait(false);
        _ = _row.Clear();
    }



    /// <inheritdoc />
    public async Task FlushAsync()
    {
        // Fields of an unfinished row reach the destination too, as the engine's own flush puts them there.
        // Stryker disable once Boolean : ConfigureAwait only changes which context the continuation resumes on; no test or caller of this library-internal await can observe it
        await _csvWriter.FlushAsync().ConfigureAwait(false);
        // Stryker disable once Boolean : ConfigureAwait only changes which context the continuation resumes on; no test or caller of this library-internal await can observe it
        await CopyRowAsync().ConfigureAwait(false);
        // Stryker disable once Boolean : ConfigureAwait only changes which context the continuation resumes on; no test or caller of this library-internal await can observe it
        await _destination.FlushAsync().ConfigureAwait(false);
    }



    /// <inheritdoc />
    public async ValueTask DisposeAsync()
    {
        // Disposing the engine moves the text it still holds into the row buffer; that text then reaches
        // the destination, which is flushed and, unless it is left open, disposed.
        // Stryker disable once Boolean : ConfigureAwait only changes which context the continuation resumes on; no test or caller of this library-internal await can observe it
        await _csvWriter.DisposeAsync().ConfigureAwait(false);
        // Stryker disable once Boolean : ConfigureAwait only changes which context the continuation resumes on; no test or caller of this library-internal await can observe it
        await CopyRowAsync().ConfigureAwait(false);
        // Stryker disable once Boolean : ConfigureAwait only changes which context the continuation resumes on; no test or caller of this library-internal await can observe it
        await _destination.FlushAsync().ConfigureAwait(false);

        if (!_leaveOpen)
        {
#if NETSTANDARD2_1_OR_GREATER || NETCOREAPP3_0_OR_GREATER
            // Stryker disable once Boolean : ConfigureAwait only changes which context the continuation resumes on; no test or caller of this library-internal await can observe it
            await _destination.DisposeAsync().ConfigureAwait(false);
#else
            _destination.Dispose();
#endif
        }
    }



    // Copies the row buffer to the destination through a reused array (the one copy per row) and empties it.
    private Task CopyRowAsync()
    {
        var length = _row.Length;
        // Stryker disable once Equality : growing an array that is already exactly long enough only allocates once more; the bytes written are identical
        if (_copyBuffer.Length < length)
        {
            _copyBuffer = new char[length];
        }

        _row.CopyTo(0, _copyBuffer, 0, length);
        _ = _row.Clear();

        return _destination.WriteAsync(_copyBuffer, 0, length);
    }



    // The engine checks the dialect when the writer is created; a dialect it rejects is raised as the
    // library's exception (#986).
    private static CsvWriter Open(TextWriter writer, CsvConfiguration configuration)
    {
        try
        {
            return new CsvWriter(writer, configuration);
        }
        catch (ConfigurationException ex)
        {
            throw CsvParserErrors.FromConfiguration(ex);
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
    }



    // The caller sees the library's exception, never the engine's (#797).
    private CsvDataException Translate(CsvHelperException exception) =>
        CsvParserErrors.FromWrite(exception, _lineBeingWritten());
}
