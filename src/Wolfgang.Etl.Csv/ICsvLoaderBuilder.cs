using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Text;
using Wolfgang.Etl.Abstractions;

namespace Wolfgang.Etl.Csv;

/// <summary>
/// Fluent builder for a <see cref="CsvLoader{TRecord}"/> that terminates the generic
/// <see cref="EtlPipeline"/> chain. Extends <see cref="IEtlPipelineSink"/>, so the pipeline is
/// runnable as soon as the terminator is called; the fluent setters simply refine the loader
/// before <see cref="IEtlPipelineSink.RunAsync(IProgress{EtlPipelineProgress}, System.Threading.CancellationToken)"/>
/// materializes and runs it.
/// </summary>
/// <typeparam name="T">The record type consumed by the loader.</typeparam>
/// <remarks>
/// Each setter maps to the option of the same name on <see cref="CsvLoaderOptions{TRecord}"/>,
/// except <c>Encoding(...)</c>, which only selects how a path-based sink is opened, and
/// <see cref="Column{TProperty}"/>, which adds one column to the <c>Schema</c> option. Stream
/// ownership is decided by the terminator overload, not a setter: a path-based sink owns and disposes the file it opens (on success and failure),
/// while a caller-supplied <see cref="System.IO.StreamWriter"/> is left open for the caller.
/// </remarks>
public interface ICsvLoaderBuilder<T> : IEtlPipelineSink
    where T : notnull
{
    /// <summary>
    /// Sets <see cref="CsvLoader{TRecord}.Delimiter"/>. Default: <c>","</c>.
    /// </summary>
    /// <exception cref="ArgumentNullException"><paramref name="delimiter"/> is <see langword="null"/>.</exception>
    ICsvLoaderBuilder<T> Delimiter(string delimiter);


    /// <summary>
    /// Sets <see cref="CsvLoader{TRecord}.Quote"/>. Default: <c>"</c>.
    /// </summary>
    ICsvLoaderBuilder<T> Quote(char quote);


    /// <summary>
    /// Sets <see cref="CsvLoader{TRecord}.Escape"/>. Default: <c>"</c>.
    /// </summary>
    ICsvLoaderBuilder<T> Escape(char escape);


    /// <summary>
    /// Sets <see cref="CsvLoader{TRecord}.NewLine"/>. Default: <c>\r\n</c>.
    /// </summary>
    /// <exception cref="ArgumentNullException"><paramref name="newLine"/> is <see langword="null"/>.</exception>
    ICsvLoaderBuilder<T> NewLine(string newLine);


    /// <summary>
    /// Sets <see cref="CsvLoader{TRecord}.HasHeaderRecord"/>. Default: <see langword="true"/>.
    /// </summary>
    ICsvLoaderBuilder<T> HasHeaderRecord(bool hasHeader);

    /// <summary>
    /// Sets <see cref="CsvLoader{TRecord}.IsDryRun"/>: when <see langword="true"/> the loader enumerates,
    /// counts and reports but writes nothing. Default: <see langword="false"/>.
    /// </summary>
    ICsvLoaderBuilder<T> IsDryRun(bool isDryRun);


    /// <summary>
    /// Sets <see cref="LoaderOptions.SkipItemCount"/> — the number of incoming records to skip
    /// before writing. Default: <c>0</c>.
    /// </summary>
    ICsvLoaderBuilder<T> SkipItemCount(int count);


    /// <summary>
    /// Sets <see cref="LoaderOptions.MaximumItemCount"/> — the maximum number of records to
    /// write. Default: <see cref="int.MaxValue"/>.
    /// </summary>
    ICsvLoaderBuilder<T> MaximumItemCount(int count);


    /// <summary>
    /// Sets the encoding used to open a path-based sink. Default: <see cref="System.Text.Encoding.UTF8"/>.
    /// The inert <see cref="CsvLoader{TRecord}.Encoding"/> property is not set; for a caller-supplied
    /// writer the encoding is whatever the <see cref="System.IO.StreamWriter"/> was constructed with.
    /// </summary>
    /// <exception cref="ArgumentNullException"><paramref name="encoding"/> is <see langword="null"/>.</exception>
    ICsvLoaderBuilder<T> Encoding(Encoding encoding);


    /// <summary>
    /// Sets <see cref="CsvLoader{TRecord}.TrimOptions"/>. Default: <see cref="CsvTrimOptions.None"/>.
    /// </summary>
    ICsvLoaderBuilder<T> TrimOptions(CsvTrimOptions options);


    /// <summary>
    /// Sets <see cref="CsvLoader{TRecord}.ShouldQuote"/> — a predicate deciding, per field, whether
    /// the value is quoted.
    /// </summary>
    /// <exception cref="ArgumentNullException"><paramref name="shouldQuote"/> is <see langword="null"/>.</exception>
    ICsvLoaderBuilder<T> ShouldQuote(Func<CsvShouldQuoteContext, bool> shouldQuote);


    /// <summary>
    /// Sets <see cref="CsvLoader{TRecord}.ColumnMaps"/> — explicit member-to-column mappings
    /// applied instead of convention-based binding.
    /// </summary>
    /// <exception cref="ArgumentNullException"><paramref name="maps"/> is <see langword="null"/>.</exception>
    ICsvLoaderBuilder<T> ColumnMaps(IReadOnlyList<CsvColumnMap> maps);


    /// <summary>
    /// Maps a property of <typeparamref name="T"/> to a CSV column, the same way as
    /// <see cref="CsvSchemaBuilder{T}.Column{TProperty}"/>. The columns added through this
    /// method become the loader's <see cref="CsvSchema"/>, so a chained mapping behaves exactly like
    /// the equivalent <see cref="CsvSchemaBuilder{T}"/>.
    /// </summary>
    /// <typeparam name="TProperty">The selected property's type.</typeparam>
    /// <param name="selector">A direct access of a public property of <typeparamref name="T"/>, e.g. <c>x =&gt; x.Name</c>.</param>
    /// <param name="name">The CSV column name; <c>null</c> binds by the property's own name. Not combined with a non-negative <paramref name="index"/>.</param>
    /// <param name="index">The 0-based column index; <see cref="CsvColumnMap.IndexNotSet"/> (default) binds by name only.</param>
    /// <param name="format">Parse/format string (e.g. <c>"yyyy-MM-dd"</c>).</param>
    /// <param name="optional">When <c>true</c>, a missing column does not fail the read.</param>
    /// <param name="default">Default value used when the column is absent or empty during reading.</param>
    /// <returns>The same builder, for chaining.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="selector"/> is <see langword="null"/>.</exception>
    /// <exception cref="ArgumentException">
    /// <paramref name="selector"/> is not a public property of <typeparamref name="T"/>; <paramref name="name"/>
    /// is empty or whitespace; or both <paramref name="name"/> and a non-negative <paramref name="index"/> were supplied.
    /// </exception>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="index"/> is less than <see cref="CsvColumnMap.IndexNotSet"/>.</exception>
    /// <exception cref="InvalidOperationException">
    /// <see cref="Schema(CsvSchema)"/> or <see cref="ColumnMaps"/> was already called, or the builder
    /// wraps a caller-supplied loader (its mapping is fixed at construction). Duplicate properties,
    /// indexes or names are reported when the pipeline is composed.
    /// </exception>
    ICsvLoaderBuilder<T> Column<TProperty>
    (
        Expression<Func<T, TProperty>> selector,
        string? name = null,
        int index = CsvColumnMap.IndexNotSet,
        string? format = null,
        bool optional = false,
        string? @default = null
    );


    /// <summary>
    /// Uses an already-built <see cref="CsvSchema"/> as the loader's column mapping, as
    /// <c>Schema</c> on the options record does.
    /// </summary>
    /// <param name="schema">A schema built for <typeparamref name="T"/>.</param>
    /// <returns>The same builder, for chaining.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="schema"/> is <see langword="null"/>.</exception>
    /// <exception cref="ArgumentException"><paramref name="schema"/> was built for a different record type.</exception>
    /// <exception cref="InvalidOperationException"><see cref="Column{TProperty}"/> or <see cref="ColumnMaps"/> was already called, or the builder wraps a caller-supplied loader.</exception>
    ICsvLoaderBuilder<T> Schema(CsvSchema schema);
}
