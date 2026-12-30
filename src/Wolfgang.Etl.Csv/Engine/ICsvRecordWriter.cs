using System;
using System.Threading.Tasks;

namespace Wolfgang.Etl.Csv.Engine;

/// <summary>
/// The writing half of the seam between <see cref="CsvLoader{TRecord}"/> and the CSV engine (#930).
/// The loader talks to this interface, and to <see cref="CsvHelperRecordWriter{TRecord}.DiscardRecordAsync"/>
/// to withdraw a row that failed to write (#938); <see cref="CsvHelperRecordWriter{TRecord}"/> is the one
/// implementation. A write failure surfaces as the library's <see cref="CsvDataException"/>.
/// </summary>
/// <typeparam name="TRecord">The base record type the loader writes.</typeparam>
internal interface ICsvRecordWriter<in TRecord> : IAsyncDisposable
    where TRecord : notnull
{
    /// <summary>
    /// Writes the header fields for <typeparamref name="TRecord"/>'s mapping, without ending the row.
    /// </summary>
    /// <exception cref="CsvDataException">The header could not be written.</exception>
    void WriteHeader();



    /// <summary>
    /// Writes the fields of <paramref name="record"/> through <typeparamref name="TRecord"/>'s mapping,
    /// without ending the row.
    /// </summary>
    /// <param name="record">The record.</param>
    /// <exception cref="CsvDataException">A field could not be written.</exception>
    void WriteRecord(TRecord record);



    /// <summary>
    /// Writes the fields of <paramref name="record"/> through the mapping of its runtime type, without
    /// ending the row.
    /// </summary>
    /// <param name="record">The record.</param>
    /// <exception cref="CsvDataException">A field could not be written.</exception>
    void WriteRecordAsRuntimeType(TRecord record);



    /// <summary>
    /// Ends the current row.
    /// </summary>
    /// <returns>A task that completes when the row is ended.</returns>
    /// <exception cref="CsvDataException">The row could not be written.</exception>
    Task NextRecordAsync();



    /// <summary>
    /// Flushes buffered output to the destination.
    /// </summary>
    /// <returns>A task that completes when the output is flushed.</returns>
    Task FlushAsync();
}
