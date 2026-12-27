using System;

namespace Wolfgang.Etl.Csv;

/// <summary>
/// Thrown when CSV data cannot be read or written: a field that does not convert, a missing header
/// column or field, a malformed record, or a record that cannot be written.
/// </summary>
/// <remarks>
/// <para>
/// Every read and write failure of the CSV data reaches the caller as this type, both when it
/// propagates out of <c>ExtractAsync</c> / <c>LoadAsync</c> and as
/// <c>ItemErrorContext.Exception</c> in an extractor's <c>ErrorPolicy</c>. Inspect
/// <see cref="Kind"/> to tell the failures apart:
/// </para>
/// <code>
/// catch (CsvDataException ex) when (ex.Kind == CsvDataErrorKind.MissingHeader)
/// {
///     // ...
/// }
/// </code>
/// <para>
/// <see cref="Exception.InnerException"/> is <see langword="null"/> for a failure found in the CSV
/// data itself. It is set only when the failure started in the caller's own code, such as a property
/// getter or constructor that threw, and then holds that exception.
/// </para>
/// </remarks>
public sealed class CsvDataException : Exception
{
    /// <summary>
    /// Initializes a new instance of the <see cref="CsvDataException"/> class with the default
    /// exception message.
    /// </summary>
    /// <remarks>
    /// <see cref="Kind"/> is <see cref="CsvDataErrorKind.Other"/>, <see cref="LineNumber"/> and
    /// <see cref="ColumnNumber"/> are <c>-1</c>, and <see cref="ColumnName"/> and
    /// <see cref="RawRecord"/> are <see langword="null"/>.
    /// </remarks>
    public CsvDataException()
    {
        LineNumber = -1;
        ColumnNumber = -1;
    }



    /// <summary>
    /// Initializes a new instance of the <see cref="CsvDataException"/> class with a specified
    /// error message.
    /// </summary>
    /// <param name="message">The message that describes the error.</param>
    /// <remarks>The location properties are unknown, as for <see cref="CsvDataException()"/>.</remarks>
    public CsvDataException(string? message)
        : base(message)
    {
        LineNumber = -1;
        ColumnNumber = -1;
    }



    /// <summary>
    /// Initializes a new instance of the <see cref="CsvDataException"/> class with a specified
    /// error message and a reference to the inner exception that caused it.
    /// </summary>
    /// <param name="message">The message that describes the error.</param>
    /// <param name="innerException">The exception that is the cause of this exception, or <see langword="null"/>.</param>
    /// <remarks>The location properties are unknown, as for <see cref="CsvDataException()"/>.</remarks>
    public CsvDataException(string? message, Exception? innerException)
        : base(message, innerException)
    {
        LineNumber = -1;
        ColumnNumber = -1;
    }



    /// <summary>
    /// Initializes a new instance of the <see cref="CsvDataException"/> class with the failure's
    /// kind and location.
    /// </summary>
    /// <param name="kind">What failed.</param>
    /// <param name="message">The message that describes the error.</param>
    /// <param name="lineNumber">The 1-based physical line of the record, or <c>-1</c> when unknown.</param>
    /// <param name="columnNumber">The 1-based column of the failing field, or <c>-1</c> when unknown.</param>
    /// <param name="columnName">The header name of the failing column, or <see langword="null"/> when unknown.</param>
    /// <param name="rawRecord">The record's raw text as read from the source, or <see langword="null"/> when unavailable.</param>
    /// <param name="innerException">The caller's exception that caused the failure, or <see langword="null"/>.</param>
    public CsvDataException
    (
        CsvDataErrorKind kind,
        string? message,
        int lineNumber,
        int columnNumber,
        string? columnName,
        string? rawRecord,
        Exception? innerException
    )
        : base(message, innerException)
    {
        Kind = kind;
        LineNumber = lineNumber;
        ColumnNumber = columnNumber;
        ColumnName = columnName;
        RawRecord = rawRecord;
    }



    /// <summary>Gets what failed.</summary>
    public CsvDataErrorKind Kind { get; }



    /// <summary>
    /// Gets the 1-based physical line of the failing record, or <c>-1</c> when unknown. A record
    /// that spans several lines reports the line it ends on; lines skipped through
    /// <c>InitialRecordIndex</c> are counted. For a write failure it is the line the record would
    /// have started on.
    /// </summary>
    public int LineNumber { get; }



    /// <summary>Gets the 1-based column of the failing field, or <c>-1</c> when unknown.</summary>
    public int ColumnNumber { get; }



    /// <summary>
    /// Gets the header name of the failing column, or <see langword="null"/> when unknown. For
    /// <see cref="CsvDataErrorKind.MissingHeader"/> it is the name (or names, comma-separated)
    /// the header record lacks.
    /// </summary>
    public string? ColumnName { get; }



    /// <summary>
    /// Gets the failing record's raw text as read from the source, or <see langword="null"/> when
    /// unavailable (always for a write failure).
    /// </summary>
    public string? RawRecord { get; }
}
