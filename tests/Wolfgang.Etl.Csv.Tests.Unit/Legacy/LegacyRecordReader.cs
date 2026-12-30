using System;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;
using CsvHelper;
using CsvHelper.Configuration;
using Wolfgang.Etl.Csv.Engine;

namespace Wolfgang.Etl.Csv.Tests.Unit.Legacy;

/// <summary>
/// The CsvHelper side of a parity suite: reads with the same CsvHelper configuration as the library's
/// <see cref="CsvHelperRecordReader"/>, but binds records through CsvHelper's class maps
/// (<see cref="LegacyClassMaps"/>), reporting and translating every failure as the library's reader did
/// when it bound through them.
/// </summary>
internal sealed class LegacyRecordReader : IParityRecordReader
{
    private readonly CsvReader _csvReader;
    private readonly Action<CsvReadingExceptionInfo> _onReadingException;



    public LegacyRecordReader
    (
        TextReader reader,
        CsvReadSettings settings,
        Action<CsvBadDataInfo> onBadData,
        Action<CsvReadingExceptionInfo> onReadingException
    )
    {
        _onReadingException = onReadingException;

        var configuration = new CsvConfiguration(settings.Culture)
        {
            AllowComments = settings.AllowComments,
            BadDataFound = args => onBadData(ToCsvBadDataInfo(args)),
            Comment = settings.Comment,
            Delimiter = settings.Delimiter,
            Escape = settings.Escape,
            Encoding = settings.Encoding,
            HasHeaderRecord = settings.HasHeaderRecord,
            HeaderValidated = settings.IsPolymorphic ? null : ConfigurationFunctions.HeaderValidated,
            IgnoreBlankLines = settings.IgnoreBlankLines,
            MissingFieldFound = settings.IsPolymorphic ? null : ConfigurationFunctions.MissingFieldFound,
            Quote = settings.Quote,
            ReadingExceptionOccurred = OnReadingExceptionOccurred,
            TrimOptions = settings.TrimOptions.ToCsvHelper(),
        };

        _csvReader = new CsvReader(reader, configuration);
    }



    public void Register<T>(IReadOnlyList<CsvColumnMap>? columns, CsvDiscriminator<T>? discriminator)
        where T : notnull =>
        LegacyClassMaps.Register(_csvReader.Context, columns, discriminator);



    // Reading and the header are CsvHelper's on both sides, and no scenario makes them fail; a failure
    // here would surface untranslated and fail the comparison rather than pass it.
    public Task<bool> ReadAsync() => _csvReader.ReadAsync();



    public void ReadHeader() => _ = _csvReader.ReadHeader();



    public void ValidateHeader<T>()
    {
        try
        {
            _csvReader.ValidateHeader<T>();
        }
        catch (CsvHelperException ex)
        {
            throw Translate(ex);
        }
    }



    public string? GetField(string name) => _csvReader.GetField(name);



    public string? GetField(int index) => _csvReader.GetField(index);



    public T GetRecord<T>()
    {
        try
        {
            return _csvReader.GetRecord<T>();
        }
        catch (CsvHelperException ex)
        {
            throw Translate(ex);
        }
    }



    public object GetRecord(Type type)
    {
        try
        {
            return _csvReader.GetRecord(type);
        }
        catch (CsvHelperException ex)
        {
            throw Translate(ex);
        }
    }



    public void Dispose() => _csvReader.Dispose();



    private static CsvBadDataInfo ToCsvBadDataInfo(BadDataFoundArgs args)
    {
        var rawColumnIndex = args.Context.Reader!.CurrentIndex;

        return new CsvBadDataInfo
        (
            args.Context.Parser!.RawRow,
            rawColumnIndex >= 0 ? rawColumnIndex + 1 : -1,
            args.Field,
            args.RawRecord
        );
    }



    private static CsvDataException Translate(CsvHelperException exception) =>
        CsvParserErrors.FromRead(exception, preambleLineCount: 0);



    // Reports the failure, then returns true so CsvHelper rethrows it out of the read call.
    private bool OnReadingExceptionOccurred(ReadingExceptionOccurredArgs args)
    {
        _onReadingException(CsvHelperRecordReader.ToCsvReadingExceptionInfo(args.Exception.Context, preambleLineCount: 0, Translate(args.Exception)));
        return true;
    }
}
