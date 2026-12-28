using System;

namespace Wolfgang.Etl.Csv.Binding;

/// <summary>
/// A failure to write a record that the write path reports as a <see cref="CsvDataException"/> of kind
/// <see cref="CsvDataErrorKind.Write"/> (#931). Where it happened (the line and the field being written)
/// is added by the writer that raises it.
/// </summary>
internal sealed class CsvWriteFailure : Exception
{
    /// <summary>
    /// Initializes a new instance of the <see cref="CsvWriteFailure"/> class.
    /// </summary>
    /// <param name="message">What failed.</param>
    /// <param name="caller">The exception from the caller's own code that caused it, if any.</param>
    public CsvWriteFailure(string message, Exception? caller)
        : base(message, caller)
    {
    }
}
