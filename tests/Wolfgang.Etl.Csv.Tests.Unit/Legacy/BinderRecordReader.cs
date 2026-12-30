using System;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;
using Wolfgang.Etl.Csv.Binding;
using Wolfgang.Etl.Csv.Engine;

namespace Wolfgang.Etl.Csv.Tests.Unit.Legacy;

/// <summary>
/// The library side of a parity suite: the library's <see cref="CsvHelperRecordReader"/>, binding records
/// with the library's binder (#931).
/// </summary>
internal sealed class BinderRecordReader : IParityRecordReader
{
    private readonly CsvHelperRecordReader _reader;



    public BinderRecordReader
    (
        TextReader reader,
        CsvReadSettings settings,
        Action<CsvBadDataInfo> onBadData,
        Action<CsvReadingExceptionInfo> onReadingException
    )
    {
        _reader = new CsvHelperRecordReader(reader, settings, leaveOpen: false, preambleLineCount: 0, onBadData, onReadingException);
    }



    public void Register<T>(IReadOnlyList<CsvColumnMap>? columns, CsvDiscriminator<T>? discriminator)
        where T : notnull =>
        _reader.RegisterBindings
        (
            CsvRecordBindings.For(typeof(T), columns),
            discriminator?.GetBindings() ?? Array.Empty<KeyValuePair<Type, CsvRecordBinding?>>()
        );



    public Task<bool> ReadAsync() => _reader.ReadAsync();



    public void ReadHeader() => _reader.ReadHeader();



    public void ValidateHeader<T>() => _reader.ValidateHeader<T>();



    public string? GetField(string name) => _reader.GetField(name);



    public string? GetField(int index) => _reader.GetField(index);



    public T? GetRecord<T>() => _reader.GetRecord<T>();



    public object? GetRecord(Type type) => _reader.GetRecord(type);



    public void Dispose() => _reader.Dispose();
}
