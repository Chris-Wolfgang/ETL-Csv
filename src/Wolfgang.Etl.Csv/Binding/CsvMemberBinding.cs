using System;
using System.Reflection;

namespace Wolfgang.Etl.Csv.Binding;

/// <summary>
/// How one property of a record type binds to a CSV column (#931): the column it reads and writes,
/// and the <c>Optional</c>, <c>Format</c> and <c>Default</c> settings of <see cref="CsvColumnAttribute"/>
/// and <see cref="CsvColumnMap"/>. Built by <see cref="CsvBindingBuilder"/>; the settings are fixed once
/// the owning <see cref="CsvRecordBinding"/> is built.
/// </summary>
internal sealed class CsvMemberBinding
{
    /// <summary>
    /// Initializes a new instance of the <see cref="CsvMemberBinding"/> class for <paramref name="property"/>.
    /// </summary>
    /// <param name="property">The bound property.</param>
    /// <param name="sequence">The order in which the builder created the binding, within its record binding.</param>
    internal CsvMemberBinding(PropertyInfo property, int sequence)
    {
        Property = property;
        Sequence = sequence;
    }



    /// <summary>Gets the bound property.</summary>
    public PropertyInfo Property { get; }



    /// <summary>Gets the property's type.</summary>
    public Type Type => Property.PropertyType;



    /// <summary>Gets the order in which the builder created the binding, within its record binding.</summary>
    public int Sequence { get; }



    /// <summary>
    /// Gets the header name the member reads and writes: the explicit column name when one is set,
    /// else the property name.
    /// </summary>
    public string Name => ExplicitName ?? Property.Name;



    /// <summary>Gets the explicit column name, or <see langword="null"/> when the property name is used.</summary>
    public string? ExplicitName { get; internal set; }



    /// <summary>Gets a value indicating whether an explicit column name is set.</summary>
    public bool IsNameSet => ExplicitName is not null;



    /// <summary>
    /// Gets the 0-based column: the explicit index when <see cref="IsIndexSet"/>, else the place the
    /// member was given in its record's layout, which is its column when the file has no header.
    /// </summary>
    public int Index { get; internal set; } = -1;



    /// <summary>Gets a value indicating whether <see cref="Index"/> was set explicitly.</summary>
    public bool IsIndexSet { get; internal set; }



    /// <summary>Gets a value indicating whether the member is left out of reading and writing.</summary>
    public bool Ignore { get; internal set; }



    /// <summary>Gets a value indicating whether a missing column is tolerated.</summary>
    public bool Optional { get; internal set; }



    /// <summary>Gets the format used to parse and write the value, or <see langword="null"/>.</summary>
    public string? Format { get; internal set; }



    /// <summary>Gets the text used when the field is empty or the column is missing, or <see langword="null"/>.</summary>
    public string? Default { get; internal set; }



    /// <summary>Gets a value indicating whether <see cref="Default"/> is set.</summary>
    public bool IsDefaultSet => Default is not null;



    /// <summary>Gets a value indicating whether a read sets the member: it is not ignored and has a public setter.</summary>
    public bool CanRead => !Ignore && Property.SetMethod is { IsPublic: true };



    /// <summary>Gets a value indicating whether a write emits the member: it is not ignored and has a public getter.</summary>
    public bool CanWrite => !Ignore && Property.GetMethod is { IsPublic: true };
}
