using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.IO;
using System.Runtime.CompilerServices;
using System.Runtime.ExceptionServices;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;
using Wolfgang.Etl.Abstractions;
using Wolfgang.Etl.Csv.Binding;
using Wolfgang.Etl.Csv.Engine;

namespace Wolfgang.Etl.Csv;

/// <summary>
/// Extracts records of type <typeparamref name="TRecord"/> from a CSV stream.
/// </summary>
/// <typeparam name="TRecord">The type of records to extract. Must be <c>notnull</c>.</typeparam>
/// <remarks>
/// Enumerating <c>ExtractAsync</c> can throw: <see cref="CsvValidationException"/> when a record fails a
/// validator and <c>OnValidationFailure</c> is <see cref="CsvValidationFailureAction.Stop"/> (the default);
/// <see cref="InvalidOperationException"/> for an unmapped discriminator value when the discriminator's
/// <c>OnUnknown</c> is <see cref="CsvDiscriminatorAction.Throw"/>, or for a record type that implements
/// <see cref="System.Collections.IEnumerable"/> (it has no column layout; the <c>ErrorPolicy</c> never sees
/// it); and <see cref="CsvDataException"/> when the header or a row cannot be read, or a row fails under the
/// default fail-fast <c>ErrorPolicy</c>.
/// </remarks>
/// <example>
/// <code>
/// using var reader = new StreamReader("people.csv");
/// var extractor = new CsvExtractor&lt;Person&gt;(reader);
/// await foreach (var person in extractor.ExtractAsync(cancellationToken))
/// {
///     Console.WriteLine(person.Name);
/// }
/// </code>
/// </example>
public sealed class CsvExtractor<[DynamicallyAccessedMembers(DynamicallyAccessedMemberTypes.PublicProperties)] TRecord>
    : ExtractorBase<TRecord, CsvExtractorProgress>
    where TRecord : notnull
{
    private static readonly string OperationName = $"CSV extraction of {typeof(TRecord).Name}";

    private readonly StreamReader _reader;
    private readonly ILogger _logger;

    private int _currentLineNumber;

    // Lines consumed by the InitialRecordIndex preamble skip. The parser numbers rows from 1 after
    // the skip, so every reported line number adds this to stay a physical line in the source.
    private int _preambleLineCount;
    private int _currentBadDataCount;
    private int _currentInvalidItemCount;

    // An exception thrown by the caller's BadDataFound callback. It is caught inside the adapter so it
    // never passes through CsvHelper (which would wrap it and leave its parser mid-field), then
    // rethrown unwrapped from the read loop, bypassing ErrorPolicy.
    private ExceptionDispatchInfo? _badDataCallbackException;



    /// <summary>
    /// Initializes a new instance of the <see cref="CsvExtractor{TRecord}"/> class.
    /// </summary>
    /// <remarks>
    /// Retained for binary compatibility with assemblies compiled before the optional-logger overload existed:
    /// <c>new CsvExtractor&lt;T&gt;(streamReader)</c> in such an assembly is bound to this exact signature, and removing it
    /// would fail at runtime with <see cref="MissingMethodException"/> with no compile-time signal. Hidden from IntelliSense;
    /// source code binds here too, so nothing changes for callers. New code has no reason to name this overload.
    /// </remarks>
    /// <param name="streamReader">The <see cref="StreamReader"/> to read CSV data from.</param>
    /// <exception cref="ArgumentNullException"><paramref name="streamReader"/> is <c>null</c>.</exception>
    [EditorBrowsable(EditorBrowsableState.Never)]
    [RequiresUnreferencedCode("CsvExtractor binds records by reflection over TRecord and any discriminator-mapped type, beyond what DynamicallyAccessedMembers can express (collection types created at run time, constructor parameters). The library is not trim/NativeAOT safe.")]
    public CsvExtractor
    (
        StreamReader streamReader
    )
        : this(streamReader, logger: null, options: null)
    {
    }



    /// <summary>
    /// Initializes a new instance of the <see cref="CsvExtractor{TRecord}"/> class with diagnostic logging.
    /// </summary>
    /// <param name="streamReader">The <see cref="StreamReader"/> to read CSV data from.</param>
    /// <param name="logger">
    /// An optional logger instance for diagnostic output. When <c>null</c> — or omitted —
    /// <see cref="NullLogger.Instance"/> is used and logging is disabled.
    /// </param>
    /// <exception cref="ArgumentNullException">
    /// <paramref name="streamReader"/> is <c>null</c>.
    /// </exception>
    [RequiresUnreferencedCode("CsvExtractor binds records by reflection over TRecord and any discriminator-mapped type, beyond what DynamicallyAccessedMembers can express (collection types created at run time, constructor parameters). The library is not trim/NativeAOT safe.")]
    public CsvExtractor
    (
        StreamReader streamReader,
        ILogger<CsvExtractor<TRecord>>? logger = null
    )
        : this(streamReader, logger, options: null)
    {
    }



    /// <summary>
    /// The single initialization path for <see cref="CsvExtractor{TRecord}"/>. Every other
    /// constructor chains into this one, so the shared fields are assigned in exactly one place.
    /// </summary>
    /// <param name="streamReader">The <see cref="StreamReader"/> to read CSV data from.</param>
    /// <param name="logger">
    /// The logger to use, or <c>null</c> for <see cref="NullLogger.Instance"/>.
    /// </param>
    /// <exception cref="ArgumentNullException">
    /// <paramref name="streamReader"/> is <c>null</c>.
    /// </exception>
    /// <param name="options">
    /// The options record forwarded to the base constructor, which applies the inherited
    /// <see cref="ExtractorOptions"/> settings before this class applies its own; <c>null</c> keeps the defaults.
    /// </param>
    private CsvExtractor
    (
        StreamReader streamReader,
        ILogger? logger,
        CsvExtractorOptions<TRecord>? options
    )
        : base(options)
    {
        _reader = streamReader ?? throw new ArgumentNullException(nameof(streamReader));
        _logger = logger ?? NullLogger.Instance;
    }



    /// <summary>
    /// Initializes a new instance of the <see cref="CsvExtractor{TRecord}"/> class configured from
    /// an options record.
    /// </summary>
    /// <param name="streamReader">The <see cref="StreamReader"/> to read CSV data from.</param>
    /// <param name="options">
    /// The configuration to apply. When <c>null</c>, the documented defaults apply.
    /// </param>
    /// <param name="logger">
    /// An optional logger instance for diagnostic output. When <c>null</c> — or omitted —
    /// <see cref="NullLogger.Instance"/> is used and logging is disabled.
    /// </param>
    /// <exception cref="ArgumentNullException">
    /// <paramref name="streamReader"/> is <c>null</c>.
    /// </exception>
    /// <exception cref="ArgumentException">
    /// <paramref name="options"/> sets both <c>Schema</c> and a non-empty <c>ColumnMaps</c>, or its
    /// <c>Schema</c> was built for a record type other than <typeparamref name="TRecord"/>, or its dialect
    /// cannot be parsed: an empty <c>Delimiter</c>, a <c>Delimiter</c> that contains a line ending, the
    /// <c>Quote</c> or the <c>Escape</c> character, or consists only of spaces, or a <c>Quote</c> or
    /// <c>Escape</c> that is a line ending or a space.
    /// </exception>
    [RequiresUnreferencedCode("CsvExtractor binds records by reflection over TRecord and any discriminator-mapped type, beyond what DynamicallyAccessedMembers can express (collection types created at run time, constructor parameters). The library is not trim/NativeAOT safe.")]
    public CsvExtractor
    (
        StreamReader streamReader,
        CsvExtractorOptions<TRecord>? options,
        ILogger<CsvExtractor<TRecord>>? logger = null
    )
        : this(streamReader, logger, options)
    {
        ApplyOptions(options);
    }



    /// <summary>
    /// Copies <paramref name="options"/> onto this instance. A <c>null</c> options object leaves
    /// every property at its default.
    /// </summary>
    /// <param name="options">The configuration to apply, or <c>null</c>.</param>
    /// <exception cref="ArgumentException">
    /// <paramref name="options"/> holds an invalid combination or value (see the message for the option at fault).
    /// </exception>
    internal void ApplyOptions(CsvExtractorOptions<TRecord>? options)
    {
        if (options is null)
        {
            return;
        }

        CsvSchema.ValidateOptions(options.Schema, options.ColumnMaps, typeof(TRecord), nameof(options));
        ValidateOptionValues(options);

        _allowComments = options.AllowComments;
        _comment = options.Comment;
        _delimiter = options.Delimiter;
        _escape = options.Escape;
        _hasHeaderRecord = options.HasHeaderRecord;
        _ignoreBlankLines = options.IgnoreBlankLines;
        _leaveOpen = options.LeaveOpen;
        _quote = options.Quote;
        _trimOptions = options.TrimOptions;
        _culture = options.Culture;
        _columnMaps = options.ColumnMaps;
        _schema = options.Schema;
        _discriminator = options.Discriminator;
        _validators = options.Validators;
        _onValidationFailure = options.OnValidationFailure;
        _invalidRecordHandler = options.InvalidRecordHandler;
        _initialRecordIndex = options.InitialRecordIndex;
    }



    // Rejects option values the parser would otherwise fail on mid-enumeration with an error that does
    // not name the option (an empty Delimiter is an IndexOutOfRangeException; a dialect the engine
    // cannot parse is the engine's own exception, #986; a name-based Discriminator without a header row
    // fails on the first row with a CsvDataException, #987).
    internal static void ValidateOptionValues(CsvExtractorOptions<TRecord> options)
    {
        if (string.IsNullOrEmpty(options.Delimiter))
        {
            throw new ArgumentException("Delimiter must not be null or empty.", nameof(options));
        }

        CsvDialect.Validate(options.Delimiter, options.Quote, options.Escape, newLine: null, nameof(options));

        if (options.Discriminator is { ColumnName: null, ColumnIndex: < 0 })
        {
            throw new ArgumentException("A Discriminator that selects its column by ColumnIndex requires a non-negative ColumnIndex.", nameof(options));
        }

        if (options.Discriminator is { ColumnName: not null } && !options.HasHeaderRecord)
        {
            throw new ArgumentException
            (
                "A Discriminator that selects its column by ColumnName requires HasHeaderRecord = true; use ColumnIndex without a header row.",
                nameof(options)
            );
        }
    }



    private bool _allowComments;

    /// <summary>Gets or sets a value indicating whether comment lines are allowed.</summary>
    public bool AllowComments { get => _allowComments; [Obsolete("Configure AllowComments through CsvExtractorOptions<TRecord> passed to the constructor instead. This setter will be removed in a future release.")] set => _allowComments = value; }



    /// <summary>
    /// Gets or sets a callback invoked when the underlying parser detects bad data.
    /// Use this to log, count, or quarantine bad records as they're encountered.
    /// </summary>
    /// <remarks>
    /// When <c>null</c> (the default), bad data is silently counted via
    /// <see cref="CsvExtractorProgress.CurrentBadDataCount"/> but not logged — the
    /// library deliberately does not write CSV record contents to your logger,
    /// since CSV records frequently contain PII. Wire this to your logger if you
    /// want diagnostic output, e.g.:
    /// <code>
    /// extractor.BadDataFound = info => _logger.LogDebug("Bad CSV data on line {Line}: {Field}", info.LineNumber, info.Field);
    /// </code>
    /// Extraction always continues after a bad-data event. To abort, throw from
    /// the callback or trip the <see cref="System.Threading.CancellationToken"/>
    /// passed to <c>ExtractAsync</c>.
    /// </remarks>
    [Obsolete("Deprecated in favor of the unified ErrorPolicy for failure handling. This observation callback still fires (and CurrentBadDataCount still counts) when the parser reports malformed data; bad data remains tolerated, while parse/type-conversion failures are governed by ErrorPolicy.")]
    public Action<CsvBadDataInfo>? BadDataFound { get; set; }



    /// <summary>
    /// Gets or sets a callback invoked when the underlying parser raises a
    /// recoverable parse exception (typically a type-conversion failure on a
    /// specific field). Use this to log, count, or send to telemetry.
    /// <see cref="CsvReadingExceptionInfo.Exception"/> is a <see cref="CsvDataException"/>.
    /// </summary>
    /// <remarks>
    /// When <c>null</c> (the default), the exception is not logged by the library.
    /// This hook is for observation only. <see cref="ExtractorBase{TSource, TProgress}.ErrorPolicy"/>
    /// decides skip-vs-abort: under the default fail-fast policy the exception propagates out of
    /// <c>ExtractAsync</c>; a <c>Skip</c> policy drops the row and extraction continues.
    /// <code>
    /// extractor.ReadingExceptionOccurred = info =>
    ///     _logger.LogDebug(info.Exception, "Parse error on line {Line} column {Col}: {Value}",
    ///         info.LineNumber, info.ColumnNumber, info.ColumnValue);
    /// </code>
    /// </remarks>
    [Obsolete("Deprecated in favor of the unified ErrorPolicy. Parse / type-conversion failures now route through HandleItemError so ErrorPolicy governs skip-vs-abort; ItemErrorContext.Exception carries the failure. This callback still fires for observation only.")]
    public Action<CsvReadingExceptionInfo>? ReadingExceptionOccurred { get; set; }



    private char _comment = '#';

    /// <summary>Gets or sets the character used to mark a comment line.</summary>
    public char Comment { get => _comment; [Obsolete("Configure Comment through CsvExtractorOptions<TRecord> passed to the constructor instead. This setter will be removed in a future release.")] set => _comment = value; }



    private string _delimiter = ",";

    /// <summary>Gets or sets the field delimiter. Default is <c>","</c>.</summary>
    /// <exception cref="ArgumentException">The value set is <see langword="null"/> or empty.</exception>
    public string Delimiter
    {
        get => _delimiter;
        [Obsolete("Configure Delimiter through CsvExtractorOptions<TRecord> passed to the constructor instead. This setter will be removed in a future release.")]
        set => _delimiter = string.IsNullOrEmpty(value)
            ? throw new ArgumentException("Delimiter must not be null or empty.", nameof(value))
            : value;
    }



    private char _escape = '"';

    /// <summary>Gets or sets the character used to escape the quote character within a field.</summary>
    public char Escape { get => _escape; [Obsolete("Configure Escape through CsvExtractorOptions<TRecord> passed to the constructor instead. This setter will be removed in a future release.")] set => _escape = value; }



    private Encoding _encoding = Encoding.UTF8;

    /// <summary>
    /// Gets or sets the encoding forwarded to the underlying parser configuration.
    /// </summary>
    /// <remarks>
    /// This value is informational only: it does <b>not</b> control how bytes are
    /// decoded into characters. Decoding happens inside the <see cref="StreamReader"/>
    /// supplied to the constructor, and that reader's <see cref="StreamReader.CurrentEncoding"/>
    /// is authoritative. To read a non-default encoding, construct the
    /// <see cref="StreamReader"/> with the encoding you want and ignore this property.
    /// </remarks>
    public Encoding Encoding { get => _encoding; [Obsolete("This property is inert - it never controlled how bytes are decoded or encoded. Construct the StreamReader with the encoding you want. This setter will be removed in a future release.")] set => _encoding = value; }



    private bool _hasHeaderRecord = true;

    /// <summary>Gets or sets a value indicating whether the CSV has a header record.</summary>
    public bool HasHeaderRecord { get => _hasHeaderRecord; [Obsolete("Configure HasHeaderRecord through CsvExtractorOptions<TRecord> passed to the constructor instead. This setter will be removed in a future release.")] set => _hasHeaderRecord = value; }



    private bool _ignoreBlankLines = true;

    /// <summary>Gets or sets a value indicating whether blank lines are skipped.</summary>
    public bool IgnoreBlankLines { get => _ignoreBlankLines; [Obsolete("Configure IgnoreBlankLines through CsvExtractorOptions<TRecord> passed to the constructor instead. This setter will be removed in a future release.")] set => _ignoreBlankLines = value; }



    private int _initialRecordIndex = 1;

    /// <summary>
    /// Gets or sets the 1-based index of the first line the parser will consume from
    /// the source. Lines before this index are read and discarded.
    /// </summary>
    /// <remarks>
    /// The line at <see cref="InitialRecordIndex"/> is treated as the <i>first line read</i>,
    /// not necessarily the first data row. When <see cref="HasHeaderRecord"/> is <c>true</c>,
    /// it becomes the header row (column names); when <see cref="HasHeaderRecord"/> is
    /// <c>false</c>, it becomes the first data row. Set this to skip metadata or banner
    /// lines that precede the header / data section. The skipped lines are discarded as raw
    /// text, not parsed as CSV, so blank lines, comment lines and quote characters in them have no effect
    /// and each counts as exactly one line (a quoted field cannot span a line break inside the skipped block).
    /// </remarks>
    /// <exception cref="ArgumentOutOfRangeException">value is less than 1.</exception>
    public int InitialRecordIndex
    {
        get => _initialRecordIndex;
        [Obsolete("Configure InitialRecordIndex through CsvExtractorOptions<TRecord> passed to the constructor instead. This setter will be removed in a future release.")]
        set
        {
            if (value < 1)
            {
                throw new ArgumentOutOfRangeException(nameof(value), value, "InitialRecordIndex must be 1 or greater.");
            }

            _initialRecordIndex = value;
        }
    }



    private bool _leaveOpen = true;

    /// <summary>
    /// Gets or sets a value indicating whether the underlying stream should be left open
    /// after the parser is disposed.
    /// </summary>
    /// <remarks>
    /// Defaults to <c>true</c> because the caller owns the <see cref="StreamReader"/>
    /// passed into the constructor.
    /// </remarks>
    public bool LeaveOpen { get => _leaveOpen; [Obsolete("Configure LeaveOpen through CsvExtractorOptions<TRecord> passed to the constructor instead. This setter will be removed in a future release.")] set => _leaveOpen = value; }



    private char _quote = '"';

    /// <summary>Gets or sets the quote character used to wrap fields.</summary>
    public char Quote { get => _quote; [Obsolete("Configure Quote through CsvExtractorOptions<TRecord> passed to the constructor instead. This setter will be removed in a future release.")] set => _quote = value; }



    private CsvTrimOptions _trimOptions = CsvTrimOptions.None;
    private CultureInfo? _culture;

    /// <summary>Gets or sets the trimming options applied while reading.</summary>
    public CsvTrimOptions TrimOptions { get => _trimOptions; [Obsolete("Configure TrimOptions through CsvExtractorOptions<TRecord> passed to the constructor instead. This setter will be removed in a future release.")] set => _trimOptions = value; }



    private IReadOnlyList<CsvColumnMap>? _columnMaps;

    /// <summary>
    /// Gets or sets a runtime column-map collection that overrides any
    /// <see cref="CsvColumnAttribute"/> / <see cref="CsvIgnoreAttribute"/> decorations
    /// on <typeparamref name="TRecord"/>.
    /// </summary>
    /// <remarks>
    /// Use this property when the CSV layout isn't known at compile time — for example
    /// when the column positions for a record type are loaded from configuration or a
    /// database "template" row. When non-null and non-empty, the runtime maps are the
    /// only source of property-to-column bindings; attribute-based mapping is bypassed.
    /// </remarks>
    public IReadOnlyList<CsvColumnMap>? ColumnMaps { get => _columnMaps; [Obsolete("Configure ColumnMaps through CsvExtractorOptions<TRecord> passed to the constructor instead. This setter will be removed in a future release.")] set => _columnMaps = FrozenColumnMaps.Freeze(value); }



    private CsvSchema? _schema;

    /// <summary>
    /// Gets the code-first schema supplied through <see cref="CsvExtractorOptions{TRecord}.Schema"/>, or
    /// <see langword="null"/> when mapping is driven by <see cref="ColumnMaps"/> or attributes.
    /// </summary>
    public CsvSchema? Schema => _schema;



    private CsvDiscriminator<TRecord>? _discriminator;

    /// <summary>
    /// When set, each row is bound to a concrete record type chosen by a discriminator column, so a
    /// single file can mix multiple <typeparamref name="TRecord"/> shapes. Build one with
    /// <see cref="CsvDiscriminatorBuilder{TBase}"/> (trim/AOT-safe). When set, missing trailing fields
    /// are tolerated so narrower row shapes bind cleanly, and an unmapped discriminator value is handled
    /// per <see cref="CsvDiscriminator{TBase}.UnknownDiscriminator"/>.
    /// </summary>
    /// <remarks>
    /// A discriminator that selects its column by <see cref="CsvDiscriminator{TBase}.ColumnName"/> needs
    /// <see cref="HasHeaderRecord"/>, and one that selects it by <see cref="CsvDiscriminator{TBase}.ColumnIndex"/>
    /// needs a non-negative index. The options constructor rejects either mistake; when the deprecated
    /// setters make it, extraction throws <see cref="InvalidOperationException"/> before it reads anything.
    /// </remarks>
    public CsvDiscriminator<TRecord>? Discriminator { get => _discriminator; [Obsolete("Configure Discriminator through CsvExtractorOptions<TRecord> passed to the constructor instead. This setter will be removed in a future release.")] set => _discriminator = value; }



    private IReadOnlyList<CsvValidator<TRecord>>? _validators;

    /// <summary>
    /// Optional per-record validators run after each row is bound. A record that fails one or more of
    /// them is counted in <see cref="CsvExtractorProgress.CurrentInvalidItemCount"/>, passed to
    /// <see cref="InvalidRecordHandler"/>, and then handled per <see cref="OnValidationFailure"/>.
    /// </summary>
    public IReadOnlyList<CsvValidator<TRecord>>? Validators { get => _validators; [Obsolete("Configure Validators through CsvExtractorOptions<TRecord> passed to the constructor instead. This setter will be removed in a future release.")] set => _validators = value; }



    private CsvValidationFailureAction _onValidationFailure = CsvValidationFailureAction.Stop;

    /// <summary>
    /// How a record that fails validation is handled. Defaults to <see cref="CsvValidationFailureAction.Stop"/>
    /// (the first invalid record raises a <see cref="CsvValidationException"/>).
    /// </summary>
    public CsvValidationFailureAction OnValidationFailure { get => _onValidationFailure; [Obsolete("Configure OnValidationFailure through CsvExtractorOptions<TRecord> passed to the constructor instead. This setter will be removed in a future release.")] set => _onValidationFailure = value; }



    private Action<CsvInvalidRecord<TRecord>>? _invalidRecordHandler;

    /// <summary>
    /// Optional callback invoked for each record that fails validation, before <see cref="OnValidationFailure"/>
    /// is applied. Use it to log or quarantine invalid rows.
    /// </summary>
    public Action<CsvInvalidRecord<TRecord>>? InvalidRecordHandler { get => _invalidRecordHandler; [Obsolete("Configure InvalidRecordHandler through CsvExtractorOptions<TRecord> passed to the constructor instead. This setter will be removed in a future release.")] set => _invalidRecordHandler = value; }



    /// <summary>
    /// Gets or sets the number of records to skip before yielding results.
    /// This is an alias for <see cref="ExtractorBase{TSource,TProgress}.SkipItemCount"/>.
    /// </summary>
    public int SkipRecordCount
    {
        get => SkipItemCount;
        [Obsolete("Configure SkipItemCount through CsvExtractorOptions<TRecord> passed to the constructor instead. This setter will be removed in a future release.")]
        set => SkipItemCount = value;
    }



    /// <summary>
    /// Gets or sets the maximum number of records to extract.
    /// This is an alias for <see cref="ExtractorBase{TSource,TProgress}.MaximumItemCount"/>.
    /// </summary>
    public int MaxRecordCount
    {
        get => MaximumItemCount;
        [Obsolete("Configure MaximumItemCount through CsvExtractorOptions<TRecord> passed to the constructor instead. This setter will be removed in a future release.")]
        set => MaximumItemCount = value;
    }



    private CsvReadSettings BuildReadSettings() =>
        new
        (
            _culture ?? CultureInfo.CurrentCulture,
            AllowComments,
            Comment,
            Delimiter,
            Escape,
            Encoding,
            HasHeaderRecord,
            IgnoreBlankLines,
            Quote,
            TrimOptions,
            Discriminator is not null
        );



    private CsvHelperRecordReader CreateRecordReader()
    {
#pragma warning disable CS0618 // ErrorPolicy supersedes the decision; the callback is read for observation only.
        var callerBadDataFound = BadDataFound;
#pragma warning restore CS0618

        var recordReader = new CsvHelperRecordReader
        (
            _reader,
            BuildReadSettings(),
            LeaveOpen,
            _preambleLineCount,
            info =>
            {
                _ = Interlocked.Increment(ref _currentBadDataCount);
                if (callerBadDataFound is null)
                {
                    return;
                }

                try
                {
                    callerBadDataFound(info);
                }
#pragma warning disable CA1031 // Any exception from the caller's callback is captured and rethrown unwrapped by the read loop.
                catch (Exception ex)
#pragma warning restore CA1031
                {
                    _badDataCallbackException ??= ExceptionDispatchInfo.Capture(ex);
                }
            },
            // Fire the deprecated observation callback; the failure is then raised out of the read
            // call, where the extract loop routes it through the ErrorPolicy (which owns the
            // skip-vs-abort decision).
#pragma warning disable CS0618 // observation-only; ErrorPolicy owns the decision.
            info => ReadingExceptionOccurred?.Invoke(info)
#pragma warning restore CS0618
        );

        RegisterLayouts(recordReader, _schema?.Columns ?? (ColumnMaps is { Count: > 0 } ? ColumnMaps : null));

        return recordReader;
    }



    // Registers the run's layouts with the library's binder (#931), which binds every record shape.
    [UnconditionalSuppressMessage("Trimming", "IL2026", Justification = "Reached only through a CsvExtractor instance, whose public constructors carry [RequiresUnreferencedCode]; TRecord is annotated with PublicProperties and the layouts reflect only public properties.")]
    private void RegisterLayouts(CsvHelperRecordReader recordReader, IReadOnlyList<CsvColumnMap>? columns)
    {
        var recordBinding = CsvRecordBindings.For(typeof(TRecord), columns);
        var typeBindings = Discriminator?.GetBindings() ?? Array.Empty<KeyValuePair<Type, CsvRecordBinding?>>();

        recordReader.RegisterBindings(recordBinding, typeBindings);
    }



    /// <inheritdoc />
    [SuppressMessage("Design", "MA0051:Method is too long", Justification = "Cohesive async extraction loop — the per-row read / error-policy / yield flow cannot be split across the yield boundary without hurting readability.")]
    protected override async IAsyncEnumerable<TRecord> ExtractWorkerAsync
    (
        [EnumeratorCancellation] CancellationToken token
    )
    {
        CsvLogMessages.StartingOperation(_logger, OperationName, null);

        ResetRunCounters();

        // Observe a token cancelled before the run before touching the caller's reader.
        token.ThrowIfCancellationRequested();

        EnsureDiscriminatorFitsTheDialect();

        await SkipPreambleAsync(token).ConfigureAwait(false);

        using var recordReader = CreateRecordReader();

        await PrepareReaderAsync(recordReader, token).ConfigureAwait(false);

        // Manual ReadAsync / GetRecord loop instead of GetRecordsAsync so we can check
        // MaximumItemCount BEFORE materializing the next row. With GetRecordsAsync the
        // (N+1)th row would be parsed and type-converted (firing BadDataFound and
        // ReadingExceptionOccurred for it) before the limit check could stop us.
        while (true)
        {
            token.ThrowIfCancellationRequested();

            if (CurrentItemCount >= MaximumItemCount)
            {
                CsvLogMessages.ReachedMaximumItemCount(_logger, MaximumItemCount, null);
                yield break;
            }

            bool hasRow;
            try
            {
                hasRow = await recordReader.ReadAsync().ConfigureAwait(false);
            }
            catch (CsvDataException error) when (recordReader.Raised(error))
            {
                RethrowBadDataCallbackException();

                // Parse-level failure while reading the raw row. Route through the
                // ErrorPolicy so it governs the same skip-vs-abort decision as a
                // mapping failure below. Callers see the library's exception, never the parser's.
                if (RouteItemError(recordReader, error) == ItemErrorAction.Abort)
                {
                    throw;
                }

                continue;
            }

            RethrowBadDataCallbackException();

            // Update on end of input too: the parser consumes trailing blank lines while looking for a
            // record, and CurrentLineNumber counts every physical line (#947).
            UpdateLineNumber(recordReader);

            if (!hasRow)
            {
                break;
            }

            TRecord? record;
            bool unknownSkip;
            try
            {
                if (Discriminator is not null)
                {
                    record = GetDiscriminatedRecord(recordReader, out unknownSkip);
                }
                else
                {
                    record = recordReader.GetRecord<TRecord>();
                    unknownSkip = false;
                }
            }
            catch (CsvDataException error) when (recordReader.Raised(error))
            {
                RethrowBadDataCallbackException();

                // Type-conversion / mapping failure. The ErrorPolicy owns skip-vs-abort:
                // Skip continues to the next row (CurrentErrorItemCount++); the default
                // fail-fast policy aborts with the library's exception (#797).
                if (RouteItemError(recordReader, error) == ItemErrorAction.Abort)
                {
                    throw;
                }

                continue;
            }

            RethrowBadDataCallbackException();

            if (unknownSkip)
            {
                // An unmapped discriminator value under CsvDiscriminatorAction.Skip: count as
                // skipped so totals reconcile, then move on. (Throw surfaces as an exception
                // from GetDiscriminatedRecord; YieldAsBase returns a bound base record.)
                IncrementCurrentSkippedItemCount();
                CsvLogMessages.SkippedUnmappedRecord(_logger, CurrentSkippedItemCount, null);
                continue;
            }

            if (record is null)
            {
                // Defensive: the binder does not return null for a class record today,
                // but if a row ever binds to null, count it as skipped so totals
                // reconcile against the raw row count instead of silently dropping
                // the row.
                IncrementCurrentSkippedItemCount();
                CsvLogMessages.SkippedNullRecord(_logger, CurrentSkippedItemCount, null);
                continue;
            }

            if (!TryValidate(record, out var invalid))
            {
                _ = Interlocked.Increment(ref _currentInvalidItemCount);
                InvalidRecordHandler?.Invoke(invalid);

                if (OnValidationFailure == CsvValidationFailureAction.Skip)
                {
                    continue;
                }

                if (OnValidationFailure == CsvValidationFailureAction.Stop)
                {
                    throw new CsvValidationException(invalid.LineNumber, invalid.Failures);
                }

                // Continue: fall through and yield the invalid record anyway.
            }

            IncrementCurrentItemCount();
            CsvLogMessages.ExtractedItem(_logger, CurrentItemCount, null);

            yield return record;
        }

        CsvLogMessages.ExtractionCompleted(_logger, CurrentItemCount, CurrentSkippedItemCount, null);
    }



    // Routes a failed row through the base ErrorPolicy and returns its decision. On Skip,
    // HandleItemError has already incremented CurrentErrorItemCount; the caller re-throws
    // on Abort so the stack is preserved. The ItemErrorContext ordinal is the parser's physical
    // line number (RawRow), not a record ordinal: a CSV row can span several lines, and the line is
    // what a caller needs to find the row in the source. CsvExtractorProgress.CurrentLineNumber and
    // CsvBadDataInfo use the same numbering.
    private ItemErrorAction RouteItemError(ICsvRecordReader recordReader, Exception exception)
    {
        var rawRow = recordReader.RawRecord;
        return HandleItemError(new ItemErrorContext(recordReader.LineNumber, exception, () => rawRow));
    }



    // Discards the lines before InitialRecordIndex (1-based) on the raw reader, before the CSV parser
    // sees them: banner text is not CSV, so a blank line, a comment line or a stray quote in it must
    // not be interpreted (a blank line would swallow the next record, a quote the rest of the file).
    private async Task SkipPreambleAsync(CancellationToken token)
    {
        _preambleLineCount = 0;

        while (_preambleLineCount < InitialRecordIndex - 1)
        {
            // Stryker disable once Statement : on net7.0+ (the TFM Stryker runs) ReadLineAsync(token) observes the cancellation itself; the check matters on the older TFMs, where A_pre_cancelled_token_consumes_nothing_from_the_reader covers it
            token.ThrowIfCancellationRequested();

            // Stryker disable once Boolean : ConfigureAwait only changes which context the continuation resumes on; no test or caller of this library-internal await can observe it
#if NET7_0_OR_GREATER
            var line = await _reader.ReadLineAsync(token).ConfigureAwait(false);
#else
            var line = await _reader.ReadLineAsync().ConfigureAwait(false);
#endif
            if (line is null)
            {
                break;
            }

            _preambleLineCount++;
            CsvLogMessages.IgnoredRow(_logger, _preambleLineCount, null);
        }

        Volatile.Write(ref _currentLineNumber, _preambleLineCount);
    }



    private async Task PrepareReaderAsync(ICsvRecordReader recordReader, CancellationToken token)
    {
        try
        {
            // Read the header record if present.
            if (HasHeaderRecord)
            {
                // Stryker disable once Boolean : ConfigureAwait only changes which context the continuation resumes on; no test or caller of this library-internal await can observe it
                var hasHeaderRow = await recordReader.ReadAsync().ConfigureAwait(false);
                if (hasHeaderRow)
                {
                    UpdateLineNumber(recordReader);
                    recordReader.ReadHeader();
                    RethrowBadDataCallbackException();
                    recordReader.ValidateHeader<TRecord>();
                    EnsureDiscriminatorColumnInHeader(recordReader);
                }
            }

            // Honour SkipItemCount.
            while (CurrentSkippedItemCount < SkipItemCount)
            {
                token.ThrowIfCancellationRequested();

                // Stryker disable once Boolean : ConfigureAwait only changes which context the continuation resumes on; no test or caller of this library-internal await can observe it
                var hasRow = await recordReader.ReadAsync().ConfigureAwait(false);
                if (!hasRow)
                {
                    break;
                }

                UpdateLineNumber(recordReader);
                IncrementCurrentSkippedItemCount();
                CsvLogMessages.SkippedItem(_logger, CurrentSkippedItemCount, SkipItemCount, null);
            }
        }
        catch (CsvDataException error) when (recordReader.Raised(error))
        {
            // A header or skipped-row failure is fatal (ErrorPolicy governs data rows only), and the
            // caller sees the library's exception, never the parser's (#797).
            RethrowBadDataCallbackException();
            throw;
        }
    }



    // A name-based Discriminator whose column is missing from the header would otherwise read null for
    // every row and treat each one as an unknown discriminator value (the whole file skipped under
    // CsvDiscriminatorAction.Skip, a misleading "value ''" error under Throw).
    private void EnsureDiscriminatorColumnInHeader(ICsvRecordReader recordReader)
    {
        if (Discriminator is not { ColumnName: { } columnName })
        {
            return;
        }

        if (!recordReader.HasColumn(columnName))
        {
            throw new InvalidOperationException
            (
                $"The discriminator column '{columnName}' was not found in the header record."
            );
        }
    }



    // The deprecated setters can pair a Discriminator with a dialect the options constructor rejects
    // (ValidateOptionValues), so the run checks the pair again before it reads anything (#987).
    private void EnsureDiscriminatorFitsTheDialect()
    {
        if (Discriminator is { ColumnName: null, ColumnIndex: < 0 })
        {
            throw new InvalidOperationException("A Discriminator that selects its column by ColumnIndex requires a non-negative ColumnIndex.");
        }

        if (Discriminator is { ColumnName: not null } && !HasHeaderRecord)
        {
            throw new InvalidOperationException
            (
                "A Discriminator that selects its column by ColumnName requires HasHeaderRecord = true; use ColumnIndex without a header row."
            );
        }
    }



    // Rethrows, unwrapped, an exception the caller's BadDataFound callback threw (the documented way to
    // abort extraction), so it is not routed through ErrorPolicy as an ordinary bad row.
    private void RethrowBadDataCallbackException()
    {
        var captured = _badDataCallbackException;
        if (captured is null)
        {
            return;
        }

        _badDataCallbackException = null;
        captured.Throw();
    }



    private void UpdateLineNumber(ICsvRecordReader recordReader)
    {
        // Use Volatile.Write so the timer thread that calls CreateProgressReport
        // (which uses Volatile.Read on this field) sees a consistent snapshot.
        Volatile.Write(ref _currentLineNumber, recordReader.LineNumber);
    }



    [UnconditionalSuppressMessage("Trimming", "IL2026", Justification = "TRecord is annotated with PublicProperties; the binder reflects only public properties of TRecord and of the discriminator's mapped types.")]
    [UnconditionalSuppressMessage("AOT", "IL3050", Justification = "TRecord is annotated with PublicProperties; the binder reflects only public properties of TRecord and of the discriminator's mapped types.")]
    // Reads the discriminator field for the current row, resolves the concrete type, and binds the
    // record to it. Type-conversion failures surface as the parser's exception (translated and routed through ErrorPolicy
    // by the caller). An unmapped value follows Discriminator.UnknownDiscriminator: Skip returns
    // (default, true); YieldAsBase binds to TRecord; Throw raises a hard error that bypasses ErrorPolicy.
    private TRecord? GetDiscriminatedRecord(ICsvRecordReader recordReader, out bool skip)
    {
        skip = false;
        var discriminator = Discriminator!;

        var value = discriminator.ColumnName is not null
            ? recordReader.GetField(discriminator.ColumnName)
            : recordReader.GetField(discriminator.ColumnIndex);

        if (value is not null && discriminator.TryResolveType(value, out var type))
        {
            return (TRecord?)recordReader.GetRecord(type);
        }

        switch (discriminator.UnknownDiscriminator)
        {
            case CsvDiscriminatorAction.Skip:
                // Stryker disable once Boolean : with skip left false the caller gets a null record, which its null-record branch counts and skips the same way
                skip = true;
                return default;

            case CsvDiscriminatorAction.YieldAsBase:
                return recordReader.GetRecord<TRecord>();

            default:
                throw new InvalidOperationException
                (
                    $"No record type is mapped for discriminator value '{value}'."
                );
        }
    }
    /// <summary>
    /// Zeroes the CSV-specific per-run counters so a reused instance starts every run from zero,
    /// matching the base class counters, instead of accumulating across runs.
    /// </summary>
    private void ResetRunCounters()
    {
        // Stryker disable once Statement : SkipPreambleAsync runs straight after this reset and always writes the line number
        Volatile.Write(ref _currentLineNumber, 0);
        Volatile.Write(ref _currentBadDataCount, 0);
        Volatile.Write(ref _currentInvalidItemCount, 0);
        _badDataCallbackException = null;
    }



    /// <inheritdoc />
    protected override CsvExtractorProgress CreateProgressReport() =>
        new
        (
            CurrentItemCount,
            CurrentSkippedItemCount,
            Volatile.Read(ref _currentLineNumber),
            Volatile.Read(ref _currentBadDataCount),
            CurrentErrorItemCount,
            Volatile.Read(ref _currentInvalidItemCount)
        )
        {
            // The base class tracks the run's start; without these the report's ItemsPerSecond
            // is always 0 and EstimatedRemaining always null (#806).
            StartedAt = StartedAt,
            Elapsed = Elapsed,
        };



    // Runs every configured validator against the bound record, aggregating failures. Returns true
    // when the record is valid (or no validators are configured); otherwise false with the failure
    // detail. The line number is the source row the record was read from.
    private bool TryValidate(TRecord record, [NotNullWhen(false)] out CsvInvalidRecord<TRecord>? invalid)
    {
        invalid = null;

        var validators = Validators;
        if (validators is null || validators.Count == 0)
        {
            return true;
        }

        List<string>? failures = null;
        foreach (var validator in validators)
        {
            var result = validator(record);
            if (!result.IsValid)
            {
                failures ??= new List<string>();
                // Failures is non-nullable, but a validator can still return `with { Failures = null! }`;
                // skip it rather than throw from AddRange.
                // ReSharper disable once ConditionIsAlwaysTrueOrFalseAccordingToNullableAPIContract
                if (result.Failures is not null)
                {
                    failures.AddRange(result.Failures);
                }
            }
        }

        if (failures is null)
        {
            return true;
        }

        // Hand the record a snapshot, not the live list, so a handler can't mutate what a later
        // observer (or the CsvValidationException) sees.
        invalid = new CsvInvalidRecord<TRecord>(record, Volatile.Read(ref _currentLineNumber), failures.ToArray());
        return false;
    }
}
