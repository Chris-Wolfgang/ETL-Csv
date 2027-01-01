using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.IO;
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
/// Loads records of type <typeparamref name="TRecord"/> into a CSV stream.
/// </summary>
/// <typeparam name="TRecord">The type of records to load. Must be <c>notnull</c>.</typeparam>
/// <remarks>
/// <c>LoadAsync</c> can throw: <see cref="CsvValidationException"/> when a record fails a validator and
/// <c>OnValidationFailure</c> is <see cref="CsvValidationFailureAction.Stop"/> (the default);
/// <see cref="InvalidOperationException"/> for a record whose runtime type is not mapped when the
/// discriminator's <c>OnUnknown</c> is <see cref="CsvDiscriminatorAction.Throw"/>, or when the header or a
/// record needs the column layout of a type that implements <see cref="System.Collections.IEnumerable"/> (a
/// setup error the inherited <c>ErrorPolicy</c> never sees); and <see cref="CsvDataException"/>
/// (<see cref="CsvDataErrorKind.Write"/>) when a record cannot be written and the <c>ErrorPolicy</c> aborts
/// (the default). See <see cref="CsvLoaderOptions{TRecord}"/> for how the policy applies.
/// </remarks>
/// <example>
/// <code>
/// using var writer = new StreamWriter("people.csv");
/// var loader = new CsvLoader&lt;Person&gt;(writer);
/// await loader.LoadAsync(items, cancellationToken);
/// </code>
/// </example>
public sealed class CsvLoader<[DynamicallyAccessedMembers(DynamicallyAccessedMemberTypes.PublicProperties)] TRecord>
    : LoaderBase<TRecord, CsvLoaderProgress>
    where TRecord : notnull
{
    private static readonly string OperationName = $"CSV loading of {typeof(TRecord).Name}";

    private readonly StreamWriter _writer;
    private readonly ILogger _logger;

    private int _currentLineNumber;
    private int _currentInvalidItemCount;
    private int _currentInputOrdinal;
    private int _pendingFieldLineBreaks;



    /// <summary>
    /// Initializes a new instance of the <see cref="CsvLoader{TRecord}"/> class.
    /// </summary>
    /// <remarks>
    /// Retained for binary compatibility with assemblies compiled before the optional-logger overload existed:
    /// <c>new CsvLoader&lt;T&gt;(streamWriter)</c> in such an assembly is bound to this exact signature, and removing it
    /// would fail at runtime with <see cref="MissingMethodException"/> with no compile-time signal. Hidden from IntelliSense;
    /// source code binds here too, so nothing changes for callers. New code has no reason to name this overload.
    /// </remarks>
    /// <param name="streamWriter">The <see cref="StreamWriter"/> to write CSV data to.</param>
    /// <exception cref="ArgumentNullException"><paramref name="streamWriter"/> is <c>null</c>.</exception>
    [EditorBrowsable(EditorBrowsableState.Never)]
    [RequiresUnreferencedCode("CsvLoader writes records by reflection over TRecord and each record's runtime type, beyond what DynamicallyAccessedMembers can express (collection-typed members, types chosen by a discriminator). The library is not trim/NativeAOT safe.")]
    public CsvLoader
    (
        StreamWriter streamWriter
    )
        : this(streamWriter, logger: null, options: null)
    {
    }



    /// <summary>
    /// Initializes a new instance of the <see cref="CsvLoader{TRecord}"/> class with diagnostic logging.
    /// </summary>
    /// <param name="streamWriter">The <see cref="StreamWriter"/> to write CSV data to.</param>
    /// <param name="logger">
    /// An optional logger instance for diagnostic output. When <c>null</c> — or omitted —
    /// <see cref="NullLogger.Instance"/> is used and logging is disabled.
    /// </param>
    /// <exception cref="ArgumentNullException">
    /// <paramref name="streamWriter"/> is <c>null</c>.
    /// </exception>
    [RequiresUnreferencedCode("CsvLoader writes records by reflection over TRecord and each record's runtime type, beyond what DynamicallyAccessedMembers can express (collection-typed members, types chosen by a discriminator). The library is not trim/NativeAOT safe.")]
    public CsvLoader
    (
        StreamWriter streamWriter,
        ILogger<CsvLoader<TRecord>>? logger = null
    )
        : this(streamWriter, logger, options: null)
    {
    }



    /// <summary>
    /// The single initialization path for <see cref="CsvLoader{TRecord}"/>. Every other
    /// constructor chains into this one, so the shared fields are assigned in exactly one place.
    /// </summary>
    /// <param name="streamWriter">The <see cref="StreamWriter"/> to write CSV data to.</param>
    /// <param name="logger">
    /// The logger to use, or <c>null</c> for <see cref="NullLogger.Instance"/>.
    /// </param>
    /// <exception cref="ArgumentNullException">
    /// <paramref name="streamWriter"/> is <c>null</c>.
    /// </exception>
    /// <param name="options">
    /// The options record forwarded to the base constructor, which applies the inherited
    /// <see cref="LoaderOptions"/> settings before this class applies its own; <c>null</c> keeps the defaults.
    /// </param>
    private CsvLoader
    (
        StreamWriter streamWriter,
        ILogger? logger,
        CsvLoaderOptions<TRecord>? options
    )
        : base(options)
    {
        _writer = streamWriter ?? throw new ArgumentNullException(nameof(streamWriter));
        _logger = logger ?? NullLogger.Instance;
    }



    /// <summary>
    /// Initializes a new instance of the <see cref="CsvLoader{TRecord}"/> class configured from an
    /// options record.
    /// </summary>
    /// <param name="streamWriter">The <see cref="StreamWriter"/> to write CSV data to.</param>
    /// <param name="options">
    /// The configuration to apply. When <c>null</c>, the documented defaults apply.
    /// </param>
    /// <param name="logger">
    /// An optional logger instance for diagnostic output. When <c>null</c> — or omitted —
    /// <see cref="NullLogger.Instance"/> is used and logging is disabled.
    /// </param>
    /// <exception cref="ArgumentNullException">
    /// <paramref name="streamWriter"/> is <c>null</c>.
    /// </exception>
    /// <exception cref="ArgumentException">
    /// <paramref name="options"/> sets both <c>Schema</c> and a non-empty <c>ColumnMaps</c>, or its
    /// <c>Schema</c> was built for a record type other than <typeparamref name="TRecord"/>, or its dialect
    /// cannot be written: an empty <c>Delimiter</c> or <c>NewLine</c>, a <c>Delimiter</c> that contains a
    /// line ending, the <c>Quote</c> or the <c>Escape</c> character, consists only of spaces, or equals
    /// <c>NewLine</c>, or a <c>Quote</c> or <c>Escape</c> that is a line ending, a space, or equals <c>NewLine</c>.
    /// </exception>
    [RequiresUnreferencedCode("CsvLoader writes records by reflection over TRecord and each record's runtime type, beyond what DynamicallyAccessedMembers can express (collection-typed members, types chosen by a discriminator). The library is not trim/NativeAOT safe.")]
    public CsvLoader
    (
        StreamWriter streamWriter,
        CsvLoaderOptions<TRecord>? options,
        ILogger<CsvLoader<TRecord>>? logger = null
    )
        : this(streamWriter, logger, options)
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
    internal void ApplyOptions(CsvLoaderOptions<TRecord>? options)
    {
        if (options is null)
        {
            return;
        }

        CsvSchema.ValidateOptions(options.Schema, options.ColumnMaps, typeof(TRecord), nameof(options));
        ValidateOptionValues(options);

        _delimiter = options.Delimiter;
        _escape = options.Escape;
        _hasHeaderRecord = options.HasHeaderRecord;
        _leaveOpen = options.LeaveOpen;
        _newLine = options.NewLine;
        _quote = options.Quote;
        _shouldQuote = options.ShouldQuote;
        _trimOptions = options.TrimOptions;
        _culture = options.Culture;
        _columnMaps = options.ColumnMaps;
        _schema = options.Schema;
        _discriminator = options.Discriminator;
        _validators = options.Validators;
        _onValidationFailure = options.OnValidationFailure;
        _invalidRecordHandler = options.InvalidRecordHandler;
        _isDryRun = options.IsDryRun;
    }



    // Rejects option values the writer would otherwise fail on at the first write with the engine's own
    // exception (#986), which does not name the option.
    internal static void ValidateOptionValues(CsvLoaderOptions<TRecord> options)
    {
        if (string.IsNullOrEmpty(options.Delimiter))
        {
            throw new ArgumentException("Delimiter must not be null or empty.", nameof(options));
        }

        if (string.IsNullOrEmpty(options.NewLine))
        {
            throw new ArgumentException("NewLine must not be null or empty.", nameof(options));
        }

        CsvDialect.Validate(options.Delimiter, options.Quote, options.Escape, options.NewLine, nameof(options));
    }



    private string _delimiter = ",";

    /// <summary>Gets or sets the field delimiter. Default is <c>","</c>.</summary>
    /// <exception cref="ArgumentException">The value set is <see langword="null"/> or empty.</exception>
    public string Delimiter
    {
        get => _delimiter;
        [Obsolete("Configure Delimiter through CsvLoaderOptions<TRecord> passed to the constructor instead. This setter will be removed in a future release.")]
        set => _delimiter = string.IsNullOrEmpty(value)
            ? throw new ArgumentException("Delimiter must not be null or empty.", nameof(value))
            : value;
    }



    private char _escape = '"';

    /// <summary>Gets or sets the character used to escape the quote character within a field.</summary>
    public char Escape { get => _escape; [Obsolete("Configure Escape through CsvLoaderOptions<TRecord> passed to the constructor instead. This setter will be removed in a future release.")] set => _escape = value; }



    private Encoding _encoding = Encoding.UTF8;

    /// <summary>
    /// Gets or sets the encoding recorded in the writer configuration.
    /// </summary>
    /// <remarks>
    /// This value is informational only: it does <b>not</b> control how characters are
    /// encoded into bytes on the output stream. Byte encoding is performed by the
    /// <see cref="StreamWriter"/> supplied to the constructor, and that writer's
    /// <see cref="StreamWriter.Encoding"/> is authoritative. To write a non-default
    /// encoding, construct the <see cref="StreamWriter"/> with the encoding you want
    /// and ignore this property.
    /// </remarks>
    public Encoding Encoding { get => _encoding; [Obsolete("This property is inert - it never controlled how bytes are decoded or encoded. Construct the StreamWriter with the encoding you want. This setter will be removed in a future release.")] set => _encoding = value; }



    private bool _hasHeaderRecord = true;

    /// <summary>Gets or sets a value indicating whether a header record should be written.</summary>
    public bool HasHeaderRecord { get => _hasHeaderRecord; [Obsolete("Configure HasHeaderRecord through CsvLoaderOptions<TRecord> passed to the constructor instead. This setter will be removed in a future release.")] set => _hasHeaderRecord = value; }



    private bool _leaveOpen = true;

    /// <summary>
    /// Gets or sets a value indicating whether the underlying stream should be left open
    /// after the writer is disposed.
    /// </summary>
    /// <remarks>
    /// Defaults to <c>true</c> because the caller owns the <see cref="StreamWriter"/>
    /// passed into the constructor.
    /// </remarks>
    public bool LeaveOpen { get => _leaveOpen; [Obsolete("Configure LeaveOpen through CsvLoaderOptions<TRecord> passed to the constructor instead. This setter will be removed in a future release.")] set => _leaveOpen = value; }



    private string _newLine = "\r\n";

    /// <summary>Gets or sets the line terminator written between records.</summary>
    /// <exception cref="ArgumentException">The value set is <see langword="null"/> or empty.</exception>
    public string NewLine
    {
        get => _newLine;
        [Obsolete("Configure NewLine through CsvLoaderOptions<TRecord> passed to the constructor instead. This setter will be removed in a future release.")]
        set => _newLine = string.IsNullOrEmpty(value)
            ? throw new ArgumentException("NewLine must not be null or empty.", nameof(value))
            : value;
    }



    private char _quote = '"';

    /// <summary>Gets or sets the quote character used to wrap fields when needed.</summary>
    public char Quote { get => _quote; [Obsolete("Configure Quote through CsvLoaderOptions<TRecord> passed to the constructor instead. This setter will be removed in a future release.")] set => _quote = value; }



    private Func<CsvShouldQuoteContext, bool>? _shouldQuote;

    /// <summary>
    /// Gets or sets a callback that decides whether a field should be quoted.
    /// When <c>null</c>, the default rule described on <see cref="CsvLoaderOptions{TRecord}.ShouldQuote"/> applies.
    /// </summary>
    public Func<CsvShouldQuoteContext, bool>? ShouldQuote { get => _shouldQuote; [Obsolete("Configure ShouldQuote through CsvLoaderOptions<TRecord> passed to the constructor instead. This setter will be removed in a future release.")] set => _shouldQuote = value; }



    private CsvTrimOptions _trimOptions = CsvTrimOptions.None;
    private CultureInfo? _culture;

    /// <summary>Gets or sets the trimming options applied while writing.</summary>
    /// <remarks>Only <see cref="CsvTrimOptions.Trim"/> applies when writing; see <see cref="CsvLoaderOptions{TRecord}.TrimOptions"/>.</remarks>
    public CsvTrimOptions TrimOptions { get => _trimOptions; [Obsolete("Configure TrimOptions through CsvLoaderOptions<TRecord> passed to the constructor instead. This setter will be removed in a future release.")] set => _trimOptions = value; }



    private IReadOnlyList<CsvColumnMap>? _columnMaps;

    /// <summary>
    /// Gets or sets a runtime column-map collection that overrides any
    /// <see cref="CsvColumnAttribute"/> / <see cref="CsvIgnoreAttribute"/> decorations
    /// on <typeparamref name="TRecord"/>.
    /// </summary>
    /// <remarks>
    /// Use this property when the CSV layout isn't known at compile time. When non-null
    /// and non-empty, the runtime maps are the only source of property-to-column
    /// bindings; attribute-based mapping is bypassed.
    /// </remarks>
    public IReadOnlyList<CsvColumnMap>? ColumnMaps { get => _columnMaps; [Obsolete("Configure ColumnMaps through CsvLoaderOptions<TRecord> passed to the constructor instead. This setter will be removed in a future release.")] set => _columnMaps = FrozenColumnMaps.Freeze(value); }



    private CsvSchema? _schema;

    /// <summary>
    /// Gets the code-first schema supplied through <see cref="CsvLoaderOptions{TRecord}.Schema"/>, or
    /// <see langword="null"/> when mapping is driven by <see cref="ColumnMaps"/> or attributes.
    /// </summary>
    public CsvSchema? Schema => _schema;



    private CsvDiscriminator<TRecord>? _discriminator;

    /// <summary>
    /// When set, each record is written using a per-type mapping chosen by its runtime type, so a
    /// single file can mix multiple <typeparamref name="TRecord"/> shapes — the write-side mirror of
    /// <see cref="CsvExtractor{TRecord}.Discriminator"/>. Build one with
    /// <see cref="CsvDiscriminatorBuilder{TBase}"/> (trim/AOT-safe). No header row is written while a
    /// discriminator is set (the shapes have no common header); a record whose runtime type is not
    /// mapped is handled per <see cref="CsvDiscriminator{TBase}.UnknownDiscriminator"/>. The discriminator
    /// value is not written for you: only the columns the concrete type maps are written, so map the
    /// discriminator column as a property of each concrete type if the file must round-trip.
    /// </summary>
    public CsvDiscriminator<TRecord>? Discriminator { get => _discriminator; [Obsolete("Configure Discriminator through CsvLoaderOptions<TRecord> passed to the constructor instead. This setter will be removed in a future release.")] set => _discriminator = value; }



    private IReadOnlyList<CsvValidator<TRecord>>? _validators;

    /// <summary>
    /// Optional per-record validators run before each record is written. A record that fails one or
    /// more of them is counted in <see cref="CsvLoaderProgress.CurrentInvalidItemCount"/>, passed to
    /// <see cref="InvalidRecordHandler"/>, and then handled per <see cref="OnValidationFailure"/>.
    /// </summary>
    public IReadOnlyList<CsvValidator<TRecord>>? Validators { get => _validators; [Obsolete("Configure Validators through CsvLoaderOptions<TRecord> passed to the constructor instead. This setter will be removed in a future release.")] set => _validators = value; }



    private CsvValidationFailureAction _onValidationFailure = CsvValidationFailureAction.Stop;

    /// <summary>
    /// How a record that fails validation is handled. Defaults to <see cref="CsvValidationFailureAction.Stop"/>
    /// (the first invalid record raises a <see cref="CsvValidationException"/>).
    /// </summary>
    public CsvValidationFailureAction OnValidationFailure { get => _onValidationFailure; [Obsolete("Configure OnValidationFailure through CsvLoaderOptions<TRecord> passed to the constructor instead. This setter will be removed in a future release.")] set => _onValidationFailure = value; }



    private Action<CsvInvalidRecord<TRecord>>? _invalidRecordHandler;

    /// <summary>
    /// Optional callback invoked for each record that fails validation, before <see cref="OnValidationFailure"/>
    /// is applied. Use it to log or quarantine invalid rows.
    /// </summary>
    public Action<CsvInvalidRecord<TRecord>>? InvalidRecordHandler { get => _invalidRecordHandler; [Obsolete("Configure InvalidRecordHandler through CsvLoaderOptions<TRecord> passed to the constructor instead. This setter will be removed in a future release.")] set => _invalidRecordHandler = value; }



    private bool _isDryRun;

    /// <summary>
    /// Gets or sets a value indicating whether the load runs as a dry run (the setter is deprecated;
    /// configure it through <see cref="CsvLoaderOptions{TRecord}"/>). When <c>true</c>,
    /// the loader enumerates the source and honors <see cref="LoaderBase{TDestination, TProgress}.SkipItemCount"/> /
    /// <see cref="LoaderBase{TDestination, TProgress}.MaximumItemCount"/>, increments progress counters, fires progress reports, and
    /// logs as a real load would — but writes nothing to the underlying writer (neither
    /// the header nor any records), so <see cref="CsvLoaderProgress.CurrentLineNumber"/> stays <c>0</c>.
    /// Use it to validate a pipeline against real data without producing output. Defaults to <c>false</c>.
    /// </summary>
    public bool IsDryRun { get => _isDryRun; [Obsolete("Configure IsDryRun through CsvLoaderOptions<TRecord> passed to the constructor instead. This setter will be removed in a future release.")] set => _isDryRun = value; }



    /// <summary>
    /// Gets or sets the number of records to skip before writing.
    /// This is an alias for <see cref="LoaderBase{TDestination,TProgress}.SkipItemCount"/>.
    /// </summary>
    public int SkipRecordCount
    {
        get => SkipItemCount;
        [Obsolete("Configure SkipItemCount through CsvLoaderOptions<TRecord> passed to the constructor instead. This setter will be removed in a future release.")]
        set => SkipItemCount = value;
    }



    /// <summary>
    /// Gets or sets the maximum number of records to write.
    /// This is an alias for <see cref="LoaderBase{TDestination,TProgress}.MaximumItemCount"/>.
    /// </summary>
    public int MaxRecordCount
    {
        get => MaximumItemCount;
        [Obsolete("Configure MaximumItemCount through CsvLoaderOptions<TRecord> passed to the constructor instead. This setter will be removed in a future release.")]
        set => MaximumItemCount = value;
    }



    private CsvHelperRecordWriter<TRecord> CreateRecordWriter()
    {
        // ShouldQuote sees every field's final text (header names included) just before it is
        // written, so it is where the loader counts the line breaks inside fields: a quoted field
        // holding a line break makes its row span several physical lines (#814).
        var callerShouldQuote = ShouldQuote;
        var delimiter = Delimiter;
        var quote = Quote;
        var newLine = NewLine;

        var settings = new CsvWriteSettings
        (
            _culture ?? CultureInfo.CurrentCulture,
            Delimiter,
            Escape,
            Encoding,
            NewLine,
            Quote,
            TrimOptions,
            (field, fieldType) =>
            {
                _pendingFieldLineBreaks += CountLineBreaks(field);
                return callerShouldQuote is null
                    ? ShouldQuoteByDefault(field, delimiter, quote, newLine)
                    : callerShouldQuote(new CsvShouldQuoteContext(field, fieldType));
            }
        );

        var columns = _schema?.Columns ?? (ColumnMaps is { Count: > 0 } ? ColumnMaps : null);

        var recordWriter = new CsvHelperRecordWriter<TRecord>
        (
            _writer,
            settings,
            LeaveOpen,
            () => _currentLineNumber + 1
        );

        RegisterLayouts(recordWriter, columns);

        return recordWriter;
    }



    // Registers the run's layouts with the library's binder (#931), which writes every record shape.
    [UnconditionalSuppressMessage("Trimming", "IL2026", Justification = "Reached only through a CsvLoader instance, whose public constructors carry [RequiresUnreferencedCode]; TRecord is annotated with PublicProperties and the layouts reflect only public properties.")]
    private void RegisterLayouts(CsvHelperRecordWriter<TRecord> recordWriter, IReadOnlyList<CsvColumnMap>? columns)
    {
        var recordBinding = CsvRecordBindings.For(typeof(TRecord), columns);
        var typeBindings = Discriminator?.GetBindings() ?? Array.Empty<KeyValuePair<Type, CsvRecordBinding?>>();

        recordWriter.RegisterBindings(recordBinding, typeBindings);
    }



    /// <inheritdoc />
    protected override async Task LoadWorkerAsync
    (
        IAsyncEnumerable<TRecord> items,
        CancellationToken token
    )
    {
        // LoaderBase null-checks `items` in all public LoadAsync overloads before
        // invoking this worker, so a null is unreachable here.
        CsvLogMessages.StartingOperation(_logger, OperationName, null);

        ResetRunCounters();

        // `await using var` doesn't compose with ConfigureAwait(false), so the disposal is split
        // out explicitly: the continuation never captures the caller's SynchronizationContext
        // (real deadlock risk on net462/netstandard targets with sync-over-async consumers).
        var recordWriter = CreateRecordWriter();
        // Stryker disable once Boolean : ConfigureAwait only changes which context the continuation resumes on; no test or caller of this library-internal await can observe it
        await using var recordWriterDisposal = recordWriter.ConfigureAwait(false);

        // A token that is already cancelled must write no header and pull nothing (LoaderBase contract).
        token.ThrowIfCancellationRequested();

        // Stryker disable once Boolean : ConfigureAwait only changes which context the continuation resumes on; no test or caller of this library-internal await can observe it
        await WriteHeaderIfNeededAsync(recordWriter).ConfigureAwait(false);

        // Manual enumeration (not `await foreach`) so MaximumItemCount is tested BEFORE the next item
        // is pulled — a one-shot upstream must not lose an item the loader would discard.
        // Stryker disable once Boolean : ConfigureAwait only changes which context the continuation resumes on; no test or caller of this library-internal await can observe it
        var enumerator = items.WithCancellation(token).ConfigureAwait(false).GetAsyncEnumerator();
        try
        {
            while (!LimitReached() && await enumerator.MoveNextAsync())
            {
                token.ThrowIfCancellationRequested();

                _currentInputOrdinal++;

                if (TrySkipItem())
                {
                    continue;
                }

                // Stryker disable once Boolean : ConfigureAwait only changes which context the continuation resumes on; no test or caller of this library-internal await can observe it
                var written = await TryWriteRecordAsync(recordWriter, enumerator.Current).ConfigureAwait(false);
                if (written)
                {
                    IncrementCurrentItemCount();
                    CsvLogMessages.LoadedItem(_logger, CurrentItemCount, null);
                }
            }
        }
        finally
        {
            await enumerator.DisposeAsync();
        }

        // Stryker disable once Statement,Boolean : disposing the record writer just after this flushes it anyway; ConfigureAwait only changes which context the continuation resumes on; no test or caller of this library-internal await can observe it
        await recordWriter.FlushAsync().ConfigureAwait(false);

        CsvLogMessages.LoadingCompleted(_logger, CurrentItemCount, CurrentSkippedItemCount, null);
    }



    // True once MaximumItemCount records have been loaded. Records load only after the SkipItemCount
    // window and MaximumItemCount is at least 1, so reaching the limit implies the skip window is behind us.
    private bool LimitReached()
    {
        if (CurrentItemCount < MaximumItemCount)
        {
            return false;
        }

        CsvLogMessages.ReachedMaximumItemCount(_logger, MaximumItemCount, null);
        return true;
    }



    // Consumes one item of the SkipItemCount window; returns true when the item was skipped.
    private bool TrySkipItem()
    {
        if (CurrentSkippedItemCount >= SkipItemCount)
        {
            return false;
        }

        IncrementCurrentSkippedItemCount();
        CsvLogMessages.SkippedItem(_logger, CurrentSkippedItemCount, SkipItemCount, null);
        return true;
    }



    // Validates, then writes a record. Returns false (the caller skips it, not counting it as loaded)
    // when validation drops it under Skip, when a discriminator can't map its runtime type under Skip, or
    // when the record can't be written and the ErrorPolicy skips it.
    private async Task<bool> TryWriteRecordAsync(CsvHelperRecordWriter<TRecord> recordWriter, TRecord item)
    {
        if (!PassesValidationGate(item))
        {
            return false;
        }

        // A discriminator writes each record by its runtime type; an unmapped type is skipped,
        // written as the base shape, or raises, per UnknownDiscriminator.
        if (!TryResolveWriteMode(item, out var writeAsBase))
        {
            IncrementCurrentSkippedItemCount();
            CsvLogMessages.SkippedUnmappedRecord(_logger, CurrentSkippedItemCount, null);
            return false;
        }

        // Stryker disable once Boolean : ConfigureAwait only changes which context the continuation resumes on; no test or caller of this library-internal await can observe it
        return await WriteRecordAsync(recordWriter, item, writeAsBase).ConfigureAwait(false);
    }



    // Applies the validators to a record. Returns true to write it (valid, or invalid under Continue);
    // false to skip it (invalid under Skip). Throws under Stop. Invalid records are always counted and
    // routed to InvalidRecordHandler first.
    private bool PassesValidationGate(TRecord item)
    {
        if (TryValidate(item, out var invalid))
        {
            return true;
        }

        _ = Interlocked.Increment(ref _currentInvalidItemCount);
        InvalidRecordHandler?.Invoke(invalid);

        switch (OnValidationFailure)
        {
            case CsvValidationFailureAction.Skip:
                return false;

            case CsvValidationFailureAction.Stop:
                throw new CsvValidationException(invalid.LineNumber, invalid.Failures);

            default:
                return true;
        }
    }



    // Writes a record. Returns false when the record can't be written and the ErrorPolicy skips it: the
    // row is withdrawn, so nothing of it reaches the output and the line count does not move.
    private async Task<bool> WriteRecordAsync(CsvHelperRecordWriter<TRecord> recordWriter, TRecord item, bool writeAsBase)
    {
        // Dry run: skip the physical write; counters, progress, and logging still fire.
        if (IsDryRun)
        {
            return true;
        }

        try
        {
            if (writeAsBase)
            {
                recordWriter.WriteRecord(item);
            }
            else
            {
                recordWriter.WriteRecordAsRuntimeType(item);
            }
        }
        catch (CsvDataException error)
        {
            // The record failed while its row was being formatted, before any of it reached the output.
            // The row is withdrawn whatever the policy, so the flush and dispose that follow an abort do
            // not copy half a record to a caller-owned writer (#990). The ErrorPolicy then decides: Abort
            // (the default) rethrows; Skip counts the error (HandleItemError increments
            // CurrentErrorItemCount) and the load continues.
            // Stryker disable once Boolean : ConfigureAwait only changes which context the continuation resumes on; no test or caller of this library-internal await can observe it
            await recordWriter.DiscardRecordAsync().ConfigureAwait(false);
            _pendingFieldLineBreaks = 0;

            if (RouteItemError(error) == ItemErrorAction.Abort)
            {
                throw;
            }

            return false;
        }

        // Stryker disable once Boolean : ConfigureAwait only changes which context the continuation resumes on; no test or caller of this library-internal await can observe it
        await recordWriter.NextRecordAsync().ConfigureAwait(false);

        UpdateLineNumber();
        return true;
    }



    // Routes a record that failed to write through the base ErrorPolicy and returns its decision. The
    // ItemErrorContext ordinal is the record's 1-based position in the input sequence (every record pulled
    // from upstream counts, skipped ones included), so a caller can find it in what it passed to LoadAsync;
    // the CsvDataException carries the output line the row would have started on.
    private ItemErrorAction RouteItemError(CsvDataException error) =>
        HandleItemError(new ItemErrorContext(_currentInputOrdinal, error, rawContent: null));



    // Runs every configured validator against the record, aggregating failures. Returns true when
    // the record is valid (or no validators are configured); otherwise false with the failure detail.
    private bool TryValidate(TRecord item, [NotNullWhen(false)] out CsvInvalidRecord<TRecord>? invalid)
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
            var result = validator(item);
            if (!result.IsValid)
            {
                failures ??= new List<string>();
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

        // Validation runs before the write, so report the physical line the record would start on
        // (one past the last line written), and hand over a snapshot the handler /
        // CsvValidationException observer can't mutate.
        invalid = new CsvInvalidRecord<TRecord>(item, _currentLineNumber + 1, failures.ToArray());
        return false;
    }



    private async Task WriteHeaderIfNeededAsync(ICsvRecordWriter<TRecord> recordWriter)
    {
        // A dry run writes nothing to the output — not even the header. A polymorphic write has no
        // single header shared by every record type, so it is headerless as well.
        if (!HasHeaderRecord || IsDryRun || Discriminator is not null)
        {
            return;
        }

        recordWriter.WriteHeader();
        // Stryker disable once Boolean : ConfigureAwait only changes which context the continuation resumes on; no test or caller of this library-internal await can observe it
        await recordWriter.NextRecordAsync().ConfigureAwait(false);

        UpdateLineNumber();
    }



    private void UpdateLineNumber()
    {
        // A row ends with NewLine (one line) plus one more line per line break inside its fields,
        // counted by the ShouldQuote hook while the row was written. Only this worker writes the
        // field; Volatile.Write lets the timer thread that calls CreateProgressReport (which uses
        // Volatile.Read) see a consistent snapshot.
        Volatile.Write(ref _currentLineNumber, _currentLineNumber + 1 + _pendingFieldLineBreaks);
        _pendingFieldLineBreaks = 0;
    }



    // The library's default quoting rule (documented on CsvLoaderOptions.ShouldQuote, #797): quote a
    // field that a reader would otherwise split or trim. Any '\r' or '\n' counts, not only the
    // configured NewLine: a reader ends a line at either, so an unquoted lone line feed would split
    // the record in two.
    internal static bool ShouldQuoteByDefault(string? field, string delimiter, char quote, string newLine)
    {
        if (field is null || field.Length == 0)
        {
            return false;
        }

        return field[0] == ' '
            || field[field.Length - 1] == ' '
            || field.IndexOf(quote) >= 0
            || field.IndexOf('\r') >= 0
            || field.IndexOf('\n') >= 0
            || field.IndexOf(delimiter, StringComparison.Ordinal) >= 0
            || field.IndexOf(newLine, StringComparison.Ordinal) >= 0;
    }



    // Counts the line breaks in a field the way a reader splits lines: "\r\n", a lone '\r' and a
    // lone '\n' each end one line.
    internal static int CountLineBreaks(string? field)
    {
        if (field is null)
        {
            return 0;
        }

        var count = 0;
        for (var i = 0; i < field.Length; i++)
        {
            // A '\n' right after a '\r' belongs to the line ending the '\r' already counted.
            var c = field[i];
            if (c == '\r' || (c == '\n' && (i == 0 || field[i - 1] != '\r')))
            {
                count++;
            }
        }

        return count;
    }



    // Decides how a record is written under the active discriminator. Returns false when the
    // record's runtime type is unmapped and the policy is Skip (the caller skips it). Otherwise
    // returns true, with writeAsBase set when the plain WriteRecord<TRecord> path applies — either
    // there is no discriminator, or the type is unmapped under YieldAsBase. Throws under Throw.
    private bool TryResolveWriteMode(TRecord item, out bool writeAsBase)
    {
        if (Discriminator is null)
        {
            writeAsBase = true;
            return true;
        }

        if (Discriminator.TryResolveValue(item.GetType(), out _))
        {
            writeAsBase = false;
            return true;
        }

        switch (Discriminator.UnknownDiscriminator)
        {
            case CsvDiscriminatorAction.Skip:
                // Stryker disable once Boolean : the record is skipped (return false), so the caller never reads writeAsBase
                writeAsBase = false;
                return false;

            case CsvDiscriminatorAction.YieldAsBase:
                writeAsBase = true;
                return true;

            default:
                throw new InvalidOperationException
                (
                    $"No discriminator value is mapped for record type '{item.GetType()}'."
                );
        }
    }



    /// <summary>
    /// Zeroes the CSV-specific per-run counters so a reused instance starts every run from zero,
    /// matching the base class counters, instead of accumulating across runs.
    /// </summary>
    private void ResetRunCounters()
    {
        Volatile.Write(ref _currentLineNumber, 0);
        Volatile.Write(ref _currentInvalidItemCount, 0);
        _currentInputOrdinal = 0;
        _pendingFieldLineBreaks = 0;
    }



    /// <inheritdoc />
    protected override CsvLoaderProgress CreateProgressReport() =>
        new
        (
            CurrentItemCount,
            CurrentSkippedItemCount,
            Volatile.Read(ref _currentLineNumber),
            Volatile.Read(ref _currentInvalidItemCount),
            CurrentErrorItemCount
        )
        {
            // The base class tracks the run's start; without these the report's ItemsPerSecond
            // is always 0 and EstimatedRemaining always null (#806).
            StartedAt = StartedAt,
            Elapsed = Elapsed,
        };
}
