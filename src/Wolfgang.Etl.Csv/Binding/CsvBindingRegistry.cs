using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using CsvHelper.Configuration;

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
    /// <exception cref="ConfigurationException">The layout binds nothing.</exception>
    public void Register(CsvRecordBinding binding)
    {
        if (binding.Members.Count == 0 && binding.References.Count == 0 && binding.Parameters.Count == 0)
        {
            throw new ConfigurationException("No mappings were specified in the CsvClassMap.");
        }

        _registered[binding.RecordType] = binding;
    }



    /// <summary>Returns the layout <paramref name="type"/> binds with.</summary>
    /// <param name="type">The record type.</param>
    /// <returns>The layout.</returns>
    [RequiresUnreferencedCode("Reflects over the public properties and constructors of the record type when it has no registered layout.")]
    public CsvRecordBinding Resolve(Type type)
    {
        for (var current = type; current is not null; current = current.BaseType)
        {
            if (_registered.TryGetValue(current, out var binding))
            {
                return binding;
            }
        }

        var convention = CsvBindingBuilder.Convention(type, _hasHeaderRecord);
        _registered[type] = convention;
        return convention;
    }
}
