using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using Xunit;

namespace Wolfgang.Etl.Csv.Tests.Unit;

/// <summary>
/// CsvHelper is confined to the library's <c>Engine/</c> folder (#797): no other source file may name the
/// CsvHelper namespace, so swapping the parser means changing only the engine.
/// <see cref="CsvHelperIsNotPublicTests"/> covers the public surface; this covers the code behind it.
/// </summary>
public sealed class CsvHelperStaysInEngineTests
{
    // A using directive, an alias target or a qualified name: "using CsvHelper;", "CsvHelper.Configuration",
    // "global::CsvHelper". The look-behind keeps type names such as CsvHelperRecordReader from matching.
    private static readonly Regex CsvHelperReference = new
    (
        @"(?<![\w.])(?:global::)?CsvHelper\s*[.;]",
        RegexOptions.CultureInvariant
    );



    [Fact]
    public async Task No_source_file_outside_Engine_references_the_CsvHelper_namespace()
    {
        var library = LocateLibraryDirectory(AppContext.BaseDirectory);
        var engine = Path.Combine(library, "Engine") + Path.DirectorySeparatorChar;

        var offenders = new List<string>();
        foreach (var file in SourceFiles(library).Where(f => !f.StartsWith(engine, StringComparison.OrdinalIgnoreCase)))
        {
            using var reader = new StreamReader(file);
            var text = await reader.ReadToEndAsync();
            if (CsvHelperReference.IsMatch(text))
            {
                offenders.Add(file.Substring(library.Length + 1));
            }
        }

        Assert.True
        (
            offenders.Count == 0,
            "CsvHelper is referenced outside Engine/:\n" + string.Join("\n", offenders)
        );
    }



    [Fact]
    public void The_scan_covers_the_engine_files_that_do_use_CsvHelper()
    {
        var library = LocateLibraryDirectory(AppContext.BaseDirectory);

        Assert.Contains
        (
            SourceFiles(library),
            file => file.EndsWith(Path.Combine("Engine", "CsvHelperRecordReader.cs"), StringComparison.OrdinalIgnoreCase)
        );
    }



    [Theory]
    [InlineData("using CsvHelper;")]
    [InlineData("using CsvHelper.Configuration;")]
    [InlineData("using CsvHelperTrimOptions = CsvHelper.Configuration.TrimOptions;")]
    [InlineData("var reader = new global::CsvHelper.CsvReader(parser);")]
    [InlineData("<Using Include=\"CsvHelper.TypeConversion\" />")]
    public void The_pattern_matches_a_reference_to_the_CsvHelper_namespace(string line)
    {
        Assert.Matches(CsvHelperReference, line);
    }



    [Theory]
    [InlineData("var reader = new CsvHelperRecordReader(settings);")]
    [InlineData("Engine.CsvHelper.Read();")]
    [InlineData("/// CsvHelper is an implementation detail")]
    public void The_pattern_ignores_names_that_only_contain_CsvHelper(string line)
    {
        Assert.DoesNotMatch(CsvHelperReference, line);
    }



    // Every .cs file of the library plus its project file, whose <Using> items would add a global using.
    // Build output under bin/ and obj/ is skipped.
    private static IEnumerable<string> SourceFiles(string library)
    {
        var separator = Path.DirectorySeparatorChar;
        return Directory
            .EnumerateFiles(library, "*.cs", SearchOption.AllDirectories)
            .Concat(Directory.EnumerateFiles(library, "*.csproj", SearchOption.TopDirectoryOnly))
            .Where
            (
                f => f.IndexOf($"{separator}bin{separator}", StringComparison.OrdinalIgnoreCase) < 0
                    && f.IndexOf($"{separator}obj{separator}", StringComparison.OrdinalIgnoreCase) < 0
            );
    }



    // Walks up from the test output folder to the repository and returns src/Wolfgang.Etl.Csv.
    private static string LocateLibraryDirectory(string start)
    {
        for (var dir = new DirectoryInfo(start); dir is not null; dir = dir.Parent)
        {
            var candidate = Path.Combine(dir.FullName, "src", "Wolfgang.Etl.Csv");
            if (File.Exists(Path.Combine(candidate, "Wolfgang.Etl.Csv.csproj")))
            {
                return candidate;
            }
        }

        throw new DirectoryNotFoundException
        (
            "Could not locate src/Wolfgang.Etl.Csv walking up from " + start
        );
    }
}
