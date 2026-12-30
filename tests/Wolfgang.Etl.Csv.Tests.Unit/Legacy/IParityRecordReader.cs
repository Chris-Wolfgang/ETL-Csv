using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Wolfgang.Etl.Csv.Tests.Unit.Legacy;

/// <summary>
/// The reader operations a parity suite drives, so one scenario runs unchanged against CsvHelper's class
/// maps (<see cref="LegacyRecordReader"/>) and the library's binder (<see cref="BinderRecordReader"/>).
/// </summary>
internal interface IParityRecordReader : IDisposable
{
    /// <summary>
    /// Registers the run's layouts: the record type's and, for a polymorphic file, each concrete type's.
    /// </summary>
    /// <typeparam name="T">The base record type.</typeparam>
    /// <param name="columns">The explicit column mapping, or <see langword="null"/>.</param>
    /// <param name="discriminator">The discriminator, or <see langword="null"/>.</param>
    void Register<T>(IReadOnlyList<CsvColumnMap>? columns, CsvDiscriminator<T>? discriminator)
        where T : notnull;



    /// <summary>Advances to the next record.</summary>
    /// <returns><see langword="true"/> while records remain.</returns>
    Task<bool> ReadAsync();



    /// <summary>Reads the current record as the header.</summary>
    void ReadHeader();



    /// <summary>Validates the header against <typeparamref name="T"/>.</summary>
    /// <typeparam name="T">The record type.</typeparam>
    void ValidateHeader<T>();



    /// <summary>Gets a field of the current record by header name.</summary>
    /// <param name="name">The header name.</param>
    /// <returns>The field.</returns>
    string? GetField(string name);



    /// <summary>Gets a field of the current record by index.</summary>
    /// <param name="index">The zero-based index.</param>
    /// <returns>The field.</returns>
    string? GetField(int index);



    /// <summary>Binds the current record to <typeparamref name="T"/>.</summary>
    /// <typeparam name="T">The record type.</typeparam>
    /// <returns>The record.</returns>
    T? GetRecord<T>();



    /// <summary>Binds the current record to <paramref name="type"/>.</summary>
    /// <param name="type">The record type.</param>
    /// <returns>The record.</returns>
    object? GetRecord(Type type);
}
