using System;
using System.IO;
using System.Text;
using Wolfgang.Etl.Abstractions;
using Wolfgang.Etl.Csv.Tests.Unit.TestModels;
using Xunit;

// The existing-instance builder path forwards to the deprecated Delimiter setter.
#pragma warning disable CS0618

namespace Wolfgang.Etl.Csv.Tests.Unit;

// Regression tests for the thorough-review findings on builder option validation (#811) and the
// shared temp-file replace (#812).
public sealed class CsvBuilderAndFileReplaceRegressionTests : IDisposable
{
    private readonly string _tempDir;



    public CsvBuilderAndFileReplaceRegressionTests()
    {
        _tempDir = Path.Combine(Path.GetTempPath(), "etl-csv-file-replace-tests", Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(_tempDir);
    }



    public void Dispose() => Directory.Delete(_tempDir, recursive: true);



    [Fact]
    public void A_path_source_with_an_empty_Delimiter_fails_at_composition()
    {
        var source = Path.Combine(_tempDir, "src.csv");
        File.WriteAllText(source, "FirstName,LastName,Age\n");

        var ex = Assert.Throws<ArgumentException>
        (
            () => EtlPipeline
                .Create()
                .CsvExtractor<PersonRecord>(source)
                .Delimiter(string.Empty)
                .AsAsyncEnumerable()
        );

        Assert.Contains("Delimiter", ex.Message, StringComparison.Ordinal);
    }



    [Fact]
    public void Setting_an_empty_Delimiter_on_an_existing_extractor_fails_immediately()
    {
        var sut = new CsvExtractor<PersonRecord>(new StreamReader(new MemoryStream(Encoding.UTF8.GetBytes("FirstName\n"))));

        var ex = Assert.Throws<ArgumentException>(() => sut.Delimiter = string.Empty);

        Assert.Equal("value", ex.ParamName);
        Assert.StartsWith("Delimiter must not be null or empty.", ex.Message, StringComparison.Ordinal);
        Assert.Equal(",", sut.Delimiter);
    }



    [Fact]
    public void MoveOverwrite_creates_a_destination_that_does_not_exist()
    {
        var temporary = Write("first.tmp", "new");
        var destination = Path.Combine(_tempDir, "out.csv");

        AtomicFile.MoveOverwrite(temporary, destination);

        Assert.Equal("new", File.ReadAllText(destination));
        Assert.False(File.Exists(temporary));
    }



    [Fact]
    public void MoveOverwrite_replaces_an_existing_destination()
    {
        var destination = Write("out.csv", "old");
        var temporary = Write("second.tmp", "new");

        AtomicFile.MoveOverwrite(temporary, destination);

        Assert.Equal("new", File.ReadAllText(destination));
        Assert.False(File.Exists(temporary));
    }



    private string Write(string name, string content)
    {
        var path = Path.Combine(_tempDir, name);
        File.WriteAllText(path, content);
        return path;
    }
}
