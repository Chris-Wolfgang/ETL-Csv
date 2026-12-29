using System;
using System.Globalization;

namespace Wolfgang.Etl.Csv.Binding;

/// <summary>
/// What a <see cref="CsvCollectionConverter"/> reads a collection with (#931): the member or constructor
/// parameter it fills and the column it starts from, as CsvHelper 33 handed them to its collection
/// converters.
/// </summary>
internal sealed class CsvCollectionField
{
    private readonly Type? _memberType;



    /// <summary>
    /// Initializes a new instance of the <see cref="CsvCollectionField"/> class.
    /// </summary>
    /// <param name="memberType">The type of the member filled, or <see langword="null"/> for a constructor parameter.</param>
    /// <param name="name">The column name the collection is matched by, or <see langword="null"/>.</param>
    /// <param name="index">The 0-based column the collection starts from when it is read by position.</param>
    /// <param name="byName">Whether the collection is read from every header column of <paramref name="name"/>.</param>
    /// <param name="culture">The culture each item converts with.</param>
    /// <param name="format">The format each item converts with, or <see langword="null"/>.</param>
    /// <param name="typeName">The type name a field that does not convert is reported against.</param>
    public CsvCollectionField(Type? memberType, string? name, int index, bool byName, CultureInfo culture, string? format, string typeName)
    {
        _memberType = memberType;
        Name = name;
        Index = index;
        ByName = byName;
        Culture = culture;
        Format = format;
        TypeName = typeName;
    }



    /// <summary>Gets the type of the member filled.</summary>
    /// <exception cref="InvalidOperationException">The collection fills a constructor parameter, which CsvHelper had no member for.</exception>
    public Type MemberType => _memberType ?? throw new InvalidOperationException("Member is not a property or a field.");



    /// <summary>Gets the column name the collection is matched by, or <see langword="null"/>.</summary>
    public string? Name { get; }



    /// <summary>Gets the 0-based column the collection starts from when it is read by position.</summary>
    public int Index { get; }



    /// <summary>Gets a value indicating whether the collection is read from every header column of <see cref="Name"/>.</summary>
    public bool ByName { get; }



    /// <summary>Gets the culture each item converts with.</summary>
    public CultureInfo Culture { get; }



    /// <summary>Gets the format each item converts with, or <see langword="null"/>.</summary>
    public string? Format { get; }



    /// <summary>Gets the type name a field that does not convert is reported against.</summary>
    public string TypeName { get; }
}
