using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using System.Threading.Tasks;
using CsvHelper;
using CsvHelper.Configuration;
using Wolfgang.Etl.Csv.Engine;

namespace Wolfgang.Etl.Csv.Tests.Unit.Legacy;

/// <summary>
/// The CsvHelper side of the write parity suite: writes with the same CsvHelper configuration as the
/// library's <see cref="CsvHelperRecordWriter{TRecord}"/>, but writes records through CsvHelper's class
/// maps (<see cref="LegacyClassMaps"/>), translating every failure as the library's writer did when it
/// wrote through them.
/// </summary>
/// <typeparam name="TRecord">The base record type.</typeparam>
internal sealed class LegacyRecordWriter<TRecord> : ICsvRecordWriter<TRecord>
    where TRecord : notnull
{
    private readonly CsvWriter _csvWriter;
    private readonly Func<int> _lineBeingWritten;



    public LegacyRecordWriter(TextWriter writer, CsvWriteSettings settings, Func<int> lineBeingWritten)
    {
        _lineBeingWritten = lineBeingWritten;

        var shouldQuote = settings.ShouldQuote;
        var configuration = new CsvConfiguration(settings.Culture)
        {
            Delimiter = settings.Delimiter,
            Escape = settings.Escape,
            Encoding = settings.Encoding,
            NewLine = settings.NewLine,
            Quote = settings.Quote,
            ShouldQuote = args => shouldQuote(args.Field, args.FieldType),
            TrimOptions = settings.TrimOptions.ToCsvHelper(),
        };

        _csvWriter = new CsvWriter(writer, configuration, leaveOpen: true);
    }



    /// <summary>
    /// Registers the class maps for the run.
    /// </summary>
    /// <param name="columns">The record type's column maps, or <see langword="null"/>.</param>
    /// <param name="discriminator">The discriminator, or <see langword="null"/>.</param>
    public void RegisterRecordMaps(IReadOnlyList<CsvColumnMap>? columns, CsvDiscriminator<TRecord>? discriminator) =>
        LegacyClassMaps.Register(_csvWriter.Context, columns, discriminator);



    public void WriteHeader()
    {
        try
        {
            _csvWriter.WriteHeader<TRecord>();
        }
        catch (CsvHelperException ex)
        {
            throw Translate(ex);
        }
    }



    public void WriteRecord(TRecord record)
    {
        try
        {
            _csvWriter.WriteRecord(record);
        }
        catch (CsvHelperException ex)
        {
            throw Translate(ex);
        }
    }



    // CsvWriter.WriteRecord<T> binds the map from the static T, so a mixed file is written by closing it
    // over each record's runtime type.
    public void WriteRecordAsRuntimeType(TRecord record)
    {
        try
        {
            _ = typeof(CsvWriter)
                .GetMethod(nameof(CsvWriter.WriteRecord))!
                .MakeGenericMethod(record.GetType())
                .Invoke(_csvWriter, new object[] { record });
        }
        catch (TargetInvocationException ex) when (ex.InnerException is CsvHelperException inner)
        {
            throw Translate(inner);
        }
    }



    // Ending a row is CsvHelper's on both sides, and no scenario makes it fail; a failure here would
    // surface untranslated and fail the comparison rather than pass it.
    public Task NextRecordAsync() => _csvWriter.NextRecordAsync();



    public Task FlushAsync() => _csvWriter.FlushAsync();



    public ValueTask DisposeAsync() => _csvWriter.DisposeAsync();



    private CsvDataException Translate(CsvHelperException exception) =>
        CsvParserErrors.FromWrite(exception, _lineBeingWritten());
}
