using System;
using System.Collections.Generic;
using System.Globalization;
using Wolfgang.Etl.Abstractions;

namespace Wolfgang.Etl.Csv;

/// <summary>
/// Options for the <see cref="CsvExtractor{TRecord}"/> constructors.
/// </summary>
/// <remarks>
/// Supplied as the second constructor parameter, ahead of the optional logger. When the whole
/// options object is <see langword="null"/>, or an individual property is left unset, the
/// documented defaults below apply — defaults live on the property initializers here rather than
/// in constructor bodies, so no constructor can accidentally diverge from them.
/// <para>
/// This record deliberately carries no <c>Encoding</c> property. Decoding is performed by the
/// <see cref="System.IO.StreamReader"/> supplied to the constructor, whose
/// <see cref="System.IO.StreamReader.CurrentEncoding"/> is authoritative; the former
/// <see cref="CsvExtractor{TRecord}.Encoding"/> property never influenced it and is
/// <see cref="ObsoleteAttribute">obsolete</see>. To read a non-default encoding, construct the
/// <see cref="System.IO.StreamReader"/> with the encoding you want.
/// </para>
/// <para>
/// <c>BadDataFound</c> and <c>ReadingExceptionOccurred</c> are intentionally absent: both are
/// already <see cref="ObsoleteAttribute">obsolete</see> on <see cref="CsvExtractor{TRecord}"/>,
/// superseded by the unified error policy. Carrying them onto a new options record would
/// reintroduce deprecated surface.
/// </para>
/// </remarks>
/// <typeparam name="TRecord">The record type the extractor produces.</typeparam>
public sealed record CsvExtractorOptions<TRecord> : ExtractorOptions
    where TRecord : notnull
{
    /// <summary>
    /// Gets a value indicating whether lines beginning with <see cref="Comment"/> are treated as
    /// comments and skipped. Defaults to <see langword="false"/>.
    /// Comment lines are not records: they do not count toward <c>SkipItemCount</c>, <c>MaximumItemCount</c> or the item count.
    /// </summary>
    public bool AllowComments { get; init; }



    /// <summary>
    /// Gets the character that marks a comment line when <see cref="AllowComments"/> is
    /// <see langword="true"/>. Defaults to <c>'#'</c>.
    /// </summary>
    public char Comment { get; init; } = '#';



    /// <summary>
    /// Gets the field delimiter. Defaults to <c>","</c>.
    /// </summary>
    public string Delimiter { get; init; } = ",";



    /// <summary>
    /// Gets the escape character. Defaults to <c>'"'</c>.
    /// </summary>
    public char Escape { get; init; } = '"';



    /// <summary>
    /// Gets a value indicating whether the first line is treated as a header record.
    /// Defaults to <see langword="true"/>.
    /// </summary>
    public bool HasHeaderRecord { get; init; } = true;



    /// <summary>
    /// Gets a value indicating whether blank lines are skipped rather than surfaced as records.
    /// Defaults to <see langword="true"/>.
    /// </summary>
    public bool IgnoreBlankLines { get; init; } = true;



    /// <summary>
    /// Gets a value indicating whether the supplied reader is left open when the extraction
    /// completes (the CSV parser is disposed at the end of each run, not when the extractor is
    /// disposed). Defaults to <see langword="true"/>.
    /// </summary>
    public bool LeaveOpen { get; init; } = true;



    /// <summary>
    /// Gets the quote character. Defaults to <c>'"'</c>.
    /// </summary>
    public char Quote { get; init; } = '"';



    /// <summary>
    /// Gets the whitespace-trimming behaviour applied to parsed fields. Defaults to
    /// <see cref="CsvTrimOptions.None"/>.
    /// </summary>
    public CsvTrimOptions TrimOptions { get; init; } = CsvTrimOptions.None;


    /// <summary>
    /// Gets the culture used to parse numbers, dates and other culture-sensitive field values.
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
    /// <see langword="null"/>, meaning every row maps to <typeparamref name="TRecord"/>.
    /// </summary>
    public CsvDiscriminator<TRecord>? Discriminator { get; init; }



    /// <summary>
    /// Gets the validators applied to each extracted record. Defaults to <see langword="null"/>,
    /// meaning no validation.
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
    /// Gets the one-based index of the first line the parser consumes. Defaults to <c>1</c>.
    /// Lines before it are read and discarded; the line at this index is the header row when
    /// <see cref="HasHeaderRecord"/> is <see langword="true"/>, otherwise the first data row.
    /// </summary>
    /// <exception cref="ArgumentOutOfRangeException">value is less than 1.</exception>
    public int InitialRecordIndex
    {
        get;
        init
        {
            if (value < 1)
            {
                throw new ArgumentOutOfRangeException(nameof(value), value, "InitialRecordIndex must be 1 or greater.");
            }

            field = value;
        }
    } = 1;



    /// <summary>
    /// Deprecated alias for <see cref="ExtractorOptions.SkipItemCount"/>, which this record now inherits. Reads and writes
    /// forward to it; the two never diverge.
    /// </summary>
    [Obsolete("Configure SkipItemCount, inherited from ExtractorOptions, instead. SkipRecordCount forwards to it and will be removed.")]
    public int SkipRecordCount
    {
        get => SkipItemCount;
        init => SkipItemCount = value;
    }



    /// <summary>
    /// Deprecated alias for <see cref="ExtractorOptions.MaximumItemCount"/>, which this record now inherits. Reads and writes
    /// forward to it; the two never diverge.
    /// </summary>
    [Obsolete("Configure MaximumItemCount, inherited from ExtractorOptions, instead. MaxRecordCount forwards to it and will be removed.")]
    public int MaxRecordCount
    {
        get => MaximumItemCount;
        init => MaximumItemCount = value;
    }
}
