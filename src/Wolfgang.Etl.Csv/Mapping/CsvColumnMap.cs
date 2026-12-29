using System;

// ReSharper disable once CheckNamespace -- the public surface is one flat namespace; Mapping/ is organisational
namespace Wolfgang.Etl.Csv;

/// <summary>
/// Runtime descriptor for a single property-to-column mapping. The parser-agnostic
/// equivalent of <see cref="CsvColumnAttribute"/> for cases where the layout isn't
/// known until runtime (for example, layout selected from configuration or a database).
/// </summary>
/// <param name="PropertyName">
/// The case-sensitive name of the property on the record type to bind. Must match
/// a public instance property of <c>TRecord</c>, declared or inherited.
/// </param>
public sealed record CsvColumnMap(string PropertyName)
{
    /// <summary>
    /// The <see cref="Index"/> value that means no index is set, so the column is bound by
    /// <see cref="Name"/>. Also the default of <see cref="CsvColumnAttribute.Index"/> and of the
    /// builders' <c>index</c> parameters.
    /// </summary>
    public const int IndexNotSet = -1;



    private readonly int _index = IndexNotSet;




    /// <summary>
    /// The CSV column name to bind to. Ignored when <see cref="Index"/> is set.
    /// </summary>
    public string? Name { get; init; }



    /// <summary>
    /// The 0-based column index to bind to. Use <see cref="IndexNotSet"/> (the default) to bind by
    /// <see cref="Name"/> only.
    /// </summary>
    /// <exception cref="ArgumentOutOfRangeException">The value is less than <see cref="IndexNotSet"/>.</exception>
    public int Index
    {
        get => _index;
        init
        {
            if (value < IndexNotSet)
            {
                throw new ArgumentOutOfRangeException
                (
                    nameof(value),
                    value,
                    "Index must be IndexNotSet (-1, bind by name) or a non-negative column index."
                );
            }

            _index = value;
        }
    }



    /// <summary>
    /// When <c>true</c>, missing columns do not cause read failures.
    /// </summary>
    public bool Optional { get; init; }



    /// <summary>
    /// Parse/format string applied when converting between CSV text and the property's
    /// type (e.g. <c>"yyyy-MM-dd"</c> for dates).
    /// </summary>
    public string? Format { get; init; }



    /// <summary>
    /// Default value used when the column is absent or empty during reading. The
    /// string is converted to the property's type.
    /// </summary>
    public string? Default { get; init; }
}
