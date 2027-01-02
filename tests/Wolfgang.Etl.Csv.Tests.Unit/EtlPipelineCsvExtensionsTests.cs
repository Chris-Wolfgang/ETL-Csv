using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Wolfgang.Etl.Abstractions;
using Wolfgang.Etl.Csv.Tests.Unit.TestModels;
using Xunit;

// These files still configure via the deprecated property setters in places where the value is
// applied after construction, so it cannot travel through the options constructor without
// restructuring the test. They keep exercising the setter path until the setters are removed.
#pragma warning disable CS0618

namespace Wolfgang.Etl.Csv.Tests.Unit;

/// <summary>
/// Tests for the class-named <see cref="EtlPipelineCsvExtensions"/> source factories and sink
/// terminators that hang CSV extraction/loading off the generic <see cref="EtlPipeline"/> chain.
/// Pipeline operators are supplied as inline <c>Through</c> stages so the tests take no dependency
/// on the LINQ-flavored operators shipped by <c>Wolfgang.Etl.Transformers</c>.
/// </summary>
public sealed class EtlPipelineCsvExtensionsTests : IDisposable
{
    private readonly string _tempDir;


    public EtlPipelineCsvExtensionsTests()
    {
        _tempDir = Path.Combine(Path.GetTempPath(), "etl-csv-pipeline-tests", Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(_tempDir);
    }


    public void Dispose()
    {
        // No try/catch: a leaked file handle must surface as a test failure, not be swallowed.
        Directory.Delete(_tempDir, recursive: true);
    }


    [Fact]
    public async Task CsvExtractor_from_path_through_two_stages_to_CsvLoader_path_writes_expected_csv()
    {
        var source = WriteTempFile
        (
            "source.csv",
            "FirstName,LastName,Age\r\nAlice,Smith,30\r\nBob,Jones,25\r\nCarol,White,35\r\n"
        );
        var target = Path.Combine(_tempDir, "target.csv");

        await EtlPipeline
            .Create()
            .CsvExtractor<PersonRecord>(source)
            .Through(FilterAdults)
            .Through(UppercaseLastNames)
            .CsvLoader(target)
            .RunAsync();

        Assert.Equal
        (
            "FirstName,LastName,Age\r\nAlice,SMITH,30\r\nCarol,WHITE,35\r\n",
            File.ReadAllText(target)
        );
    }


    [Fact]
    public async Task CsvExtractor_from_reader_and_CsvLoader_to_writer_round_trips_without_disposing_caller_streams()
    {
        using var sourceReader = ReaderOver("FirstName,LastName,Age\r\nAlice,Smith,30\r\n");
        using var targetStream = new MemoryStream();
        using var targetWriter = new StreamWriter(targetStream, Utf8NoBom, 1024, leaveOpen: true);

        await EtlPipeline
            .Create()
            .CsvExtractor<PersonRecord>(sourceReader)
            .CsvLoader(targetWriter)
            .RunAsync();

        targetWriter.Flush();

        Assert.Equal
        (
            "FirstName,LastName,Age\r\nAlice,Smith,30\r\n",
            Utf8NoBom.GetString(targetStream.ToArray())
        );

        // Caller-owned streams are left open — writing again must not throw.
        targetWriter.Write("still-open");
        targetWriter.Flush();
    }


    [Fact]
    public async Task CsvExtractor_from_existing_extractor_and_CsvLoader_from_existing_loader_run()
    {
        using var sourceReader = ReaderOver("FirstName,LastName,Age\r\nAlice,Smith,30\r\n");
        var extractor = new CsvExtractor<PersonRecord>(sourceReader);

        using var targetStream = new MemoryStream();
        using var targetWriter = new StreamWriter(targetStream, Utf8NoBom, 1024, leaveOpen: true);
        var loader = new CsvLoader<PersonRecord>
        (
            targetWriter,
            new CsvLoaderOptions<PersonRecord>
            {
                LeaveOpen = true,
            }
        );

        await EtlPipeline
            .Create()
            .CsvExtractor(extractor)
            .CsvLoader(loader)
            .RunAsync();

        targetWriter.Flush();

        Assert.Equal
        (
            "FirstName,LastName,Age\r\nAlice,Smith,30\r\n",
            Utf8NoBom.GetString(targetStream.ToArray())
        );
    }


    [Fact]
    public async Task Extractor_and_loader_delimiter_and_no_header_setters_round_trip()
    {
        var source = WriteTempFile("in.psv", "Alice|Smith|30\r\nBob|Jones|25\r\n");
        var target = Path.Combine(_tempDir, "out.psv");

        await EtlPipeline
            .Create()
            .CsvExtractor<PersonRecord>(source)
            .Delimiter("|")
            .HasHeaderRecord(false)
            .CsvLoader(target)
            .Delimiter("|")
            .HasHeaderRecord(false)
            .RunAsync();

        Assert.Equal
        (
            "Alice|Smith|30\r\nBob|Jones|25\r\n",
            File.ReadAllText(target)
        );
    }


    // #802: a dry run used to commit its empty temporary file, creating an empty destination (this
    // test asserted that) or, worse, replacing an existing one.
    [Fact]
    public async Task Loader_IsDryRun_through_the_builder_writes_nothing()
    {
        var source = WriteTempFile("dryrun.csv", "FirstName,LastName,Age\r\nAlice,Smith,30\r\nBob,Jones,25\r\n");
        var target = Path.Combine(_tempDir, "dryrun-out.csv");

        await EtlPipeline
            .Create()
            .CsvExtractor<PersonRecord>(source)
            .CsvLoader(target)
            .IsDryRun(true)
            .RunAsync();

        Assert.False(File.Exists(target));
        Assert.Empty(Directory.GetFiles(_tempDir, "dryrun-out.csv.*.tmp"));
    }



    [Fact]
    public async Task Loader_IsDryRun_through_the_builder_leaves_an_existing_destination_untouched()
    {
        var source = WriteTempFile("dryrun-keep.csv", "FirstName,LastName,Age\r\nAlice,Smith,30\r\n");
        var target = WriteTempFile("dryrun-keep-out.csv", "YESTERDAY'S GOOD EXPORT");

        await EtlPipeline
            .Create()
            .CsvExtractor<PersonRecord>(source)
            .CsvLoader(target)
            .IsDryRun(true)
            .RunAsync();

        Assert.Equal("YESTERDAY'S GOOD EXPORT", File.ReadAllText(target));
        Assert.Empty(Directory.GetFiles(_tempDir, "dryrun-keep-out.csv.*.tmp"));
    }


    // Pins the deprecated aliases: they must keep forwarding to SkipItemCount / MaximumItemCount
    // until they are removed (#565).
    [Fact]
    public async Task Extractor_SkipRecordCount_and_MaxRecordCount_bound_the_window()
    {
        var source = WriteTempFile
        (
            "window.csv",
            "FirstName,LastName,Age\r\nA,A,1\r\nB,B,2\r\nC,C,3\r\nD,D,4\r\n"
        );
        var target = Path.Combine(_tempDir, "window-out.csv");

        await EtlPipeline
            .Create()
            .CsvExtractor<PersonRecord>(source)
            .SkipRecordCount(1)
            .MaxRecordCount(2)
            .CsvLoader(target)
            .RunAsync();

        Assert.Equal
        (
            "FirstName,LastName,Age\r\nB,B,2\r\nC,C,3\r\n",
            File.ReadAllText(target)
        );
    }


    [Fact]
    public async Task Extractor_SkipItemCount_and_MaximumItemCount_bound_the_window()
    {
        var source = WriteTempFile
        (
            "item-window.csv",
            "FirstName,LastName,Age\r\nA,A,1\r\nB,B,2\r\nC,C,3\r\nD,D,4\r\n"
        );
        var target = Path.Combine(_tempDir, "item-window-out.csv");

        await EtlPipeline
            .Create()
            .CsvExtractor<PersonRecord>(source)
            .SkipItemCount(1)
            .MaximumItemCount(2)
            .CsvLoader(target)
            .RunAsync();

        Assert.Equal
        (
            "FirstName,LastName,Age\r\nB,B,2\r\nC,C,3\r\n",
            File.ReadAllText(target)
        );
    }



    // #565: the loader honoured SkipItemCount / MaximumItemCount, but its builder had no setter.
    [Fact]
    public async Task Loader_SkipItemCount_and_MaximumItemCount_bound_the_window()
    {
        var source = WriteTempFile
        (
            "load-window.csv",
            "FirstName,LastName,Age\r\nA,A,1\r\nB,B,2\r\nC,C,3\r\nD,D,4\r\n"
        );
        var target = Path.Combine(_tempDir, "load-window-out.csv");

        await EtlPipeline
            .Create()
            .CsvExtractor<PersonRecord>(source)
            .CsvLoader(target)
            .SkipItemCount(1)
            .MaximumItemCount(2)
            .RunAsync();

        Assert.Equal
        (
            "FirstName,LastName,Age\r\nB,B,2\r\nC,C,3\r\n",
            File.ReadAllText(target)
        );
    }



    [Fact]
    public async Task Loader_SkipItemCount_and_MaximumItemCount_reach_a_caller_supplied_loader()
    {
        using var sourceReader = ReaderOver("FirstName,LastName,Age\r\nA,A,1\r\nB,B,2\r\nC,C,3\r\nD,D,4\r\n");
        using var targetStream = new MemoryStream();
        using var targetWriter = new StreamWriter(targetStream, Utf8NoBom, 1024, leaveOpen: true);
        var loader = new CsvLoader<PersonRecord>
        (
            targetWriter,
            new CsvLoaderOptions<PersonRecord>
            {
                LeaveOpen = true,
            }
        );

        await EtlPipeline
            .Create()
            .CsvExtractor(new CsvExtractor<PersonRecord>(sourceReader))
            .CsvLoader(loader)
            .SkipItemCount(1)
            .MaximumItemCount(2)
            .RunAsync();

        targetWriter.Flush();

        Assert.Equal(1, loader.SkipItemCount);
        Assert.Equal(2, loader.MaximumItemCount);
        Assert.Equal
        (
            "FirstName,LastName,Age\r\nB,B,2\r\nC,C,3\r\n",
            Utf8NoBom.GetString(targetStream.ToArray())
        );
    }



    [Fact]
    public async Task CsvLoader_Encoding_setter_binds_the_output_stream_encoding()
    {
        var source = WriteTempFile("enc.csv", "FirstName,LastName,Age\r\nAlice,Smith,30\r\n");
        var target = Path.Combine(_tempDir, "enc-out.csv");

        await EtlPipeline
            .Create()
            .CsvExtractor<PersonRecord>(source)
            .CsvLoader(target)
            .Encoding(new UTF8Encoding(encoderShouldEmitUTF8Identifier: true))
            .RunAsync();

        var bytes = File.ReadAllBytes(target);

        // A UTF-8 BOM proves the loader used the configured encoding to open the file.
        Assert.Equal
        (
            new byte[] { 0xEF, 0xBB, 0xBF },
            bytes.Take(3)
        );
    }


    [Fact]
    public async Task Path_based_source_and_sink_release_their_file_handles_after_a_successful_run()
    {
        var source = WriteTempFile("release.csv", "FirstName,LastName,Age\r\nAlice,Smith,30\r\n");
        var target = Path.Combine(_tempDir, "release-out.csv");

        await EtlPipeline
            .Create()
            .CsvExtractor<PersonRecord>(source)
            .CsvLoader(target)
            .RunAsync();

        // A handle still open would throw IOException here, on every platform.
        FileHandleAssert.Released(source);
        FileHandleAssert.Released(target);
    }


    [Fact]
    public void Materializing_a_caller_supplied_extractor_surfaces_a_throwing_replayed_mutation()
    {
        using var reader = new StreamReader(new MemoryStream(Encoding.UTF8.GetBytes("FirstName,LastName,Age\r\n")));
        var extractor = new CsvExtractor<PersonRecord>(reader);

        // For a caller-supplied extractor the setter is recorded and replayed at materialization,
        // where the extractor's own SkipItemCount setter rejects a negative count. (InitialRecordIndex
        // is validated eagerly by the builder, so it cannot reach the replay.)
        var builder = EtlPipeline
            .Create()
            .CsvExtractor(extractor)
            .SkipItemCount(-1);

        var exception = Assert.Throws<ArgumentOutOfRangeException>(() => builder.AsAsyncEnumerable());
        Assert.Equal("value", exception.ParamName);
    }



    [Fact]
    public async Task Path_based_source_releases_its_file_handle_after_a_faulted_run()
    {
        var source = WriteTempFile("fault.csv", "FirstName,LastName,Age\r\nAlice,Smith,30\r\n");
        var target = Path.Combine(_tempDir, "fault-out.csv");

        var run = EtlPipeline
            .Create()
            .CsvExtractor<PersonRecord>(source)
            .Through(ThrowOnFirst)
            .CsvLoader(target)
            .RunAsync();

        // Awaiting a Task not started in this context is the exact test shape
        // xunit intends for RunAsync-style faulted-run assertions.
#pragma warning disable VSTHRD003
        await Assert.ThrowsAsync<InvalidOperationException>(() => run);
#pragma warning restore VSTHRD003

        // The reader must have been disposed even though the pipeline threw.
        FileHandleAssert.Released(source);
    }


    [Fact]
    public async Task ThrowOnFirst_test_double_completes_on_an_empty_source_and_has_no_current_element()
    {
        var enumerator = ThrowOnFirst(AsyncEnumerable.Empty<PersonRecord>()).GetAsyncEnumerator();

        Assert.False(await enumerator.MoveNextAsync());
        Assert.Throws<InvalidOperationException>(() => enumerator.Current);

        await enumerator.DisposeAsync();
    }


    [Fact]
    public void First_pipeline_operator_narrows_the_builder_off_the_configuration_surface()
    {
        using var source = new StreamReader(new MemoryStream(Encoding.UTF8.GetBytes("FirstName,LastName,Age\r\nAlice,Smith,30\r\n")));

        var builder = EtlPipeline
            .Create()
            .CsvExtractor<PersonRecord>(source);
        IEtlPipeline<PersonRecord> narrowed = builder.Through(FilterAdults);

        Assert.False(narrowed is ICsvExtractorBuilder<PersonRecord>);
    }


    [Fact]
    public async Task Configuring_a_caller_supplied_extractor_leaves_its_other_properties_alone()
    {
        // Regression guard: the builder folds configuration into an options record for sources it
        // constructs, but a caller-supplied extractor is already configured. Applying the whole
        // record to it would reset every property the caller set directly - here, Quote.
        // The builder only replays its mutations when the pipeline runs, so run it.
        var source = WriteTempFile("supplied.csv", "Alice;Smith;30\r\n");
        var target = Path.Combine(_tempDir, "supplied-out.csv");
        using var reader = new StreamReader(source);

        var extractor = new CsvExtractor<PersonRecord>
        (
            reader,
            new CsvExtractorOptions<PersonRecord>
            {
                Quote = '\'',
                HasHeaderRecord = false,
            }
        );

        await EtlPipeline
            .Create()
            .CsvExtractor(extractor)
            .Delimiter(";")
            .CsvLoader(target)
            .RunAsync();

        Assert.Equal(";", extractor.Delimiter);
        Assert.Equal('\'', extractor.Quote);
        Assert.False(extractor.HasHeaderRecord);
        Assert.Equal
        (
            "FirstName,LastName,Age\r\nAlice,Smith,30\r\n",
            File.ReadAllText(target)
        );
    }


    [Fact]
    public void Configuring_the_extractor_after_it_is_materialized_throws()
    {
        using var source = new StreamReader(new MemoryStream(Encoding.UTF8.GetBytes("FirstName,LastName,Age\r\nAlice,Smith,30\r\n")));

        var builder = EtlPipeline
            .Create()
            .CsvExtractor<PersonRecord>(source);
        _ = builder.Through(FilterAdults);

        Assert.Throws<InvalidOperationException>(() => builder.Delimiter(";"));
    }


    [Fact]
    public async Task Configuring_the_loader_after_it_has_run_throws_and_names_the_reason()
    {
        var source = WriteTempFile("guard.csv", "FirstName,LastName,Age\r\nAlice,Smith,30\r\n");
        var target = Path.Combine(_tempDir, "guard-out.csv");

        var builder = EtlPipeline
            .Create()
            .CsvExtractor<PersonRecord>(source)
            .CsvLoader(target);
        await builder.RunAsync();

        var ex = Assert.Throws<InvalidOperationException>(() => builder.Delimiter(";"));
        Assert.Equal
        (
            "The loader has already been run; configuration setters can no longer be applied.",
            ex.Message
        );
        Assert.Throws<InvalidOperationException>(() => builder.Encoding(Encoding.Unicode));
    }


    [Fact]
    public void Configuring_the_extractor_after_it_is_materialized_names_the_reason()
    {
        using var source = new StreamReader(new MemoryStream(Encoding.UTF8.GetBytes("FirstName,LastName,Age\r\nAlice,Smith,30\r\n")));

        var builder = EtlPipeline
            .Create()
            .CsvExtractor<PersonRecord>(source);
        _ = builder.Through(FilterAdults);

        var ex = Assert.Throws<InvalidOperationException>(() => builder.Delimiter(";"));

        Assert.Equal
        (
            "The extractor has already been materialized by a pipeline operator; configuration setters can no longer be applied.",
            ex.Message
        );
    }


    [Fact]
    public void Encoding_and_observation_callbacks_after_the_extractor_is_materialized_throw()
    {
        using var source = new StreamReader(new MemoryStream(Encoding.UTF8.GetBytes("FirstName,LastName,Age\r\nAlice,Smith,30\r\n")));

        var builder = EtlPipeline
            .Create()
            .CsvExtractor<PersonRecord>(source);
        _ = builder.Through(FilterAdults);

        Assert.Throws<InvalidOperationException>(() => builder.Encoding(Encoding.UTF8));
        Assert.Throws<InvalidOperationException>(() => builder.BadDataFound(_ => { }));
        Assert.Throws<InvalidOperationException>(() => builder.ReadingExceptionOccurred(_ => { }));
    }


    [Fact]
    public async Task Path_based_source_detects_the_encoding_from_a_byte_order_mark()
    {
        // The builder's default encoding is UTF-8; a UTF-16 file with a BOM still reads correctly
        // because the reader it opens honours the BOM.
        var source = Path.Combine(_tempDir, "utf16.csv");
        File.WriteAllText(source, "FirstName,LastName,Age\r\nZoë,Smith,30\r\n", new UnicodeEncoding(bigEndian: false, byteOrderMark: true));

        var rows = new List<PersonRecord>();
        var pipeline = EtlPipeline
            .Create()
            .CsvExtractor<PersonRecord>(source)
            .AsAsyncEnumerable();
        await foreach (var row in pipeline)
        {
            rows.Add(row);
        }

        var person = Assert.Single(rows);
        Assert.Equal("Zoë", person.FirstName);
        Assert.Equal(30, person.Age);
    }


    [Fact]
    public async Task Path_based_sink_replaces_an_existing_file_instead_of_appending()
    {
        var target = WriteTempFile("existing-target.csv", "stale,content\r\n");
        using var sourceReader = ReaderOver("FirstName,LastName,Age\r\nAlice,Smith,30\r\n");

        await EtlPipeline
            .Create()
            .CsvExtractor(new CsvExtractor<PersonRecord>(sourceReader))
            .CsvLoader(target)
            .RunAsync();

        Assert.Equal
        (
            "FirstName,LastName,Age\r\nAlice,Smith,30\r\n",
            File.ReadAllText(target)
        );
    }


    [Fact]
    public async Task Configuring_a_caller_supplied_loader_applies_the_setter_to_it()
    {
        using var targetStream = new MemoryStream();
        using var targetWriter = new StreamWriter(targetStream, Utf8NoBom, 1024, leaveOpen: true);
        var loader = new CsvLoader<PersonRecord>
        (
            targetWriter,
            new CsvLoaderOptions<PersonRecord>
            {
                LeaveOpen = true,
            }
        );
        using var sourceReader = ReaderOver("FirstName,LastName,Age\r\nAlice,Smith,30\r\n");

        await EtlPipeline
            .Create()
            .CsvExtractor(new CsvExtractor<PersonRecord>(sourceReader))
            .CsvLoader(loader)
            .Delimiter(";")
            .RunAsync();

        targetWriter.Flush();

        Assert.Equal(";", loader.Delimiter);
        Assert.Equal
        (
            "FirstName;LastName;Age\r\nAlice;Smith;30\r\n",
            Utf8NoBom.GetString(targetStream.ToArray())
        );
    }


    [Fact]
    public void CsvExtractor_factories_reject_null_arguments()
    {
        var pipeline = EtlPipeline.Create();

        using var reader = ReaderOver("FirstName,LastName,Age\r\n");
        var extractor = new CsvExtractor<PersonRecord>(reader);

        // Null pipeline receiver — every overload.
        Assert.Throws<ArgumentNullException>(() => ((EtlPipeline)null!).CsvExtractor<PersonRecord>("x.csv"));
        Assert.Throws<ArgumentNullException>(() => ((EtlPipeline)null!).CsvExtractor<PersonRecord>(reader));
        Assert.Throws<ArgumentNullException>(() => ((EtlPipeline)null!).CsvExtractor(extractor));

        // Null argument — every overload.
        Assert.Throws<ArgumentNullException>(() => pipeline.CsvExtractor<PersonRecord>((string)null!));
        Assert.Throws<ArgumentNullException>(() => pipeline.CsvExtractor<PersonRecord>((StreamReader)null!));
        Assert.Throws<ArgumentNullException>(() => pipeline.CsvExtractor((CsvExtractor<PersonRecord>)null!));
    }


    [Fact]
    public void CsvLoader_terminators_reject_null_arguments()
    {
        var source = WriteTempFile("guard.csv", "FirstName,LastName,Age\r\nAlice,Smith,30\r\n");
        var pipeline = EtlPipeline
            .Create()
            .CsvExtractor<PersonRecord>(source);

        using var writer = new StreamWriter(new MemoryStream(), Utf8NoBom);
        var loader = new CsvLoader<PersonRecord>
        (
            writer,
            new CsvLoaderOptions<PersonRecord>
            {
                LeaveOpen = true,
            }
        );

        // Null pipeline receiver — every overload.
        Assert.Throws<ArgumentNullException>(() => ((IEtlPipeline<PersonRecord>)null!).CsvLoader("x.csv"));
        Assert.Throws<ArgumentNullException>(() => ((IEtlPipeline<PersonRecord>)null!).CsvLoader(writer));
        Assert.Throws<ArgumentNullException>(() => ((IEtlPipeline<PersonRecord>)null!).CsvLoader(loader));

        // Null argument — every overload.
        Assert.Throws<ArgumentNullException>(() => pipeline.CsvLoader((string)null!));
        Assert.Throws<ArgumentNullException>(() => pipeline.CsvLoader((StreamWriter)null!));
        Assert.Throws<ArgumentNullException>(() => pipeline.CsvLoader((CsvLoader<PersonRecord>)null!));
    }


    [Fact]
    public async Task Extractor_scalar_setters_apply_and_round_trip()
    {
        // Data with no comments, blank lines, quotes, or surrounding whitespace, so
        // Quote/Escape/Comment/AllowComments/IgnoreBlankLines/TrimOptions/Encoding are all
        // exercised without altering the round-tripped bytes.
        var source = WriteTempFile("scalars.csv", "FirstName,LastName,Age\r\nAlice,Smith,30\r\nBob,Jones,25\r\n");
        var target = Path.Combine(_tempDir, "scalars-out.csv");

        await EtlPipeline
            .Create()
            .CsvExtractor<PersonRecord>(source)
            .Quote('"')
            .Escape('"')
            .Comment('#')
            .AllowComments(true)
            .IgnoreBlankLines(true)
            .Encoding(Utf8NoBom)
            .TrimOptions(CsvTrimOptions.Trim)
            .CsvLoader(target)
            .RunAsync();

        Assert.Equal
        (
            "FirstName,LastName,Age\r\nAlice,Smith,30\r\nBob,Jones,25\r\n",
            File.ReadAllText(target)
        );
    }


    [Fact]
    public async Task Extractor_Quote_setter_reads_fields_wrapped_in_the_given_quote_character()
    {
        var source = WriteTempFile("xquote.csv", "FirstName,LastName,Age\r\n'Al,ice',Smith,30\r\n");
        var target = Path.Combine(_tempDir, "xquote-out.csv");

        await EtlPipeline
            .Create()
            .CsvExtractor<PersonRecord>(source)
            .Quote('\'')
            .CsvLoader(target)
            .RunAsync();

        Assert.Equal
        (
            "FirstName,LastName,Age\r\n\"Al,ice\",Smith,30\r\n",
            File.ReadAllText(target)
        );
    }


    [Fact]
    public async Task Extractor_Escape_setter_reads_a_quote_escaped_with_the_given_character()
    {
        var source = WriteTempFile("xescape.csv", "FirstName,LastName,Age\r\n\"Al\\\"ice\",Smith,30\r\n");
        var target = Path.Combine(_tempDir, "xescape-out.csv");

        await EtlPipeline
            .Create()
            .CsvExtractor<PersonRecord>(source)
            .Escape('\\')
            .CsvLoader(target)
            .RunAsync();

        Assert.Equal
        (
            "FirstName,LastName,Age\r\n\"Al\"\"ice\",Smith,30\r\n",
            File.ReadAllText(target)
        );
    }


    [Fact]
    public async Task Extractor_Comment_setter_skips_lines_starting_with_the_given_character()
    {
        var source = WriteTempFile("xcomment.csv", "FirstName,LastName,Age\r\n; a note\r\nAlice,Smith,30\r\n");
        var target = Path.Combine(_tempDir, "xcomment-out.csv");

        await EtlPipeline
            .Create()
            .CsvExtractor<PersonRecord>(source)
            .Comment(';')
            .AllowComments(true)
            .CsvLoader(target)
            .RunAsync();

        Assert.Equal
        (
            "FirstName,LastName,Age\r\nAlice,Smith,30\r\n",
            File.ReadAllText(target)
        );
    }


    [Fact]
    public async Task Extractor_TrimOptions_setter_trims_padded_fields()
    {
        var source = WriteTempFile("xtrim.csv", "FirstName,LastName,Age\r\n  Alice  , Smith ,30\r\n");
        var target = Path.Combine(_tempDir, "xtrim-out.csv");

        await EtlPipeline
            .Create()
            .CsvExtractor<PersonRecord>(source)
            .TrimOptions(CsvTrimOptions.Trim)
            .CsvLoader(target)
            .RunAsync();

        Assert.Equal
        (
            "FirstName,LastName,Age\r\nAlice,Smith,30\r\n",
            File.ReadAllText(target)
        );
    }


    [Fact]
    public async Task Extractor_IgnoreBlankLines_false_reads_a_blank_line_as_a_record()
    {
        // The default (true) skips the blank line; false hands it to the parser as a record with
        // no Age, which int cannot hold.
        var source = WriteTempFile("xblank.csv", "FirstName,LastName,Age\r\nAlice,Smith,30\r\n\r\nBob,Jones,25\r\n");
        var target = Path.Combine(_tempDir, "xblank-out.csv");

        var pipeline = EtlPipeline
            .Create()
            .CsvExtractor<PersonRecord>(source)
            .IgnoreBlankLines(false)
            .CsvLoader(target);

        // The blank line is line 3; reading it as a record leaves Age missing.
        var ex = await Assert.ThrowsAsync<CsvDataException>(() => pipeline.RunAsync());

        Assert.Equal
        (
            (CsvDataErrorKind.MissingField, 3),
            (ex.Kind, ex.LineNumber)
        );
    }


    [Fact]
    public async Task Extractor_Encoding_setter_decodes_the_source_with_the_given_encoding()
    {
        // 0xE9 is 'é' in Latin-1 and an invalid byte in UTF-8, so the default would not read "Zoé".
        var latin1 = Encoding.GetEncoding(28591);
        var source = Path.Combine(_tempDir, "xlatin1.csv");
        File.WriteAllText(source, "FirstName,LastName,Age\r\nZo\u00e9,Smith,30\r\n", latin1);
        var target = Path.Combine(_tempDir, "xlatin1-out.csv");

        await EtlPipeline
            .Create()
            .CsvExtractor<PersonRecord>(source)
            .Encoding(latin1)
            .CsvLoader(target)
            .RunAsync();

        Assert.Equal
        (
            "FirstName,LastName,Age\r\nZo\u00e9,Smith,30\r\n",
            File.ReadAllText(target, Utf8NoBom)
        );
    }


    [Fact]
    public async Task Extractor_InitialRecordIndex_skips_leading_lines()
    {
        // InitialRecordIndex is 1-based over raw lines; 2 makes line 2 the header, skipping the banner.
        var source = WriteTempFile("banner.csv", "BANNER LINE\r\nFirstName,LastName,Age\r\nAlice,Smith,30\r\n");
        var target = Path.Combine(_tempDir, "banner-out.csv");

        await EtlPipeline
            .Create()
            .CsvExtractor<PersonRecord>(source)
            .InitialRecordIndex(2)
            .CsvLoader(target)
            .RunAsync();

        Assert.Equal
        (
            "FirstName,LastName,Age\r\nAlice,Smith,30\r\n",
            File.ReadAllText(target)
        );
    }


    [Fact]
    public async Task Extractor_ColumnMaps_bind_columns_by_index()
    {
        // Headerless, positionally-ordered LastName,FirstName,Age remapped onto the record.
        var source = WriteTempFile("maps.csv", "Smith,Alice,30\r\n");
        var target = Path.Combine(_tempDir, "maps-out.csv");

        var maps = new List<CsvColumnMap>
        {
            new(nameof(PersonRecord.LastName)) { Index = 0 },
            new(nameof(PersonRecord.FirstName)) { Index = 1 },
            new(nameof(PersonRecord.Age)) { Index = 2 },
        };

        await EtlPipeline
            .Create()
            .CsvExtractor<PersonRecord>(source)
            .HasHeaderRecord(false)
            .ColumnMaps(maps)
            .CsvLoader(target)
            .HasHeaderRecord(false)
            .RunAsync();

        Assert.Equal("Alice,Smith,30\r\n", File.ReadAllText(target));
    }


    [Fact]
    public async Task Extractor_BadDataFound_and_ReadingExceptionOccurred_handlers_are_invoked()
    {
        // Row 2 has a stray quote (bad data, tolerated); row 3 has an Age that does not convert,
        // which the default fail-fast ErrorPolicy turns into an abort after the observer fires.
        var source = WriteTempFile("handlers.csv", "FirstName,LastName,Age\r\nAl\"ice,Smith,30\r\nBob,Jones,not-a-number\r\n");
        var target = Path.Combine(_tempDir, "handlers-out.csv");
        var badData = new SyncProgress<CsvBadDataInfo>();
        var readingExceptions = new SyncProgress<CsvReadingExceptionInfo>();

        await Assert.ThrowsAsync<CsvDataException>
        (
            async () => await EtlPipeline
                .Create()
                .CsvExtractor<PersonRecord>(source)
                .BadDataFound(badData.Report)
                .ReadingExceptionOccurred(readingExceptions.Report)
                .CsvLoader(target)
                .RunAsync()
        );

        Assert.Equal(1, badData.CallCount);
        Assert.Equal(1, readingExceptions.CallCount);
    }


    [Fact]
    public async Task Extractor_AsAsyncEnumerable_yields_configured_records()
    {
        var source = WriteTempFile("enum.csv", "FirstName,LastName,Age\r\nAlice,Smith,30\r\nBob,Jones,25\r\n");

        var names = new List<string>();

        var pipeline = EtlPipeline
            .Create()
            .CsvExtractor<PersonRecord>(source)
            .AsAsyncEnumerable();
        await foreach (var person in pipeline)
        {
            names.Add(person.FirstName);
        }

        Assert.Equal(new[] { "Alice", "Bob" }, names);
    }


    [Fact]
    public async Task Extractor_To_loader_terminates_the_pipeline()
    {
        var source = WriteTempFile("to.csv", "FirstName,LastName,Age\r\nAlice,Smith,30\r\n");
        var target = Path.Combine(_tempDir, "to-out.csv");

        var loader = new CsvLoader<PersonRecord>(new StreamWriter(target, append: false, Utf8NoBom)) { LeaveOpen = false };

        await EtlPipeline
            .Create()
            .CsvExtractor<PersonRecord>(source)
            .To(loader)
            .RunAsync();

        Assert.Equal
        (
            "FirstName,LastName,Age\r\nAlice,Smith,30\r\n",
            File.ReadAllText(target)
        );
    }


    [Fact]
    public async Task Extractor_Through_cancellation_aware_stage_runs()
    {
        var source = WriteTempFile("through-ct.csv", "FirstName,LastName,Age\r\nAlice,Smith,30\r\nBob,Jones,25\r\n");
        var target = Path.Combine(_tempDir, "through-ct-out.csv");

        await EtlPipeline
            .Create()
            .CsvExtractor<PersonRecord>(source)
            .Through(FilterAdultsWithCancellation)
            .CsvLoader(target)
            .RunAsync();

        Assert.Equal
        (
            "FirstName,LastName,Age\r\nAlice,Smith,30\r\n",
            File.ReadAllText(target)
        );
    }


    [Fact]
    public void Extractor_setters_reject_null_arguments()
    {
        var source = WriteTempFile("xguard.csv", "FirstName,LastName,Age\r\nAlice,Smith,30\r\n");
        var builder = EtlPipeline
            .Create()
            .CsvExtractor<PersonRecord>(source);

        Assert.Throws<ArgumentNullException>(() => builder.Delimiter(null!));
        Assert.Throws<ArgumentNullException>(() => builder.Encoding(null!));
        Assert.Throws<ArgumentNullException>(() => builder.ColumnMaps(null!));
        Assert.Throws<ArgumentNullException>(() => builder.BadDataFound(null!));
        Assert.Throws<ArgumentNullException>(() => builder.ReadingExceptionOccurred(null!));
    }


    [Fact]
    public async Task Loader_scalar_setters_apply_and_round_trip()
    {
        var source = WriteTempFile("lscalars.csv", "FirstName,LastName,Age\r\nAlice,Smith,30\r\n");
        var target = Path.Combine(_tempDir, "lscalars-out.csv");

        await EtlPipeline
            .Create()
            .CsvExtractor<PersonRecord>(source)
            .CsvLoader(target)
            .Quote('"')
            .Escape('"')
            .NewLine("\r\n")
            .TrimOptions(CsvTrimOptions.None)
            .ShouldQuote(_ => false)
            .RunAsync();

        Assert.Equal
        (
            "FirstName,LastName,Age\r\nAlice,Smith,30\r\n",
            File.ReadAllText(target)
        );
    }


    [Fact]
    public async Task Loader_NewLine_setter_ends_each_record_with_the_given_newline()
    {
        var source = WriteTempFile("lnewline.csv", "FirstName,LastName,Age\r\nAlice,Smith,30\r\n");
        var target = Path.Combine(_tempDir, "lnewline-out.csv");

        await EtlPipeline
            .Create()
            .CsvExtractor<PersonRecord>(source)
            .CsvLoader(target)
            .NewLine("\n")
            .RunAsync();

        Assert.Equal
        (
            "FirstName,LastName,Age\nAlice,Smith,30\n",
            File.ReadAllText(target)
        );
    }


    [Fact]
    public async Task Loader_ShouldQuote_and_Quote_setters_quote_every_field_with_the_given_character()
    {
        var source = WriteTempFile("lquote.csv", "FirstName,LastName,Age\r\nAlice,Smith,30\r\n");
        var target = Path.Combine(_tempDir, "lquote-out.csv");

        await EtlPipeline
            .Create()
            .CsvExtractor<PersonRecord>(source)
            .CsvLoader(target)
            .Quote('\'')
            .ShouldQuote(_ => true)
            .RunAsync();

        Assert.Equal
        (
            "'FirstName','LastName','Age'\r\n'Alice','Smith','30'\r\n",
            File.ReadAllText(target)
        );
    }


    [Fact]
    public async Task Loader_Encoding_setter_writes_the_destination_in_the_given_encoding()
    {
        var latin1 = Encoding.GetEncoding(28591);
        var source = WriteTempFile("llatin1.csv", "FirstName,LastName,Age\r\nZo\u00e9,Smith,30\r\n");
        var target = Path.Combine(_tempDir, "llatin1-out.csv");

        await EtlPipeline
            .Create()
            .CsvExtractor<PersonRecord>(source)
            .CsvLoader(target)
            .Encoding(latin1)
            .RunAsync();

        // One byte for 'é' (Latin-1), not the two UTF-8 would write.
        Assert.Equal
        (
            latin1.GetBytes("FirstName,LastName,Age\r\nZo\u00e9,Smith,30\r\n"),
            File.ReadAllBytes(target)
        );
    }


    [Fact]
    public async Task Loader_Escape_setter_escapes_a_quote_with_the_given_character()
    {
        var source = WriteTempFile("lescape.csv", "FirstName,LastName,Age\r\n\"Al\"\"ice\",Smith,30\r\n");
        var target = Path.Combine(_tempDir, "lescape-out.csv");

        await EtlPipeline
            .Create()
            .CsvExtractor<PersonRecord>(source)
            .CsvLoader(target)
            .Escape('\\')
            .RunAsync();

        Assert.Equal
        (
            "FirstName,LastName,Age\r\n\"Al\\\"ice\",Smith,30\r\n",
            File.ReadAllText(target)
        );
    }


    [Fact]
    public async Task Loader_TrimOptions_setter_trims_padded_fields_on_write()
    {
        // The extractor keeps the padding (default TrimOptions.None); the loader removes it.
        var source = WriteTempFile("ltrim.csv", "FirstName,LastName,Age\r\n  Alice  , Smith ,30\r\n");
        var target = Path.Combine(_tempDir, "ltrim-out.csv");

        await EtlPipeline
            .Create()
            .CsvExtractor<PersonRecord>(source)
            .CsvLoader(target)
            .TrimOptions(CsvTrimOptions.Trim)
            .RunAsync();

        Assert.Equal
        (
            "FirstName,LastName,Age\r\nAlice,Smith,30\r\n",
            File.ReadAllText(target)
        );
    }


    [Fact]
    public async Task Loader_ColumnMaps_control_output_columns()
    {
        var source = WriteTempFile("lmaps.csv", "FirstName,LastName,Age\r\nAlice,Smith,30\r\n");
        var target = Path.Combine(_tempDir, "lmaps-out.csv");

        var maps = new List<CsvColumnMap>
        {
            new(nameof(PersonRecord.LastName)) { Index = 0 },
            new(nameof(PersonRecord.FirstName)) { Index = 1 },
            new(nameof(PersonRecord.Age)) { Index = 2 },
        };

        await EtlPipeline
            .Create()
            .CsvExtractor<PersonRecord>(source)
            .CsvLoader(target)
            .HasHeaderRecord(false)
            .ColumnMaps(maps)
            .RunAsync();

        Assert.Equal("Smith,Alice,30\r\n", File.ReadAllText(target));
    }


    [Fact]
    public void Loader_setters_reject_null_arguments()
    {
        var source = WriteTempFile("lguard.csv", "FirstName,LastName,Age\r\nAlice,Smith,30\r\n");
        var loader = EtlPipeline
            .Create()
            .CsvExtractor<PersonRecord>(source)
            .CsvLoader(Path.Combine(_tempDir, "lguard-out.csv"));

        Assert.Throws<ArgumentNullException>(() => loader.Delimiter(null!));
        Assert.Throws<ArgumentNullException>(() => loader.NewLine(null!));
        Assert.Throws<ArgumentNullException>(() => loader.Encoding(null!));
        Assert.Throws<ArgumentNullException>(() => loader.ShouldQuote(null!));
        Assert.Throws<ArgumentNullException>(() => loader.ColumnMaps(null!));
    }


    private static readonly UTF8Encoding Utf8NoBom = new(encoderShouldEmitUTF8Identifier: false);


    private static async IAsyncEnumerable<PersonRecord> FilterAdults(IAsyncEnumerable<PersonRecord> source)
    {
        await foreach (var person in source.ConfigureAwait(false))
        {
            if (person.Age >= 30)
            {
                yield return person;
            }
        }
    }


    private static async IAsyncEnumerable<PersonRecord> FilterAdultsWithCancellation
    (
        IAsyncEnumerable<PersonRecord> source,
        [EnumeratorCancellation] CancellationToken token
    )
    {
        await foreach (var person in source.WithCancellation(token).ConfigureAwait(false))
        {
            if (person.Age >= 30)
            {
                yield return person;
            }
        }
    }


    private static async IAsyncEnumerable<PersonRecord> UppercaseLastNames(IAsyncEnumerable<PersonRecord> source)
    {
        await foreach (var person in source.ConfigureAwait(false))
        {
            yield return person with { LastName = person.LastName.ToUpperInvariant() };
        }
    }


    // Throws on the first element to exercise the pipeline's faulted-run cleanup path.
    // Hand-written rather than an async iterator: an iterator that always throws still
    // needs a trailing `yield break`, a line that never runs.
    private static IAsyncEnumerable<PersonRecord> ThrowOnFirst(IAsyncEnumerable<PersonRecord> source) =>
        new ThrowOnFirstEnumerable(source);



    private sealed class ThrowOnFirstEnumerable : IAsyncEnumerable<PersonRecord>
    {
        private readonly IAsyncEnumerable<PersonRecord> _source;


        public ThrowOnFirstEnumerable(IAsyncEnumerable<PersonRecord> source) => _source = source;


        public IAsyncEnumerator<PersonRecord> GetAsyncEnumerator(CancellationToken cancellationToken = default) =>
            new ThrowOnFirstEnumerator(_source.GetAsyncEnumerator(cancellationToken));
    }



    private sealed class ThrowOnFirstEnumerator : IAsyncEnumerator<PersonRecord>
    {
        private readonly IAsyncEnumerator<PersonRecord> _inner;


        public ThrowOnFirstEnumerator(IAsyncEnumerator<PersonRecord> inner) => _inner = inner;


        // MoveNextAsync never returns true, so there is never a current element.
        public PersonRecord Current => throw new InvalidOperationException("no current element");


        public async ValueTask<bool> MoveNextAsync() =>
            await _inner.MoveNextAsync().ConfigureAwait(false) ? throw new InvalidOperationException("boom") : false;


        public ValueTask DisposeAsync() => _inner.DisposeAsync();
    }


    [Fact]
    public async Task Extractor_InitialRecordIndex_of_1_is_accepted_and_reads_from_the_first_line()
    {
        var source = WriteTempFile("index-one.csv", "FirstName,LastName,Age\r\nAlice,Smith,30\r\n");

        var rows = new List<PersonRecord>();
        await foreach
        (
            var row in EtlPipeline
                .Create()
                .CsvExtractor<PersonRecord>(source)
                .InitialRecordIndex(1)
                .AsAsyncEnumerable()
        )
        {
            rows.Add(row);
        }

        Assert.Equal("Alice", Assert.Single(rows).FirstName);
    }


    [Fact]
    public async Task Path_based_sink_writes_to_a_uniquely_named_sibling_temporary_file_while_running()
    {
        var target = Path.Combine(_tempDir, "named-out.csv");
        var seenDuringRun = new List<string>();

        await EtlPipeline
            .Create()
            .From(RecordsThenSnapshotAsync(seenDuringRun))
            .CsvLoader(target)
            .RunAsync();

        var name = Assert.Single(seenDuringRun);
        Assert.Matches(@"^named-out\.csv\.[0-9a-f]{32}\.tmp$", name);
        Assert.Empty(Directory.GetFiles(_tempDir, "*.tmp"));
    }


    [Fact]
    public async Task Path_based_sink_whose_loader_rejects_its_options_removes_the_temporary_file()
    {
        // The loader constructor rejects an empty delimiter after the temporary file is opened; the
        // builder must close and delete that file before the exception reaches the caller.
        using var sourceReader = ReaderOver("FirstName,LastName,Age\r\nAlice,Smith,30\r\n");
        var target = Path.Combine(_tempDir, "rejected-out.csv");

        var exception = await Assert.ThrowsAsync<ArgumentException>
        (
            async () => await EtlPipeline
                .Create()
                .CsvExtractor(new CsvExtractor<PersonRecord>(sourceReader))
                .CsvLoader(target)
                .Delimiter(string.Empty)
                .RunAsync()
        );

        Assert.Equal("options", exception.ParamName);
        Assert.False(File.Exists(target));
        Assert.Empty(Directory.GetFiles(_tempDir, "*.tmp"));
    }


    [Fact]
    public async Task Writer_based_sink_whose_loader_rejects_its_options_surfaces_the_original_exception()
    {
        // No temporary file exists on the writer route; the cleanup must not replace the
        // constructor's ArgumentException with one of its own.
        using var sourceReader = ReaderOver("FirstName,LastName,Age\r\nAlice,Smith,30\r\n");
        using var targetWriter = new StreamWriter(new MemoryStream(), Utf8NoBom);

        var exception = await Assert.ThrowsAsync<ArgumentException>
        (
            async () => await EtlPipeline
                .Create()
                .CsvExtractor(new CsvExtractor<PersonRecord>(sourceReader))
                .CsvLoader(targetWriter)
                .Delimiter(string.Empty)
                .RunAsync()
        );

        Assert.Equal("options", exception.ParamName);
    }


    [Fact]
    public void CsvExtractor_from_existing_extractor_when_a_second_operator_is_applied_does_not_replay_the_builder_settings()
    {
        // The first operator materializes the pipeline and applies the recorded settings once.
        // A second operator must reuse that pipeline, not replay Delimiter(";") over a change the
        // caller made to the extractor in between.
        using var sourceReader = ReaderOver("FirstName|LastName|Age\r\nAlice|Smith|30\r\n");
        var extractor = new CsvExtractor<PersonRecord>(sourceReader);
        var builder = EtlPipeline
            .Create()
            .CsvExtractor(extractor)
            .Delimiter(";");

        _ = builder.AsAsyncEnumerable();
        extractor.Delimiter = "|";
        _ = builder.AsAsyncEnumerable();

        Assert.Equal("|", extractor.Delimiter);
    }


    private async IAsyncEnumerable<PersonRecord> RecordsThenSnapshotAsync(List<string> seen)
    {
        yield return new PersonRecord { FirstName = "Alice", LastName = "Smith", Age = 30 };

        await Task.Yield();
        // Only the loader's temporary file exists at this point: the source is in memory and the
        // destination is created by the rename after the run.
        seen.AddRange(Directory.GetFiles(_tempDir).Select(f => Path.GetFileName(f)));

        yield return new PersonRecord { FirstName = "Bob", LastName = "Jones", Age = 25 };
    }


    private string WriteTempFile(string name, string content)
    {
        var path = Path.Combine(_tempDir, name);
        File.WriteAllText(path, content, Utf8NoBom);
        return path;
    }


    private static StreamReader ReaderOver(string content) => new(new MemoryStream(Utf8NoBom.GetBytes(content)), Utf8NoBom);
}
