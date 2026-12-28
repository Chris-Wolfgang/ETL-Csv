using System;
using System.Diagnostics.CodeAnalysis;

namespace Wolfgang.Etl.Csv.Binding;

/// <summary>
/// A failure to write a record that the write path reports as a <see cref="CsvDataException"/> of kind
/// <see cref="CsvDataErrorKind.Write"/> (#931). Where it happened (the line and the field being written)
/// is added by the writer that raises it.
/// </summary>
[SuppressMessage("Design", "RCS1194:Implement exception constructors", Justification = "An internal signal with one shape; the write path turns it into a CsvDataException.")]
[SuppressMessage("Major Code Smell", "S3871:Exception types should be \"public\"", Justification = "Never escapes the library: the write path turns it into a CsvDataException.")]
[SuppressMessage("Naming", "S3376:Attribute, EventArgs, and Exception type names should end with the type being extended", Justification = "Named for what it carries, a write failure, rather than for how it travels.")]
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
