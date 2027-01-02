using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.IO;
using System.Linq.Expressions;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Wolfgang.Etl.Abstractions;

namespace Wolfgang.Etl.Csv;

/// <summary>
/// Default <see cref="ICsvLoaderBuilder{T}"/> implementation. Records configuration up front, then
/// materializes a <see cref="CsvLoader{TRecord}"/> and terminates the upstream pipeline when
/// <see cref="RunAsync"/> is called.
/// </summary>
/// <typeparam name="T">The record type consumed by the loader.</typeparam>
internal sealed class CsvLoaderBuilder<[DynamicallyAccessedMembers(DynamicallyAccessedMemberTypes.PublicProperties)] T>
    : ICsvLoaderBuilder<T>
    where T : notnull
{
    private readonly IEtlPipeline<T> _pipeline;
    private readonly string? _path;
    private readonly StreamWriter? _writer;
    private readonly CsvLoader<T>? _existing;
    private readonly List<Action<CsvLoader<T>>> _mutations = new();
    private CsvLoaderOptions<T> _options = new();
    private CsvSchemaBuilder<T>? _columns;

    private Encoding _encoding = System.Text.Encoding.UTF8;
    private bool _hasRun;


    private CsvLoaderBuilder(IEtlPipeline<T> pipeline, string? path, StreamWriter? writer, CsvLoader<T>? existing)
    {
        _pipeline = pipeline;
        _path = path;
        _writer = writer;
        _existing = existing;
    }


    internal static ICsvLoaderBuilder<T> FromPath(IEtlPipeline<T> pipeline, string path) => new CsvLoaderBuilder<T>(pipeline, path, writer: null, existing: null);


    internal static ICsvLoaderBuilder<T> FromWriter(IEtlPipeline<T> pipeline, StreamWriter writer) => new CsvLoaderBuilder<T>(pipeline, path: null, writer, existing: null);


    internal static ICsvLoaderBuilder<T> FromLoader(IEtlPipeline<T> pipeline, CsvLoader<T> loader) => new CsvLoaderBuilder<T>(pipeline, path: null, writer: null, loader);


#pragma warning disable CS0618
    // Every fluent setter folds into the options record for a destination this builder constructs.
    // The deprecated setters are written only for a caller-supplied instance (the [Obsolete]
    // EtlPipelineCsvExtensions.CsvLoader(pipeline, loader) overload), which has no constructor to
    // route through (#340).
    public ICsvLoaderBuilder<T> Delimiter(string delimiter)
    {
        if (delimiter is null)
        {
            throw new ArgumentNullException(nameof(delimiter));
        }

        return Set(o => o with { Delimiter = delimiter }, l => l.Delimiter = delimiter);
    }


    public ICsvLoaderBuilder<T> Quote(char quote) => Set(o => o with { Quote = quote }, l => l.Quote = quote);


    public ICsvLoaderBuilder<T> Escape(char escape) => Set(o => o with { Escape = escape }, l => l.Escape = escape);


    public ICsvLoaderBuilder<T> NewLine(string newLine)
    {
        if (newLine is null)
        {
            throw new ArgumentNullException(nameof(newLine));
        }

        return Set(o => o with { NewLine = newLine }, l => l.NewLine = newLine);
    }


    public ICsvLoaderBuilder<T> HasHeaderRecord(bool hasHeader) => Set(o => o with { HasHeaderRecord = hasHeader }, l => l.HasHeaderRecord = hasHeader);


    public ICsvLoaderBuilder<T> IsDryRun(bool isDryRun) => Set(o => o with { IsDryRun = isDryRun }, l => l.IsDryRun = isDryRun);


    public ICsvLoaderBuilder<T> SkipItemCount(int count) => Set(o => o with { SkipItemCount = count }, l => l.SkipItemCount = count);


    public ICsvLoaderBuilder<T> MaximumItemCount(int count) => Set(o => o with { MaximumItemCount = count }, l => l.MaximumItemCount = count);


    public ICsvLoaderBuilder<T> Encoding(Encoding encoding)
    {
        if (encoding is null)
        {
            throw new ArgumentNullException(nameof(encoding));
        }

        // Only _encoding matters: it is handed to the StreamWriter this builder opens for a
        // path sink, and that writer's encoding is authoritative. CsvLoader.Encoding is inert and
        // obsolete, so it is deliberately not mirrored here.
        EnsureNotRun();
        _encoding = encoding;
        return this;
    }


    public ICsvLoaderBuilder<T> TrimOptions(CsvTrimOptions options) => Set(o => o with { TrimOptions = options }, l => l.TrimOptions = options);


    public ICsvLoaderBuilder<T> ShouldQuote(Func<CsvShouldQuoteContext, bool> shouldQuote)
    {
        if (shouldQuote is null)
        {
            throw new ArgumentNullException(nameof(shouldQuote));
        }

        return Set(o => o with { ShouldQuote = shouldQuote }, l => l.ShouldQuote = shouldQuote);
    }


    public ICsvLoaderBuilder<T> ColumnMaps(IReadOnlyList<CsvColumnMap> maps)
    {
        if (maps is null)
        {
            throw new ArgumentNullException(nameof(maps));
        }

        if (_columns is not null || _options.Schema is not null)
        {
            throw new InvalidOperationException("Column(...) or Schema(...) was already called; use either ColumnMaps(...) or the column mapping, not both.");
        }

        return Set(o => o with { ColumnMaps = maps }, l => l.ColumnMaps = maps);
    }


    public ICsvLoaderBuilder<T> Column<TProperty>
    (
        Expression<Func<T, TProperty>> selector,
        string? name = null,
        int index = CsvColumnMap.IndexNotSet,
        string? format = null,
        bool optional = false,
        string? @default = null
    )
    {
        EnsureMappable(nameof(Column));

        if (_options.Schema is not null)
        {
            throw new InvalidOperationException("Schema(...) was already called; map the columns with either Schema(...) or Column(...), not both.");
        }

        // CsvSchemaBuilder validates the arguments, so a bad call fails here, naming the caller's
        // parameter; duplicates across calls are reported by its Build() at composition.
        (_columns ??= new CsvSchemaBuilder<T>()).Column(selector, name, index, format, optional, @default);
        return this;
    }


    public ICsvLoaderBuilder<T> Schema(CsvSchema schema)
    {
        if (schema is null)
        {
            throw new ArgumentNullException(nameof(schema));
        }

        EnsureMappable(nameof(Schema));

        if (_columns is not null)
        {
            throw new InvalidOperationException("Column(...) was already called; map the columns with either Schema(...) or Column(...), not both.");
        }

        CsvSchema.ValidateOptions(schema, columnMaps: null, typeof(T), nameof(schema));
        _options = _options with { Schema = schema };
        return this;
    }


    // Column(...) and Schema(...) feed the options record, so they need a loader this builder
    // constructs, and they are mutually exclusive with ColumnMaps(...), as on the options record.
    private void EnsureMappable(string member)
    {
        EnsureNotRun();

        if (_existing is not null)
        {
            throw new InvalidOperationException
            (
                $"{member}(...) cannot be applied to a caller-supplied loader; set Schema on the options record it is constructed with."
            );
        }

        if (_options.ColumnMaps is { Count: > 0 })
        {
            throw new InvalidOperationException($"ColumnMaps(...) was already called; use either ColumnMaps(...) or {member}(...), not both.");
        }
    }


    // Folds the Column(...) calls into the options record once, when the pipeline is composed.
    private void ApplyColumns()
    {
        if (_columns is not null)
        {
            _options = _options with { Schema = _columns.Build() };
            _columns = null;
        }
    }

#pragma warning restore CS0618



    [UnconditionalSuppressMessage
    (
        "Trimming",
        "IL2026",
        Justification = "CsvLoader construction is unreferenced-code; the public terminator extension methods on IEtlPipeline that create this builder carry [RequiresUnreferencedCode]."
    )]
    public Task RunAsync
    (
        IProgress<EtlPipelineProgress>? progress = null,
        CancellationToken token = default
    )
    {
        // Mirrors CsvExtractorBuilder's materialization guard: configuration recorded after a run
        // would otherwise silently apply to the next run. The run itself is single-use too: the
        // loader and (for a path sink) its writer are consumed by the first run, and a second run
        // against the same destination would replace the first run's output.
        if (_hasRun)
        {
            throw new InvalidOperationException
            (
                "The loader has already been run; RunAsync can only be called once per builder."
            );
        }

        _hasRun = true;

        StreamWriter? owned = null;
        string? temporaryPath = null;
        IEtlPipelineSink sink;

        try
        {
            var loader = CreateLoader(ref owned, ref temporaryPath);

            foreach (var mutation in _mutations)
            {
                mutation(loader);
            }

            sink = _pipeline.To(loader);

            if (owned is not null)
            {
                sink = sink.DisposingOwned(owned);
            }
        }
        catch
        {
            // DisposingOwned has not taken the writer yet, so a throw above must release it here.
            // Nothing has been written to it, so the synchronous Dispose has no buffer to flush,
            // and this method is not async (DisposeAsync is also missing on net462/netstandard2.0).
#pragma warning disable CA1849
            owned?.Dispose();
#pragma warning restore CA1849
            DeleteQuietly(temporaryPath);
            throw;
        }

        return temporaryPath is null
            ? sink.RunAsync(progress, token)
            : RunAndCommitAsync(sink, _path!, temporaryPath, commit: !_options.IsDryRun, progress, token);
    }


    [UnconditionalSuppressMessage
    (
        "Trimming",
        "IL2026",
        Justification = "CsvLoader construction is unreferenced-code; the public terminator extension methods on IEtlPipeline that create this builder carry [RequiresUnreferencedCode]."
    )]
    private CsvLoader<T> CreateLoader(ref StreamWriter? owned, ref string? temporaryPath)
    {
        ApplyColumns();

        if (_existing is not null)
        {
            // The instance already exists, so options cannot travel through its constructor;
            // the recorded fluent mutations are replayed onto it by the caller (see Set).
            return _existing;
        }

        if (_writer is not null)
        {
            return new CsvLoader<T>(_writer, _options);
        }

        // Validate before opening: StreamWriter(append: false) truncates its target, so options the
        // constructor would reject must not cost the caller a file.
        CsvSchema.ValidateOptions(_options.Schema, _options.ColumnMaps, typeof(T), "options");

        // Path-based sink: the builder owns the writer it opens and disposes it after the run
        // (success or failure) via DisposingOwned, flushing the file to disk. The output goes to a
        // sibling temporary file that replaces the destination only when the run succeeds, so a run
        // that fails (for example because the source cannot be opened) or is cancelled leaves an
        // existing destination untouched.
        temporaryPath = TemporaryPathFor(_path!);
        // Stryker disable once Boolean : the temporary path is new for every run (a fresh GUID), so appending and truncating both start from an empty file
        owned = new StreamWriter(temporaryPath, append: false, _encoding);
        return new CsvLoader<T>(owned, _options);
    }


    private static string TemporaryPathFor(string path)
    {
        var full = Path.GetFullPath(path);
        return Path.Combine
        (
            Path.GetDirectoryName(full)!,
            Path.GetFileName(full) + "." + Guid.NewGuid().ToString("N") + ".tmp"
        );
    }


    private static async Task RunAndCommitAsync
    (
        IEtlPipelineSink sink,
        string path,
        string temporaryPath,
        bool commit,
        IProgress<EtlPipelineProgress>? progress,
        CancellationToken token
    )
    {
        try
        {
            // DisposingOwned has closed the temporary file by the time this completes.
            // Stryker disable once Boolean : ConfigureAwait only changes which context the continuation resumes on; no test or caller of this library-internal await can observe it
            await sink.RunAsync(progress, token).ConfigureAwait(false);

            if (commit)
            {
                AtomicFile.MoveOverwrite(temporaryPath, path);
            }
            else
            {
                // A dry run writes nothing, so committing the (empty) temporary file would replace
                // an existing destination with an empty one, or create one that was missing (#802).
                // Leave the destination exactly as it was.
                DeleteQuietly(temporaryPath);
            }
        }
        catch
        {
            DeleteQuietly(temporaryPath);
            throw;
        }
    }


    // Best-effort cleanup of the temporary file; the original failure is what the caller needs to see.
    private static void DeleteQuietly(string? temporaryPath)
    {
        if (temporaryPath is null)
        {
            return;
        }

        try
        {
            File.Delete(temporaryPath);
        }
        catch (IOException)
        {
            // Left behind only if the file is still locked; nothing more can be done here.
        }
        catch (UnauthorizedAccessException)
        {
            // As above.
        }
    }


    private void EnsureNotRun()
    {
        if (_hasRun)
        {
            throw new InvalidOperationException
            (
                "The loader has already been run; configuration setters can no longer be applied."
            );
        }
    }



    /// <summary>
    /// Applies one configuration change by whichever route suits the sink.
    /// </summary>
    /// <remarks>
    /// For a sink this builder constructs, the change is folded into the options record handed to
    /// the constructor. For a caller-supplied loader there is no constructor to route through, and
    /// applying the whole options record would reset properties the caller had already set
    /// directly — so only this single assignment is recorded.
    /// </remarks>
    private ICsvLoaderBuilder<T> Set
    (
        Func<CsvLoaderOptions<T>, CsvLoaderOptions<T>> update,
        Action<CsvLoader<T>> mutate
    )
    {
        EnsureNotRun();

        if (_existing is not null)
        {
            _mutations.Add(mutate);
        }
        else
        {
            _options = update(_options);
        }

        return this;
    }
}
