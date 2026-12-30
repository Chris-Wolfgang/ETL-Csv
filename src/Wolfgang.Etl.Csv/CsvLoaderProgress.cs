using Wolfgang.Etl.Abstractions;

namespace Wolfgang.Etl.Csv;

/// <summary>
/// Progress report for CSV loading operations.
/// </summary>
/// <remarks>
/// Extends <see cref="Report"/> with the count of items skipped during loading,
/// the 1-based line number most recently written, and the counts of records that
/// failed validation (<see cref="CurrentInvalidItemCount"/>) and records that failed to write
/// and were skipped by the <c>ErrorPolicy</c> (<see cref="CurrentErrorItemCount"/>).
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
    /// The 1-based physical line most recently written, or <c>0</c>. See <see cref="CurrentLineNumber"/>.
    /// </param>
    /// <param name="currentInvalidItemCount">The number of records that failed validation so far.</param>
    public CsvLoaderProgress
    (
        int currentItemCount,
        int currentSkippedItemCount,
        int currentLineNumber,
        int currentInvalidItemCount
    )
        : this(currentItemCount, currentSkippedItemCount, currentLineNumber, currentInvalidItemCount, 0)
    {
    }



    /// <summary>
    /// Initializes a new instance of the <see cref="CsvLoaderProgress"/> class,
    /// including the counts of records rejected by a validator and records skipped by the <c>ErrorPolicy</c>.
    /// </summary>
    /// <param name="currentItemCount">The number of items loaded so far.</param>
    /// <param name="currentSkippedItemCount">The number of items skipped so far.</param>
    /// <param name="currentLineNumber">
    /// The 1-based physical line most recently written, or <c>0</c>. See <see cref="CurrentLineNumber"/>.
    /// </param>
    /// <param name="currentInvalidItemCount">The number of records that failed validation so far.</param>
    /// <param name="currentErrorItemCount">The number of records that failed to write and were skipped by the <c>ErrorPolicy</c>.</param>
    public CsvLoaderProgress
    (
        int currentItemCount,
        int currentSkippedItemCount,
        int currentLineNumber,
        int currentInvalidItemCount,
        int currentErrorItemCount
    )
        : base(currentItemCount)
    {
        CurrentSkippedItemCount = currentSkippedItemCount;
        CurrentLineNumber = currentLineNumber;
        CurrentInvalidItemCount = currentInvalidItemCount;
        CurrentErrorItemCount = currentErrorItemCount;
    }



    /// <summary>
    /// Gets the number of items skipped so far during loading.
    /// </summary>
    public int CurrentSkippedItemCount { get; }



    /// <summary>
    /// Gets the 1-based physical line of the destination most recently written, or <c>0</c> before
    /// anything has been written.
    /// </summary>
    /// <remarks>
    /// This is a line in the output file, not a record count (that is
    /// <see cref="Report.CurrentItemCount"/>). The header, when written, is line 1, so the first record
    /// ends on line 2; a quoted field that contains a line break makes its record span more than one
    /// line, and the count follows the lines. A dry run writes nothing, so it stays <c>0</c>.
    /// </remarks>
    public int CurrentLineNumber { get; }



    /// <summary>
    /// Gets the number of records that failed one or more validators so far, across every
    /// <c>OnValidationFailure</c> policy (a <c>Continue</c>d record is still counted).
    /// </summary>
    public int CurrentInvalidItemCount { get; }



    /// <summary>
    /// Gets the number of records that failed to write and were skipped by the
    /// <c>ErrorPolicy</c>. Zero under the default fail-fast policy.
    /// </summary>
    public int CurrentErrorItemCount { get; }
}
