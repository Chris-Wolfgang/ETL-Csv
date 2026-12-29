using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;

namespace Wolfgang.Etl.Csv.Binding;

/// <summary>
/// A failure to bind a record that the read path reports as a <see cref="CsvDataException"/> (#931): the
/// kind and the detail sentence of the message. Where the failure happened (line, column, raw record)
/// is added by the reader that raises it.
/// </summary>
[SuppressMessage("Design", "RCS1194:Implement exception constructors", Justification = "An internal signal built only through its factory methods; the read path turns it into a CsvDataException.")]
[SuppressMessage("Major Code Smell", "S3871:Exception types should be \"public\"", Justification = "Never escapes the library: the read path turns it into a CsvDataException.")]
[SuppressMessage("Naming", "S3376:Attribute, EventArgs, and Exception type names should end with the type being extended", Justification = "Named for what it carries, a read failure, rather than for how it travels.")]
internal sealed class CsvReadFailure : Exception
{
    private CsvReadFailure(CsvDataErrorKind kind, string detail, Exception? caller, IReadOnlyList<string>? missingHeaders)
        : base(detail, caller)
    {
        Kind = kind;
        Caller = caller;
        MissingHeaders = missingHeaders;
    }



    /// <summary>Gets the kind of failure.</summary>
    public CsvDataErrorKind Kind { get; }



    /// <summary>Gets the detail sentence of the message.</summary>
    public string Detail => Message;



    /// <summary>Gets the exception from the caller's own code that caused the failure, if any.</summary>
    public Exception? Caller { get; }



    /// <summary>Gets the header names a header check found missing, for <see cref="CsvDataErrorKind.MissingHeader"/>.</summary>
    public IReadOnlyList<string>? MissingHeaders { get; }



    /// <summary>A field's text is not a valid value of the type it binds to.</summary>
    /// <param name="text">The text, or <see langword="null"/>, which reads as empty.</param>
    /// <param name="typeName">The name of the type reported in the message.</param>
    /// <returns>The failure.</returns>
    public static CsvReadFailure Conversion(string? text, string typeName) =>
        new
        (
            CsvDataErrorKind.Conversion,
            string.Format(CultureInfo.InvariantCulture, "The value '{0}' could not be converted to {1}.", text, typeName),
            caller: null,
            missingHeaders: null
        );



    /// <summary>The header lacks columns the record type requires.</summary>
    /// <param name="names">The missing names, in the order they were checked.</param>
    /// <returns>The failure.</returns>
    public static CsvReadFailure MissingHeader(IReadOnlyList<string> names) =>
        new
        (
            CsvDataErrorKind.MissingHeader,
            names.Count > 0
                ? "The header record has no column named " + string.Join(", ", ToQuoted(names)) + "."
                : "The header record has no column for a mapped property.",
            caller: null,
            missingHeaders: names
        );



    /// <summary>The record could not be built, for a reason with no exception of the caller's behind it.</summary>
    /// <returns>The failure.</returns>
    public static CsvReadFailure Unreadable() =>
        new(CsvDataErrorKind.Other, "The record could not be read.", caller: null, missingHeaders: null);



    /// <summary>The record could not be built because of <paramref name="caller"/>.</summary>
    /// <param name="caller">The exception.</param>
    /// <returns>The failure.</returns>
    public static CsvReadFailure Unreadable(Exception caller) =>
        new(CsvDataErrorKind.Other, "The record could not be read: " + caller.Message, caller, missingHeaders: null);



    private static IEnumerable<string> ToQuoted(IReadOnlyList<string> names)
    {
        foreach (var name in names)
        {
            yield return "'" + name + "'";
        }
    }
}
