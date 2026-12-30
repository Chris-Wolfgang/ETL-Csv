using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;

namespace Wolfgang.Etl.Csv.Binding;

/// <summary>
/// The layouts one run binds records with (#931), as CsvHelper 33's per-run class map registry kept them:
/// a type binds with the layout registered for it or, failing that, for its nearest base type; a type with
/// neither gets its convention layout, which is then registered for it (and so for its derived types) for
/// the rest of the run.
/// </summary>
internal sealed class CsvBindingRegistry
{
    private readonly Dictionary<Type, CsvRecordBinding> _registered = new();

    private readonly bool _hasHeaderRecord;



    /// <summary>
    /// Initializes a new instance of the <see cref="CsvBindingRegistry"/> class.
    /// </summary>
    /// <param name="hasHeaderRecord">
    /// Whether columns are matched by header, which decides the convention layout (see
    /// <see cref="CsvBindingBuilder.Convention"/>).
    /// </param>
    public CsvBindingRegistry(bool hasHeaderRecord)
    {
        _hasHeaderRecord = hasHeaderRecord;
    }



    /// <summary>Registers the layout of its record type for this run, replacing any earlier one.</summary>
    /// <param name="binding">The layout.</param>
    /// <exception cref="InvalidOperationException">The layout binds nothing.</exception>
    public void Register(CsvRecordBinding binding)
    {
        if (binding.Members.Count == 0 && binding.References.Count == 0 && binding.Parameters.Count == 0)
        {
            throw new InvalidOperationException("The layout of " + binding.RecordType.FullName + " binds no columns.");
        }

        _registered[binding.RecordType] = binding;
    }



    /// <summary>
    /// Throws the <see cref="InvalidOperationException"/> <see cref="Resolve"/> would throw for a type that
    /// implements <see cref="System.Collections.IEnumerable"/> and has no registered layout, so a binder can
    /// raise it before it binds a record (#932).
    /// </summary>
    /// <param name="type">The record type.</param>
    /// <exception cref="InvalidOperationException">
    /// <paramref name="type"/> implements <see cref="System.Collections.IEnumerable"/> and has no registered layout.
    /// </exception>
    public void RejectCollection(Type type)
    {
        if (Find(type) is null)
        {
            CsvBindingBuilder.RejectCollection(type);
        }
    }



    /// <summary>Returns the layout <paramref name="type"/> binds with.</summary>
    /// <param name="type">The record type.</param>
    /// <returns>The layout.</returns>
    /// <exception cref="InvalidOperationException">
    /// <paramref name="type"/> has no registered layout and no convention layout (see <see cref="CsvBindingBuilder.Convention"/>).
    /// </exception>
    [RequiresUnreferencedCode("Reflects over the public properties and constructors of the record type when it has no registered layout.")]
    public CsvRecordBinding Resolve(Type type)
    {
        if (Find(type) is { } binding)
        {
            return binding;
        }

        var convention = CsvBindingBuilder.Convention(type, _hasHeaderRecord);
        _registered[type] = convention;
        return convention;
    }



    // The layout registered for the type or, failing that, for its nearest base type.
    private CsvRecordBinding? Find(Type type)
    {
        for (var current = type; current is not null; current = current.BaseType)
        {
            if (_registered.TryGetValue(current, out var binding))
            {
                return binding;
            }
        }

        return null;
    }
}
