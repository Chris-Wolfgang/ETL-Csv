using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;

namespace Wolfgang.Etl.Csv.Engine;

/// <summary>
/// The reading half of the seam between <see cref="CsvExtractor{TRecord}"/> and the CSV engine (#930).
/// The extractor talks only to this interface; <see cref="CsvHelperRecordReader"/> is the one
/// implementation. A parse or binding failure surfaces as the library's <see cref="CsvDataException"/>;
/// nothing engine-specific crosses the seam. <see cref="Raised"/> tells a failure the engine reported
/// apart from one a caller's own callback threw.
/// </summary>
internal interface ICsvRecordReader : IDisposable
{
    /// <summary>
    /// Gets the physical line, in the source, on which the current record ends, counting the
    /// preamble lines skipped before the engine started reading. Once a read has found the end of
    /// input, gets the number of physical lines in the source, trailing blank lines included.
    /// </summary>
    int LineNumber { get; }



    /// <summary>
    /// Gets the raw text of the current record, as read from the source.
    /// </summary>
    string RawRecord { get; }



    /// <summary>
    /// Advances to the next record.
    /// </summary>
    /// <returns><see langword="true"/> when a record was read; <see langword="false"/> at the end of the source.</returns>
    /// <exception cref="CsvDataException">The record could not be parsed.</exception>
    Task<bool> ReadAsync();



    /// <summary>
    /// Takes the current record as the header.
    /// </summary>
    /// <exception cref="CsvDataException">The header could not be read.</exception>
    void ReadHeader();



    /// <summary>
    /// Checks the header against the members <typeparamref name="T"/> maps.
    /// </summary>
    /// <typeparam name="T">The record type whose mapping the header must satisfy.</typeparam>
    /// <exception cref="CsvDataException">The header lacks a required column.</exception>
    void ValidateHeader<[DynamicallyAccessedMembers(DynamicallyAccessedMemberTypes.PublicProperties)] T>();



    /// <summary>
    /// Returns whether the header has a column with the given name.
    /// </summary>
    /// <param name="name">The column name.</param>
    /// <returns><see langword="true"/> when the header names the column.</returns>
    /// <exception cref="CsvDataException">The column could not be looked up (for example, there is no header record).</exception>
    bool HasColumn(string name);



    /// <summary>
    /// Returns the field of the current record in the named column.
    /// </summary>
    /// <param name="name">The column name.</param>
    /// <returns>The field, or <see langword="null"/> when the record has no such field.</returns>
    /// <exception cref="CsvDataException">The field could not be read (for example, there is no header record to find the column by name).</exception>
    string? GetField(string name);



    /// <summary>
    /// Returns the field of the current record at the given 0-based index.
    /// </summary>
    /// <param name="index">The 0-based field index.</param>
    /// <returns>The field, or <see langword="null"/> when the record has no such field.</returns>
    /// <exception cref="CsvDataException">The field could not be read.</exception>
    string? GetField(int index);



    /// <summary>
    /// Binds the current record to <typeparamref name="T"/>.
    /// </summary>
    /// <typeparam name="T">The record type.</typeparam>
    /// <returns>The bound record.</returns>
    /// <exception cref="CsvDataException">A field could not be converted or a mapped field is missing.</exception>
    T? GetRecord<[DynamicallyAccessedMembers(DynamicallyAccessedMemberTypes.PublicProperties)] T>();



    /// <summary>
    /// Binds the current record to <paramref name="type"/>.
    /// </summary>
    /// <param name="type">The record type.</param>
    /// <returns>The bound record.</returns>
    /// <exception cref="CsvDataException">A field could not be converted or a mapped field is missing.</exception>
    object? GetRecord(Type type);



    /// <summary>
    /// Returns whether <paramref name="exception"/> is the failure this reader raised last.
    /// </summary>
    /// <param name="exception">The caught exception.</param>
    /// <returns><see langword="true"/> when the engine reported it.</returns>
    bool Raised(CsvDataException exception);
}
