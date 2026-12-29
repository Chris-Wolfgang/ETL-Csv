using System.Globalization;
using System.Reflection;
using System.Threading;

namespace Wolfgang.Etl.Csv.Binding;

/// <summary>
/// How one constructor parameter of a record type without a public parameterless constructor binds to
/// a CSV column (#931). Such a record is read through the constructor with the most parameters, each
/// parameter bound by its own name; a parameter whose type has no value conversion binds instead to
/// a nested object (<see cref="ReferenceBinding"/>) or to a nested constructor (<see cref="ConstructorBinding"/>).
/// </summary>
internal sealed class CsvParameterBinding
{
    private CultureInfo? _pinnedCulture;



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



    /// <summary>
    /// Returns the culture the member converts with: the first culture it was ever converted with.
    /// </summary>
    /// <param name="culture">The culture of the current run.</param>
    /// <returns>The culture to convert with.</returns>
    /// <remarks>
    /// CsvHelper 33 merged the run's culture into a member's converter options the first time a run
    /// compiled the member, and kept the merged options on the member. A layout the library caches
    /// (attributes, <see cref="CsvColumnMap"/> lists, schemas, discriminator types) is shared by every
    /// run, so every later run, reading or writing, converted that member with the first run's culture.
    /// This keeps that behaviour exactly; a layout built per run (the default convention) is pinned to
    /// its own run's culture only.
    /// </remarks>
    internal CultureInfo PinCulture(CultureInfo culture) =>
        Interlocked.CompareExchange(ref _pinnedCulture, culture, comparand: null) ?? culture;



    /// <summary>Gets the largest column index the parameter reads.</summary>
    /// <returns>The index of the nested binding's last column, or <see cref="Index"/>.</returns>
    public int GetMaxIndex() => ReferenceBinding?.GetMaxIndex() ?? Index;
}
