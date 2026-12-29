using System.Reflection;

namespace Wolfgang.Etl.Csv.Binding;

/// <summary>
/// A property whose type has no value conversion, bound by convention to the columns of its own
/// members (#931): reading creates the nested object and fills it, writing flattens its members into the
/// record's columns.
/// </summary>
internal sealed class CsvReferenceBinding
{
    /// <summary>
    /// Initializes a new instance of the <see cref="CsvReferenceBinding"/> class.
    /// </summary>
    /// <param name="property">The property that holds the nested object.</param>
    /// <param name="binding">The binding of the nested object's type.</param>
    internal CsvReferenceBinding(PropertyInfo property, CsvRecordBinding binding)
    {
        Property = property;
        Binding = binding;
    }



    /// <summary>Gets the property that holds the nested object.</summary>
    public PropertyInfo Property { get; }



    /// <summary>Gets the binding of the nested object's type.</summary>
    public CsvRecordBinding Binding { get; }



    /// <summary>Gets a value indicating whether a read sets the property: it has a public setter.</summary>
    public bool CanRead => Property.SetMethod is { IsPublic: true };
}
