using System;
using System.Collections.Generic;
using System.Globalization;
using Wolfgang.Etl.Abstractions;

namespace Wolfgang.Etl.Csv;

/// <summary>
/// Options for the <see cref="CsvLoader{TRecord}"/> constructors.
/// </summary>
/// <remarks>
/// Supplied as the second constructor parameter, ahead of the optional logger. When the whole
/// options object is <see langword="null"/>, or an individual property is left unset, the
/// documented defaults below apply — defaults live on the property initializers here rather than
/// in constructor bodies, so no constructor can accidentally diverge from them.
/// <para>
/// This record deliberately carries no <c>Encoding</c> property. Byte encoding is performed by the
/// <see cref="System.IO.StreamWriter"/> supplied to the constructor, whose
/// <see cref="System.IO.StreamWriter.Encoding"/> is authoritative; the former
/// <see cref="CsvLoader{TRecord}.Encoding"/> property never influenced it and is
/// <see cref="ObsoleteAttribute">obsolete</see>. To write a non-default encoding, construct the
/// <see cref="System.IO.StreamWriter"/> with the encoding you want.
/// </para>
/// <para>
/// The inherited <see cref="LoaderOptions.ErrorPolicy"/> decides what happens to a record that cannot be
/// written (a <see cref="CsvDataException"/> of kind <see cref="CsvDataErrorKind.Write"/>, for example
/// because reading a property or converting a field threw). Each record is formatted into a row buffer
/// and reaches the output only once the whole row has been formatted, so
/// <see cref="ItemErrorAction.Skip"/> drops the record with no partial row left behind, counts it in
/// <see cref="CsvLoaderProgress.CurrentErrorItemCount"/>, and the load continues; the line numbers of
/// later records follow the rows actually written. The default policy aborts: the exception propagates
/// out of <c>LoadAsync</c>, and the failed record's partial row is dropped too, so a caller-owned writer
/// holds only the rows written before it. The policy sees the exception and the record's 1-based position in the input
/// sequence as <see cref="ItemErrorContext.ItemNumber"/>; it gets no raw content.
/// A record type with no column layout (one that implements <see cref="System.Collections.IEnumerable"/>,
/// written through a layout: an <see cref="InvalidOperationException"/> raised at the header or before the
/// first field of its first record), a failure of the destination writer itself (for example an
/// <see cref="System.IO.IOException"/>) and a validator or discriminator outcome are not routed through
/// the policy: the first two abort the load, and records are dropped before the writer with
/// <see cref="Validators"/> and <see cref="OnValidationFailure"/>.
/// </para>
/// </remarks>
/// <typeparam name="TRecord">The record type the loader writes.</typeparam>
public sealed record CsvLoaderOptions<TRecord> : LoaderOptions
    where TRecord : notnull
{
    /// <summary>
    /// Gets the field delimiter. Defaults to <c>","</c>.
    /// </summary>
    public string Delimiter { get; init; } = ",";



    /// <summary>
    /// Gets the escape character. Defaults to <c>'"'</c>.
    /// </summary>
    public char Escape { get; init; } = '"';



    /// <summary>
    /// Gets a value indicating whether a header record is written before the data rows.
    /// Defaults to <see langword="true"/>.
    /// </summary>
    public bool HasHeaderRecord { get; init; } = true;



    /// <summary>
    /// Gets a value indicating whether the supplied writer is left open when the load completes
    /// (the CSV writer is disposed at the end of each run, not when the loader is disposed).
    /// Defaults to <see langword="true"/>.
    /// </summary>
    public bool LeaveOpen { get; init; } = true;



    /// <summary>
    /// Gets the newline sequence written between records. Defaults to <c>"\r\n"</c>.
    /// </summary>
    public string NewLine { get; init; } = "\r\n";



    /// <summary>
    /// Gets the quote character. Defaults to <c>'"'</c>.
    /// </summary>
    public char Quote { get; init; } = '"';



    /// <summary>
    /// Gets a predicate deciding whether a given field is quoted. Defaults to
    /// <see langword="null"/>, meaning the default rule: a field is quoted when it contains the quote
    /// character, the delimiter, the <see cref="NewLine"/> string, a carriage return or a line feed, or
    /// when it starts or ends with a space.
    /// </summary>
    public Func<CsvShouldQuoteContext, bool>? ShouldQuote { get; init; }



    /// <summary>
    /// Gets the whitespace-trimming behaviour applied to written fields. Defaults to
    /// <see cref="CsvTrimOptions.None"/>.
    /// </summary>
    /// <remarks>
    /// Only <see cref="CsvTrimOptions.Trim"/> applies when writing: it trims each field's value before the
    /// field is quoted and written. <see cref="CsvTrimOptions.InsideQuotes"/> is a reading option, for
    /// whitespace between a field's quotes and its text in the source; the loader writes no such whitespace,
    /// so on its own it changes nothing.
    /// </remarks>
    public CsvTrimOptions TrimOptions { get; init; } = CsvTrimOptions.None;


    /// <summary>
    /// Gets the culture used to format numbers, dates and other culture-sensitive field values.
    /// Defaults to <see langword="null"/>, meaning <see cref="CultureInfo.CurrentCulture"/> of the
    /// thread that starts the run.
    /// </summary>
    /// <remarks>
    /// The default follows the host: on a de-DE host <c>9.99</c> is read as <c>999</c> and
    /// <c>9.99m</c> is written as <c>"9,99"</c>. For files exchanged between systems set
    /// <see cref="CultureInfo.InvariantCulture"/> (or the culture the file was produced in).
    /// A per-column <c>Format</c> is still applied with this culture.
    /// </remarks>
    public CultureInfo? Culture { get; init; }



    /// <summary>
    /// Gets the explicit column mappings. Defaults to <see langword="null"/>, meaning mapping is
    /// driven by attributes on <typeparamref name="TRecord"/>.
    /// </summary>
    /// <remarks>
    /// The list is copied when it is assigned, so editing the caller's list afterwards has no effect
    /// on a component built from these options. To change the mapping, assign a new list.
    /// </remarks>
    public IReadOnlyList<CsvColumnMap>? ColumnMaps
    {
        get => _columnMaps;
        init => _columnMaps = FrozenColumnMaps.Freeze(value);
    }



    private IReadOnlyList<CsvColumnMap>? _columnMaps;



    /// <summary>
    /// Gets the code-first schema that overrides attribute mapping for this instance. Build one with
    /// <see cref="CsvSchemaBuilder{T}"/> or reify a type's attributes with <see cref="CsvSchema.For{T}"/>.
    /// Mutually exclusive with <see cref="ColumnMaps"/>, and must have been built for
    /// <typeparamref name="TRecord"/> — either violation fails at construction. Defaults to
    /// <see langword="null"/>, meaning mapping is driven by <see cref="ColumnMaps"/> or attributes.
    /// </summary>
    public CsvSchema? Schema { get; init; }



    /// <summary>
    /// Gets the discriminator used to select a record shape per row. Defaults to
    /// <see langword="null"/>, meaning every record is written as <typeparamref name="TRecord"/>.
    /// </summary>
    public CsvDiscriminator<TRecord>? Discriminator { get; init; }



    /// <summary>
    /// Gets the validators applied to each record before it is written. Defaults to
    /// <see langword="null"/>, meaning no validation.
    /// </summary>
    public IReadOnlyList<CsvValidator<TRecord>>? Validators { get; init; }



    /// <summary>
    /// Gets the action taken when a record fails validation. Defaults to
    /// <see cref="CsvValidationFailureAction.Stop"/>.
    /// </summary>
    public CsvValidationFailureAction OnValidationFailure { get; init; } = CsvValidationFailureAction.Stop;



    /// <summary>
    /// Gets a callback invoked for each record that fails validation. Defaults to
    /// <see langword="null"/>, meaning no callback.
    /// </summary>
    public Action<CsvInvalidRecord<TRecord>>? InvalidRecordHandler { get; init; }



    /// <summary>
    /// Deprecated alias for <see cref="LoaderOptions.SkipItemCount"/>, which this record now inherits. Reads and writes
    /// forward to it; the two never diverge.
    /// </summary>
    [Obsolete("Configure SkipItemCount, inherited from LoaderOptions, instead. SkipRecordCount forwards to it and will be removed.")]
    public int SkipRecordCount
    {
        get => SkipItemCount;
        init => SkipItemCount = value;
    }



    /// <summary>
    /// Deprecated alias for <see cref="LoaderOptions.MaximumItemCount"/>, which this record now inherits. Reads and writes
    /// forward to it; the two never diverge.
    /// </summary>
    [Obsolete("Configure MaximumItemCount, inherited from LoaderOptions, instead. MaxRecordCount forwards to it and will be removed.")]
    public int MaxRecordCount
    {
        get => MaximumItemCount;
        init => MaximumItemCount = value;
    }



    /// <summary>
    /// Gets a value indicating whether the load runs as a dry run. When <see langword="true"/>, the
    /// loader enumerates the source, honours <see cref="LoaderOptions.SkipItemCount"/> / <see cref="LoaderOptions.MaximumItemCount"/>,
    /// increments progress counters, fires progress reports and logs as a real load would — but
    /// writes nothing to the underlying writer (neither the header nor any records), so
    /// <see cref="CsvLoaderProgress.CurrentLineNumber"/> stays <c>0</c>. Use it to validate a
    /// pipeline against real data without producing output. Defaults to <see langword="false"/>.
    /// </summary>
    public bool IsDryRun { get; init; }
}
