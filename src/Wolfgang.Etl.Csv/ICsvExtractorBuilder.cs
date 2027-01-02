using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq.Expressions;
using System.Text;
using Wolfgang.Etl.Abstractions;

namespace Wolfgang.Etl.Csv;

/// <summary>
/// Fluent builder for a <see cref="CsvExtractor{TRecord}"/> hung off the generic
/// <see cref="EtlPipeline"/> chain. Extends <see cref="IEtlPipeline{T}"/>, so a consumer
/// transitions from configuring the extractor to appending pipeline operators simply by
/// calling one — no explicit <c>Build()</c> step. The first pipeline operator (for example
/// <c>Where</c>, <c>Select</c>, or a <see cref="IEtlPipeline{T}.Through{TOut}(ITransformAsync{T, TOut})"/>
/// stage) materializes the extractor and the configuration setters fall off the surface.
/// </summary>
/// <typeparam name="T">The record type produced by the extractor.</typeparam>
/// <remarks>
/// Each setter maps to the option of the same name on <see cref="CsvExtractorOptions{TRecord}"/>,
/// except <c>Encoding(...)</c>, which only selects how a path-based source is opened, and
/// <see cref="Column{TProperty}"/>, which adds one column to the <c>Schema</c> option. Setters
/// return the builder for chaining and take effect when the pipeline is first enumerated. Stream ownership is decided by the factory
/// overload, not a setter: a path-based source owns and disposes the file it opens, while a
/// caller-supplied <see cref="System.IO.StreamReader"/> is left open for the caller to dispose.
/// <para>
/// Once any pipeline operator has run (which materializes the extractor), every configuration
/// setter on this interface throws <see cref="InvalidOperationException"/>: configure the
/// extractor completely before appending the first operator.
/// </para>
/// </remarks>
public interface ICsvExtractorBuilder<T> : IEtlPipeline<T>
    where T : notnull
{
    /// <summary>
    /// Sets <see cref="CsvExtractor{TRecord}.Delimiter"/>. Default: <c>","</c>.
    /// </summary>
    /// <exception cref="ArgumentNullException"><paramref name="delimiter"/> is <see langword="null"/>.</exception>
    ICsvExtractorBuilder<T> Delimiter(string delimiter);


    /// <summary>
    /// Sets <see cref="CsvExtractor{TRecord}.Quote"/>. Default: <c>"</c>.
    /// </summary>
    ICsvExtractorBuilder<T> Quote(char quote);


    /// <summary>
    /// Sets <see cref="CsvExtractor{TRecord}.Escape"/>. Default: <c>"</c>.
    /// </summary>
    ICsvExtractorBuilder<T> Escape(char escape);


    /// <summary>
    /// Sets <see cref="CsvExtractor{TRecord}.Comment"/>. Default: <c>#</c>. Only honoured when
    /// <see cref="AllowComments(bool)"/> is enabled.
    /// </summary>
    ICsvExtractorBuilder<T> Comment(char comment);


    /// <summary>
    /// Sets <see cref="CsvExtractor{TRecord}.AllowComments"/>. Default: <see langword="false"/>.
    /// </summary>
    ICsvExtractorBuilder<T> AllowComments(bool allow);


    /// <summary>
    /// Sets <see cref="CsvExtractor{TRecord}.IgnoreBlankLines"/>. Default: <see langword="true"/>.
    /// </summary>
    ICsvExtractorBuilder<T> IgnoreBlankLines(bool ignore);


    /// <summary>
    /// Sets <see cref="CsvExtractor{TRecord}.HasHeaderRecord"/>. Default: <see langword="true"/>.
    /// </summary>
    ICsvExtractorBuilder<T> HasHeaderRecord(bool hasHeader);


    /// <summary>
    /// Sets the encoding used to open a path-based source. Default: <see cref="System.Text.Encoding.UTF8"/>.
    /// The inert <see cref="CsvExtractor{TRecord}.Encoding"/> property is not set; for a caller-supplied
    /// reader the encoding is whatever the <see cref="System.IO.StreamReader"/> was constructed with.
    /// </summary>
    /// <exception cref="ArgumentNullException"><paramref name="encoding"/> is <see langword="null"/>.</exception>
    ICsvExtractorBuilder<T> Encoding(Encoding encoding);


    /// <summary>
    /// Sets <see cref="CsvExtractor{TRecord}.InitialRecordIndex"/> — the 1-based line treated as
    /// the first line read. Default: <c>1</c>.
    /// </summary>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="oneBasedIndex"/> is less than 1.</exception>
    ICsvExtractorBuilder<T> InitialRecordIndex(int oneBasedIndex);


    /// <summary>
    /// Sets <see cref="ExtractorOptions.SkipItemCount"/> — the number of records to skip after the
    /// header before yielding. Default: <c>0</c>.
    /// </summary>
    ICsvExtractorBuilder<T> SkipItemCount(int count);


    /// <summary>
    /// Sets <see cref="ExtractorOptions.MaximumItemCount"/> — the maximum number of records to
    /// yield. Default: <see cref="int.MaxValue"/>.
    /// </summary>
    ICsvExtractorBuilder<T> MaximumItemCount(int count);


    /// <summary>
    /// Deprecated alias for <see cref="SkipItemCount(int)"/>, matching the deprecated
    /// <see cref="CsvExtractorOptions{TRecord}.SkipRecordCount"/>.
    /// </summary>
    [Obsolete("Use SkipItemCount(int) instead. SkipRecordCount forwards to it and will be removed.")]
    [SuppressMessage("Major Code Smell", "S1133:Deprecated code should be removed", Justification = "Intentional deprecation; removal is scheduled with the #283 removal wave.")]
    ICsvExtractorBuilder<T> SkipRecordCount(int count);


    /// <summary>
    /// Deprecated alias for <see cref="MaximumItemCount(int)"/>, matching the deprecated
    /// <see cref="CsvExtractorOptions{TRecord}.MaxRecordCount"/>.
    /// </summary>
    [Obsolete("Use MaximumItemCount(int) instead. MaxRecordCount forwards to it and will be removed.")]
    [SuppressMessage("Major Code Smell", "S1133:Deprecated code should be removed", Justification = "Intentional deprecation; removal is scheduled with the #283 removal wave.")]
    ICsvExtractorBuilder<T> MaxRecordCount(int count);


    /// <summary>
    /// Sets <see cref="CsvExtractor{TRecord}.TrimOptions"/>. Default: <see cref="CsvTrimOptions.None"/>.
    /// </summary>
    ICsvExtractorBuilder<T> TrimOptions(CsvTrimOptions options);


    /// <summary>
    /// Sets <see cref="CsvExtractor{TRecord}.ColumnMaps"/> — explicit column-to-member mappings
    /// applied instead of convention-based binding.
    /// </summary>
    /// <exception cref="ArgumentNullException"><paramref name="maps"/> is <see langword="null"/>.</exception>
    ICsvExtractorBuilder<T> ColumnMaps(IReadOnlyList<CsvColumnMap> maps);


    /// <summary>
    /// Sets <see cref="CsvExtractor{TRecord}.BadDataFound"/> — a callback invoked when the parser
    /// detects bad data. Extraction always continues after the callback.
    /// </summary>
    /// <exception cref="ArgumentNullException"><paramref name="handler"/> is <see langword="null"/>.</exception>
    [Obsolete("Deprecated with CsvExtractor<TRecord>.BadDataFound, which ErrorPolicy supersedes. Observe failures through ErrorPolicy instead. This builder member forwards to the deprecated callback and will be removed with it.")]
    [SuppressMessage("Major Code Smell", "S1133:Deprecated code should be removed", Justification = "Intentional deprecation; removal is scheduled with the #283 removal wave.")]
    ICsvExtractorBuilder<T> BadDataFound(Action<CsvBadDataInfo> handler);


    /// <summary>
    /// Sets <see cref="CsvExtractor{TRecord}.ReadingExceptionOccurred"/> — a callback invoked when
    /// the parser raises a recoverable parse exception. Observation only: under the default fail-fast
    /// <c>ErrorPolicy</c> the exception propagates; a <c>Skip</c> policy drops the row instead.
    /// </summary>
    /// <exception cref="ArgumentNullException"><paramref name="handler"/> is <see langword="null"/>.</exception>
    [Obsolete("Deprecated with CsvExtractor<TRecord>.ReadingExceptionOccurred, which ErrorPolicy supersedes. Observe failures through ErrorPolicy instead. This builder member forwards to the deprecated callback and will be removed with it.")]
    [SuppressMessage("Major Code Smell", "S1133:Deprecated code should be removed", Justification = "Intentional deprecation; removal is scheduled with the #283 removal wave.")]
    ICsvExtractorBuilder<T> ReadingExceptionOccurred(Action<CsvReadingExceptionInfo> handler);


    /// <summary>
    /// Maps a property of <typeparamref name="T"/> to a CSV column, the same way as
    /// <see cref="CsvSchemaBuilder{T}.Column{TProperty}"/>. The columns added through this
    /// method become the extractor's <see cref="CsvSchema"/>, so a chained mapping behaves exactly like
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
    /// wraps a caller-supplied extractor (its mapping is fixed at construction). Duplicate properties,
    /// indexes or names are reported when the pipeline is composed.
    /// </exception>
    ICsvExtractorBuilder<T> Column<TProperty>
    (
        Expression<Func<T, TProperty>> selector,
        string? name = null,
        int index = CsvColumnMap.IndexNotSet,
        string? format = null,
        bool optional = false,
        string? @default = null
    );


    /// <summary>
    /// Uses an already-built <see cref="CsvSchema"/> as the extractor's column mapping, as
    /// <c>Schema</c> on the options record does.
    /// </summary>
    /// <param name="schema">A schema built for <typeparamref name="T"/>.</param>
    /// <returns>The same builder, for chaining.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="schema"/> is <see langword="null"/>.</exception>
    /// <exception cref="ArgumentException"><paramref name="schema"/> was built for a different record type.</exception>
    /// <exception cref="InvalidOperationException"><see cref="Column{TProperty}"/> or <see cref="ColumnMaps"/> was already called, or the builder wraps a caller-supplied extractor.</exception>
    ICsvExtractorBuilder<T> Schema(CsvSchema schema);
}
