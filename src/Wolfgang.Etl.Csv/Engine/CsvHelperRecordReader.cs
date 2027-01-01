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
/// The CsvHelper implementation of <see cref="ICsvRecordReader"/> (#930): the only place on the read
/// side that names a CsvHelper type. It builds the engine configuration from
/// <see cref="CsvReadSettings"/>, hands each record to the library's <see cref="CsvRecordBinder"/>, and
/// raises the library's <see cref="CsvDataException"/> where a <see cref="CsvHelperException"/> or a
/// <see cref="CsvReadFailure"/> from the binder happens, so nothing outside the engine handles a CsvHelper
/// exception (#932).
/// </summary>
internal sealed class CsvHelperRecordReader : ICsvRecordReader, ICsvFieldSource
{
    private readonly CsvReader _csvReader;
    private readonly CsvReadSettings _settings;
    private readonly CsvRecordBinder _binder;
    private readonly int _preambleLineCount;
    private readonly Action<CsvBadDataInfo> _onBadData;
    private readonly Action<CsvReadingExceptionInfo> _onReadingException;

    // The physical line count once the input is exhausted, or -1 while records remain. The parser's
    // RawRow runs one past the last line on the read that finds the end of input (and one more on each
    // read after it), so the line count is taken from that first read (#947).
    private int _endLineNumber = -1;

    // The failure this reader last threw across the seam. A caller's ReadingExceptionOccurred handler
    // can throw the CsvDataException it was handed; that one must not be mistaken for the engine's.
    private CsvDataException? _raised;



    /// <summary>
    /// Initializes a new instance of the <see cref="CsvHelperRecordReader"/> class.
    /// </summary>
    /// <param name="reader">The source, positioned after any preamble.</param>
    /// <param name="settings">The dialect and binding settings.</param>
    /// <param name="leaveOpen">Whether disposing this reader leaves <paramref name="reader"/> open.</param>
    /// <param name="preambleLineCount">The lines skipped before the engine started reading.</param>
    /// <param name="onBadData">Called for every malformed field the parser tolerates.</param>
    /// <param name="onReadingException">Called once for every failure, before it is raised.</param>
    /// <exception cref="InvalidOperationException">The engine rejects the dialect in <paramref name="settings"/>.</exception>
    public CsvHelperRecordReader
    (
        TextReader reader,
        CsvReadSettings settings,
        bool leaveOpen,
        int preambleLineCount,
        Action<CsvBadDataInfo> onBadData,
        Action<CsvReadingExceptionInfo> onReadingException
    )
    {
        _settings = settings;
        _preambleLineCount = preambleLineCount;
        _onBadData = onBadData;
        _onReadingException = onReadingException;
        _csvReader = Open(reader, BuildConfiguration(settings), leaveOpen);
        _binder = new CsvRecordBinder(this);
    }



    /// <inheritdoc />
    public int LineNumber => _endLineNumber >= 0
        ? _endLineNumber
        : _csvReader.Parser.RawRow + _preambleLineCount;



    /// <inheritdoc />
    public string RawRecord => _csvReader.Parser.RawRecord;



    /// <inheritdoc />
    public bool HasHeaderRecord => _settings.HasHeaderRecord;



    /// <inheritdoc />
    public CultureInfo Culture => _settings.Culture;



    /// <inheritdoc />
    public IReadOnlyList<string>? HeaderRecord => _csvReader.HeaderRecord;



    /// <inheritdoc />
    public int FieldCount => _csvReader.Parser.Count;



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
    public async Task<bool> ReadAsync()
    {
        try
        {
            // Stryker disable once Boolean : ConfigureAwait only changes which context the continuation resumes on; no test or caller of this library-internal await can observe it
            var hasRecord = await _csvReader.ReadAsync().ConfigureAwait(false);
            if (!hasRecord && _endLineNumber < 0)
            {
                _endLineNumber = _csvReader.Parser.RawRow - 1 + _preambleLineCount;
            }

            return hasRecord;
        }
        catch (CsvHelperException ex)
        {
            throw Raise(ex);
        }
    }



    /// <inheritdoc />
    public void ReadHeader()
    {
        try
        {
            _ = _csvReader.ReadHeader();
        }
        catch (CsvHelperException ex)
        {
            throw Raise(ex);
        }
    }



    /// <inheritdoc />
    [UnconditionalSuppressMessage("Trimming", "IL2026", Justification = "T is annotated with PublicProperties; the header check reads only T's layout.")]
    public void ValidateHeader<[DynamicallyAccessedMembers(DynamicallyAccessedMemberTypes.PublicProperties)] T>()
    {
        try
        {
            var missing = _binder.FindMissingHeaders(typeof(T));

            // A polymorphic file's header describes the discriminator column, not the base type's members,
            // and each row is bound per concrete type, so its header is not validated against T.
            if (missing.Count > 0 && !_settings.IsPolymorphic)
            {
                throw Raise(Locate(CsvReadFailure.MissingHeader(missing)));
            }
        }
        // Stryker disable once Statement,Block : the header check runs after ReadHeader, so the parser's field lookups it makes raise nothing, and no test can reach this guard
        catch (CsvHelperException ex)
        {
            throw Raise(ex);
        }
    }



    /// <inheritdoc />
    public bool HasColumn(string name)
    {
        try
        {
            // Stryker disable once Boolean : the configuration sets MissingFieldFound to null whenever rows are polymorphic (the only caller), so isTryGet: false also returns -1 without raising anything
            return _csvReader.GetFieldIndex(name, isTryGet: true) >= 0;
        }
        catch (CsvHelperException ex)
        {
            throw Raise(ex);
        }
    }



    /// <inheritdoc />
    public string? GetField(string name)
    {
        try
        {
            return _csvReader.GetField(name);
        }
        catch (CsvHelperException ex)
        {
            throw Raise(ex);
        }
    }



    // The extractor's read of a discriminator field: a failure is raised as the library's exception, like
    // every other read across the seam (#987).
    string? ICsvRecordReader.GetField(int index)
    {
        try
        {
            return _csvReader.GetField(index);
        }
        catch (CsvHelperException ex)
        {
            throw Raise(ex);
        }
    }



    // The binder's read of a field: the parser's exception passes through unchanged (see IsSourceFailure),
    // and Bind reports and raises it once the binder has given up on the record.
    /// <inheritdoc cref="ICsvFieldSource.GetField(int)" />
    public string? GetField(int index) => _csvReader.GetField(index);



    /// <inheritdoc />
    public bool TryGetField(int index, out string? field) => _csvReader.TryGetField(index, out field);



    /// <inheritdoc />
    public bool IsSourceFailure(Exception exception) => exception is CsvHelperException;



    /// <inheritdoc />
    public int GetFieldIndex(string? name, int index, bool isTryGet, bool isOptional) =>
        _csvReader.GetFieldIndex(new[] { name! }, index, isTryGet, isOptional);



    /// <inheritdoc />
    public T? GetRecord<[DynamicallyAccessedMembers(DynamicallyAccessedMemberTypes.PublicProperties)] T>() =>
        (T?)Bind(typeof(T), asObject: false);



    /// <inheritdoc />
    public object? GetRecord(Type type) => Bind(type, asObject: true);



    /// <inheritdoc />
    public bool Raised(CsvDataException exception) => ReferenceEquals(exception, _raised);



    /// <inheritdoc />
    public void Dispose() => _csvReader.Dispose();



    // Static so it can be checked against an exception CsvHelper itself never raises (one with no context).
    internal static CsvReadingExceptionInfo ToCsvReadingExceptionInfo(CsvContext? ctx, int preambleLineCount, CsvDataException error)
    {
        var columnIndex = ctx?.Reader?.CurrentIndex ?? -1;
        var headerRecord = ctx?.Reader?.HeaderRecord;
        var currentRecord = ctx?.Parser?.Record;

        // Bounds-check both index lookups. The original parsing exception is often
        // caused by a record with the wrong number of fields, and indexing into a
        // shorter record from the handler would itself throw IndexOutOfRangeException
        // and mask the underlying error.
        var columnName = headerRecord is not null && columnIndex >= 0 && columnIndex < headerRecord.Length
            ? headerRecord[columnIndex]
            : null;
        var columnValue = currentRecord is not null && columnIndex >= 0 && columnIndex < currentRecord.Length
            ? currentRecord[columnIndex]
            : null;
        var columnNumber = columnIndex >= 0 ? columnIndex + 1 : -1;

        return new CsvReadingExceptionInfo
        (
            ctx?.Parser is { } parser ? parser.RawRow + preambleLineCount : -1,
            columnNumber,
            columnName,
            columnValue,
            error
        );
    }



    // The engine checks the dialect when the reader is created; a dialect it rejects is raised as the
    // library's exception (#986).
    private static CsvReader Open(TextReader reader, CsvConfiguration configuration, bool leaveOpen)
    {
        try
        {
            return new CsvReader(reader, configuration, leaveOpen);
        }
        catch (ConfigurationException ex)
        {
            throw CsvParserErrors.FromConfiguration(ex);
        }
    }



    private CsvConfiguration BuildConfiguration(CsvReadSettings settings) =>
        new(settings.Culture)
        {
            AllowComments = settings.AllowComments,
            BadDataFound = args => _onBadData(ToCsvBadDataInfo(args)),
            Comment = settings.Comment,
            Delimiter = settings.Delimiter,
            Escape = settings.Escape,
            Encoding = settings.Encoding,
            HasHeaderRecord = settings.HasHeaderRecord,
            // A polymorphic file's header describes the discriminator column, not the base type's members,
            // and each row is bound per concrete type — so don't validate the header against TRecord.
            // Stryker disable once Conditional : CsvHelper calls HeaderValidated only from its own ValidateHeader and GetRecord, which this reader no longer calls (the library's binder checks the header and binds each record, #931), so either value is never invoked
            HeaderValidated = settings.IsPolymorphic ? null : ConfigurationFunctions.HeaderValidated,
            IgnoreBlankLines = settings.IgnoreBlankLines,
            // A polymorphic file mixes row shapes of differing widths; tolerate missing trailing
            // fields so a narrower concrete type binds without tripping CsvHelper's default throw.
            MissingFieldFound = settings.IsPolymorphic ? null : ConfigurationFunctions.MissingFieldFound,
            Quote = settings.Quote,
            TrimOptions = settings.TrimOptions.ToCsvHelper(),
        };



    private CsvBadDataInfo ToCsvBadDataInfo(BadDataFoundArgs args)
    {
        // CsvHelper invokes BadDataFound from its parser/reader chain, so Context.Reader
        // and Context.Parser are guaranteed non-null here. Using `!` instead of `?.`
        // removes defensive null branches that are unreachable through the public API.
        var rawColumnIndex = args.Context.Reader!.CurrentIndex;
        var columnNumber = rawColumnIndex >= 0 ? rawColumnIndex + 1 : -1;

        return new CsvBadDataInfo
        (
            args.Context.Parser!.RawRow + _preambleLineCount,
            columnNumber,
            args.Field,
            args.RawRecord
        );
    }



    // The caller sees the library's exception, never the engine's (#797).
    private CsvDataException Raise(CsvHelperException exception) =>
        Raise(CsvParserErrors.FromRead(exception, _preambleLineCount));



    private CsvDataException Raise(CsvDataException exception) => _raised = exception;



    // Binds the current record through the library's binder. A failure is reported to
    // ReadingExceptionOccurred and then raised, as CsvHelper's GetRecord did: the callback and the
    // ErrorPolicy see the same CsvDataException.
    [UnconditionalSuppressMessage("Trimming", "IL2026", Justification = "Reached only through a CsvExtractor, whose public constructors carry [RequiresUnreferencedCode]; the record type is annotated with PublicProperties.")]
    [UnconditionalSuppressMessage("AOT", "IL3050", Justification = "Only a collection-typed member or parameter creates a collection type at run time; CsvExtractor's public constructors carry [RequiresUnreferencedCode], and the library is not NativeAOT safe for those records.")]
    private object? Bind(Type type, bool asObject)
    {
        try
        {
            return _binder.Read(type, asObject);
        }
        catch (CsvHelperException ex)
        {
            var error = CsvParserErrors.FromRead(ex, _preambleLineCount);
            _onReadingException(ToCsvReadingExceptionInfo(ex.Context, _preambleLineCount, error));
            throw Raise(error);
        }
        catch (CsvReadFailure failure)
        {
            var error = Locate(failure);
            _onReadingException(ToCsvReadingExceptionInfo(_csvReader.Context, _preambleLineCount, error));
            throw Raise(error);
        }
    }



    // Locates a binder failure at the parser's current line and field.
    private CsvDataException Locate(CsvReadFailure failure) =>
        CsvParserErrors.FromFailure
        (
            failure,
            _csvReader.Parser.RawRow + _preambleLineCount,
            _csvReader.CurrentIndex,
            _csvReader.HeaderRecord,
            _csvReader.Parser.RawRecord
        );
}
