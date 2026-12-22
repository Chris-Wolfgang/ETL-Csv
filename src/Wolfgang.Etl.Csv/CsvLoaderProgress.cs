using Wolfgang.Etl.Abstractions;

namespace Wolfgang.Etl.Csv;

/// <summary>
/// Progress report for CSV loading operations.
/// </summary>
/// <remarks>
/// Extends <see cref="Report"/> with the count of items skipped during loading,
/// the 1-based line number most recently written, and the count of records that
/// failed validation (<see cref="CurrentInvalidItemCount"/>).
/// </remarks>
public record CsvLoaderProgress : Report
{
    /// <summary>
    /// Initializes a new instance of the <see cref="CsvLoaderProgress"/> class.
    /// </summary>
    /// <param name="currentItemCount">The number of items loaded so far.</param>
    /// <param name="currentSkippedItemCount">The number of items skipped so far.</param>
    /// <param name="currentLineNumber">
    /// The 1-based line number most recently written to the destination, or <c>0</c>
    /// before any line has been written.
    /// </param>
    public CsvLoaderProgress
    (
        int currentItemCount,
        int currentSkippedItemCount,
        int currentLineNumber
    )
        : this(currentItemCount, currentSkippedItemCount, currentLineNumber, 0)
    {
    }



    /// <summary>
    /// Initializes a new instance of the <see cref="CsvLoaderProgress"/> class,
    /// including the count of records rejected by a validator.
    /// </summary>
    /// <param name="currentItemCount">The number of items loaded so far.</param>
    /// <param name="currentSkippedItemCount">The number of items skipped so far.</param>
    /// <param name="currentLineNumber">
    /// The 1-based number of the row most recently written (the header, when written, is row 1), or
    /// <c>0</c>. See <see cref="CurrentLineNumber"/>.
    /// </param>
    /// <param name="currentInvalidItemCount">The number of records that failed validation so far.</param>
    public CsvLoaderProgress
    (
        int currentItemCount,
        int currentSkippedItemCount,
        int currentLineNumber,
        int currentInvalidItemCount
    )
        : base(currentItemCount)
    {
        CurrentSkippedItemCount = currentSkippedItemCount;
        CurrentLineNumber = currentLineNumber;
        CurrentInvalidItemCount = currentInvalidItemCount;
    }



    /// <summary>
    /// Gets the number of items skipped so far during loading.
    /// </summary>
    public int CurrentSkippedItemCount { get; }



    /// <summary>
    /// Gets the 1-based number of the row most recently written to the destination (the header,
    /// when written, is row 1), or <c>0</c> before any row has been written.
    /// </summary>
    /// <remarks>
    /// This counts CSV rows, not physical lines. It equals the physical line number unless a quoted
    /// field written so far contains a line break, in which case the row spans several lines and
    /// the physical line is higher.
    /// </remarks>
    public int CurrentLineNumber { get; }



    /// <summary>
    /// Gets the number of records that failed one or more validators so far, across every
    /// <c>OnValidationFailure</c> policy (a <c>Continue</c>d record is still counted).
    /// </summary>
    public int CurrentInvalidItemCount { get; }
}
