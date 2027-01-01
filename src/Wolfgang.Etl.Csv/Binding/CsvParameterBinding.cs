using System.Reflection;

namespace Wolfgang.Etl.Csv.Binding;

/// <summary>
/// How one constructor parameter of a record type without a public parameterless constructor binds to
/// a CSV column (#931). Such a record is read through the constructor with the most parameters, each
/// parameter bound by its own name; a parameter whose type has no value conversion binds instead to
/// a nested object (<see cref="ReferenceBinding"/>) or to a nested constructor (<see cref="ConstructorBinding"/>).
/// </summary>
internal sealed class CsvParameterBinding
{
    /// <summary>
    /// Initializes a new instance of the <see cref="CsvParameterBinding"/> class.
    /// </summary>
    /// <param name="parameter">The bound parameter.</param>
    internal CsvParameterBinding(ParameterInfo parameter)
    {
        Parameter = parameter;
    }



    /// <summary>Gets the bound parameter.</summary>
    public ParameterInfo Parameter { get; }



    /// <summary>Gets the header name the parameter reads: its own name.</summary>
    public string Name => Parameter.Name ?? string.Empty;



    /// <summary>Gets the 0-based column the parameter reads when the file has no header.</summary>
    public int Index { get; internal set; } = CsvColumnMap.IndexNotSet;



    /// <summary>
    /// Gets the binding of a parameter whose type has a public parameterless constructor (or is a
    /// struct) but no value conversion: the argument is created and its members filled from their columns.
    /// </summary>
    public CsvRecordBinding? ReferenceBinding { get; internal set; }



    /// <summary>
    /// Gets the binding of a parameter whose type has no value conversion and is itself built through its
    /// constructor parameters.
    /// </summary>
    public CsvRecordBinding? ConstructorBinding { get; internal set; }




    /// <summary>Gets the largest column index the parameter reads.</summary>
    /// <returns>The index of the nested binding's last column, or <see cref="Index"/>.</returns>
    public int GetMaxIndex() => ReferenceBinding?.GetMaxIndex() ?? Index;
}
