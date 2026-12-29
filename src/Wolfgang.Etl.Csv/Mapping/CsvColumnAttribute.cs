using System;
using System.Reflection;

// ReSharper disable once CheckNamespace -- the public surface is one flat namespace; Mapping/ is organisational
namespace Wolfgang.Etl.Csv;

/// <summary>
/// Configures how a property is mapped to a CSV column when read or written.
/// </summary>
/// <remarks>
/// This attribute lets consumers describe their CSV layout without depending on
/// any specific CSV parser. The CSV library translates these settings to the
/// underlying parser at runtime.
/// </remarks>
/// <example>
/// <code>
/// public record Person
/// {
///     [CsvColumn(Name = "first_name")]
///     public string FirstName { get; init; }
///
///     [CsvColumn(Name = "last_name")]
///     public string LastName { get; init; }
///
///     [CsvColumn(Name = "dob", Format = "yyyy-MM-dd", Optional = true, Default = "1970-01-01")]
///     public DateTime DateOfBirth { get; init; }
/// }
/// </code>
/// </example>
[AttributeUsage(AttributeTargets.Property, AllowMultiple = false, Inherited = true)]
public sealed class CsvColumnAttribute : Attribute
{
    private readonly int _index = CsvColumnMap.IndexNotSet;



    /// <summary>Initializes a new instance with no positional name.</summary>
    public CsvColumnAttribute()
    {
    }



    /// <summary>
    /// Initializes a new instance with the specified column name.
    /// Pass <c>null</c> to fall back to the property name (same as the parameterless ctor).
    /// </summary>
    /// <param name="name">The CSV column name to bind to, or <c>null</c> to use the property name.</param>
    public CsvColumnAttribute(string? name)
    {
        Name = name;
    }



    /// <summary>
    /// Gets or sets the CSV column name to bind this property to.
    /// When <c>null</c>, the property name is used.
    /// </summary>
    public string? Name { get; init; }



    /// <summary>
    /// Gets or sets the 0-based column index to bind this property to.
    /// Use <see cref="CsvColumnMap.IndexNotSet"/> (the default) when binding by name only.
    /// </summary>
    /// <exception cref="ArgumentOutOfRangeException">The value is less than <see cref="CsvColumnMap.IndexNotSet"/>.</exception>
    public int Index
    {
        get => _index;
        init
        {
            if (value < CsvColumnMap.IndexNotSet)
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
    /// Gets or sets a value indicating whether this column is optional.
    /// When <c>true</c>, missing columns do not cause read failures.
    /// </summary>
    public bool Optional { get; init; }



    /// <summary>
    /// Gets or sets a parse/format string applied when converting between the
    /// CSV text and this property's type (e.g. <c>"yyyy-MM-dd"</c> for dates).
    /// </summary>
    public string? Format { get; init; }



    /// <summary>
    /// Gets or sets a default value used when the column is absent or empty
    /// during reading. The string is converted to the property's type.
    /// </summary>
    public string? Default { get; init; }



    /// <summary>
    /// Reads <paramref name="property"/>'s <see cref="CsvColumnAttribute"/>, inherited ones included.
    /// </summary>
    /// <param name="property">The property.</param>
    /// <returns>The attribute, or <see langword="null"/> when the property has none.</returns>
    /// <exception cref="InvalidOperationException">
    /// The attribute's <see cref="Index"/> is below <see cref="CsvColumnMap.IndexNotSet"/>. The runtime reports
    /// a failing attribute setter as a <see cref="CustomAttributeFormatException"/>; this names the property
    /// and type instead, with that exception as the inner one.
    /// </exception>
    internal static CsvColumnAttribute? Read(PropertyInfo property)
    {
        try
        {
            return property.GetCustomAttribute<CsvColumnAttribute>(inherit: true);
        }
        catch (CustomAttributeFormatException ex)
        {
            // Index is the only setter of this attribute that throws.
            throw new InvalidOperationException
            (
                $"[CsvColumn] index {(ex.GetBaseException() as ArgumentOutOfRangeException)?.ActualValue} on property '{property.Name}' of type '{property.ReflectedType?.FullName}' is not valid; use IndexNotSet (-1, bind by name) or a non-negative column index.",
                ex
            );
        }
    }
}
