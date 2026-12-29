using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Dynamic;
using System.Threading.Tasks;
using Xunit;

namespace Wolfgang.Etl.Csv.Tests.Unit;

// End-to-end pins for writes whose failures the parity suite cannot see, because the failing call is the
// same for CsvHelper and the library's binder (#931).
public class CsvDynamicRecordWriteTests
{
    [Fact]
    public async Task A_dynamic_record_type_cannot_write_a_header()
    {
        var error = await Assert.ThrowsAsync<CsvDataException>
        (
            () => CsvParityIo.WriteAsync(new CsvLoaderOptions<ExpandoObject>(), new ExpandoObject())
        );

        Assert.Equal
        (
            (CsvDataErrorKind.Write, 1, -1, (Exception?)null),
            (error.Kind, error.LineNumber, error.ColumnNumber, error.InnerException)
        );
    }



    [Fact]
    public async Task A_getter_failure_through_a_reflective_discriminator_surfaces_as_a_write_failure()
    {
        var options = new CsvLoaderOptions<Base>
        {
            HasHeaderRecord = false,
            Discriminator = new CsvDiscriminator<Base>
            {
                ColumnIndex = 0,
                Mapping = new Dictionary<string, Type>(StringComparer.Ordinal) { ["t"] = typeof(Throwing) },
            },
        };

        var error = await Assert.ThrowsAsync<CsvDataException>
        (
            () => CsvParityIo.WriteAsync(options, new Throwing())
        );

        Assert.Equal
        (
            (CsvDataErrorKind.Write, "boom"),
            (error.Kind, Assert.IsType<InvalidOperationException>(error.InnerException).Message)
        );
    }



    // ReSharper disable UnusedAutoPropertyAccessor.Global, UnusedMember.Global, CollectionNeverUpdated.Global -- the CSV engine reads them through reflection.
    [ExcludeFromCodeCoverage]
    public class Base
    {
        [CsvColumn(Name = "values")]
        public List<int>? Values { get; set; }
    }



    [ExcludeFromCodeCoverage]
    public sealed class Throwing : Base
    {
        public int Fail => Values is null ? throw new InvalidOperationException("boom") : Values.Count;
    }
}
