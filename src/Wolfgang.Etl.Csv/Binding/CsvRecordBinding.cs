using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;

namespace Wolfgang.Etl.Csv.Binding;

/// <summary>
/// The library-owned column layout of one record type (#931): its bound properties, the constructor
/// parameters it is read through when it has no public parameterless constructor, and the nested
/// objects its columns flow into. Built once by <see cref="CsvBindingBuilder"/> from the type's
/// <see cref="CsvColumnAttribute"/> / <see cref="CsvIgnoreAttribute"/> attributes, a list of
/// <see cref="CsvColumnMap"/>s (a <see cref="CsvSchema"/> is one), or by convention.
/// </summary>
/// <remarks>
/// The layout keeps the column numbering and member order CsvHelper 33 gave the same type, so a file
/// reads and writes exactly as it did when CsvHelper's class maps bound it: <see cref="Members"/> is
/// kept sorted by <see cref="CsvMemberBinding.Index"/> as each member is added, and setting an index
/// afterwards does not move a member.
/// </remarks>
internal sealed class CsvRecordBinding
{
    private static readonly IComparer<CsvMemberBinding> ByIndex = new IndexComparer();

    private static readonly IComparer<CsvBoundMember> BoundByIndex = new BoundIndexComparer();

    private readonly List<CsvMemberBinding> _members = new();
    private readonly List<CsvParameterBinding> _parameters = new();
    private readonly List<CsvReferenceBinding> _references = new();

    private readonly List<CsvMemberBinding> _configured = new();



    /// <summary>
    /// Initializes a new instance of the <see cref="CsvRecordBinding"/> class.
    /// </summary>
    /// <param name="recordType">The record type the layout describes.</param>
    internal CsvRecordBinding(Type recordType)
    {
        RecordType = recordType;
    }



    /// <summary>Gets the record type the layout describes.</summary>
    public Type RecordType { get; }



    /// <summary>Gets the bound properties, in layout order.</summary>
    public IReadOnlyList<CsvMemberBinding> Members => _members;



    /// <summary>
    /// Gets the constructor parameters a read binds, in declaration order. Empty when the type is read
    /// through a parameterless constructor and its property setters.
    /// </summary>
    public IReadOnlyList<CsvParameterBinding> Parameters => _parameters;



    /// <summary>Gets the nested objects the layout flows into, in the order they were bound.</summary>
    public IReadOnlyList<CsvReferenceBinding> References => _references;



    /// <summary>
    /// Gets the members a <see cref="CsvColumnAttribute"/>, <see cref="CsvIgnoreAttribute"/> or
    /// <see cref="CsvColumnMap"/> configured, in the order they were first configured.
    /// </summary>
    /// <remarks>
    /// No run reads it: the parity tests project it onto the CsvHelper class maps they compare the
    /// binder against.
    /// </remarks>
    public IReadOnlyList<CsvMemberBinding> Configured => _configured;



    /// <summary>
    /// Gets the constructor a read calls with <see cref="Parameters"/>, or <see langword="null"/> when
    /// <see cref="Parameters"/> is empty.
    /// </summary>
    public ConstructorInfo? Constructor { get; internal set; }



    /// <summary>Gets the largest column index of the members and nested objects, or of the parameters.</summary>
    /// <param name="isParameter">Whether to measure the constructor parameters instead.</param>
    /// <returns>The largest index, or -1 when there is nothing to measure.</returns>
    public int GetMaxIndex(bool isParameter = false)
    {
        if (isParameter)
        {
            return _parameters.Select(p => p.GetMaxIndex()).DefaultIfEmpty(-1).Max();
        }

        if (_members.Count == 0 && _references.Count == 0)
        {
            return -1;
        }

        var indexes = new List<int>();
        if (_members.Count > 0)
        {
            indexes.Add(_members.Max(m => m.Index));
        }

        indexes.AddRange(_references.Select(r => r.Binding.GetMaxIndex()));

        return indexes.Max();
    }



    /// <summary>
    /// Returns the member bound to <paramref name="property"/>, or binds it at the next free index.
    /// A member already bound under the same name in the same type hierarchy counts as the same member.
    /// </summary>
    /// <param name="property">The property.</param>
    /// <returns>The member binding.</returns>
    /// <exception cref="InvalidOperationException">More than one bound member matches <paramref name="property"/>.</exception>
    internal CsvMemberBinding Map(PropertyInfo property)
    {
        var existing = Find(property);
        if (existing is not null)
        {
            return existing;
        }

        var member = new CsvMemberBinding(property) { Index = GetMaxIndex() + 1 };
        AddMember(member);
        return member;
    }



    /// <summary>Adds a member, keeping <see cref="Members"/> sorted by index.</summary>
    /// <param name="member">The member.</param>
    internal void AddMember(CsvMemberBinding member)
    {
        _members.Add(member);
        _members.Sort(ByIndex);
    }



    /// <summary>Records that <paramref name="member"/> was configured, the first time it is.</summary>
    /// <param name="member">The member.</param>
    internal void MarkConfigured(CsvMemberBinding member)
    {
        if (!_configured.Contains(member))
        {
            _configured.Add(member);
        }
    }



    /// <summary>Adds a constructor parameter.</summary>
    /// <param name="parameter">The parameter.</param>
    internal void AddParameter(CsvParameterBinding parameter) => _parameters.Add(parameter);



    /// <summary>Adds a nested object.</summary>
    /// <param name="reference">The nested object's binding.</param>
    internal void AddReference(CsvReferenceBinding reference) => _references.Add(reference);



    /// <summary>
    /// Shifts every index that was not set explicitly by <paramref name="indexStart"/>, nested objects included.
    /// </summary>
    /// <param name="indexStart">The offset.</param>
    internal void ReIndex(int indexStart)
    {
        foreach (var parameter in _parameters)
        {
            parameter.Index = indexStart + parameter.Index;
        }

        foreach (var member in _members.Where(m => !m.IsIndexSet))
        {
            member.Index = indexStart + member.Index;
        }

        foreach (var reference in _references)
        {
            reference.Binding.ReIndex(indexStart);
        }
    }



    /// <summary>
    /// Returns every member of the layout and its nested objects in the order they are written: each
    /// level's members are merged into the list and the whole list re-sorted by index, depth first.
    /// </summary>
    /// <returns>The members, each with the chain of nested objects that leads to it.</returns>
    internal IReadOnlyList<CsvBoundMember> Flatten()
    {
        var flattened = new List<CsvBoundMember>();
        AddFlattened(flattened, this, Array.Empty<CsvReferenceBinding>());
        return flattened;
    }



    // Stable across reflected types: two PropertyInfo objects for the same inherited property differ in
    // ReflectedType, so they are compared by declaring type and name.
    private CsvMemberBinding? Find(PropertyInfo property) =>
        _members.SingleOrDefault
        (
            m => m.Property == property
              || (
                  string.Equals(m.Property.Name, property.Name, StringComparison.Ordinal)
                  && (
                      m.Property.DeclaringType!.IsAssignableFrom(property.DeclaringType)
                      || property.DeclaringType!.IsAssignableFrom(m.Property.DeclaringType)
                  )
              )
        );



    private static void AddFlattened(List<CsvBoundMember> flattened, CsvRecordBinding binding, CsvReferenceBinding[] path)
    {
        flattened.AddRange(binding._members.Select(m => new CsvBoundMember(m, path)));
        flattened.Sort(BoundByIndex);

        foreach (var reference in binding._references)
        {
            AddFlattened(flattened, reference.Binding, path.Concat(new[] { reference }).ToArray());
        }
    }



    // List.Sort with these comparers runs the same algorithm over the same sequence as CsvHelper 33's
    // MemberMapCollection did, so members that share an index keep the order CsvHelper gave them.
    private sealed class IndexComparer : IComparer<CsvMemberBinding>
    {
        public int Compare(CsvMemberBinding? x, CsvMemberBinding? y) => x!.Index.CompareTo(y!.Index);
    }



    private sealed class BoundIndexComparer : IComparer<CsvBoundMember>
    {
        public int Compare(CsvBoundMember? x, CsvBoundMember? y) => x!.Member.Index.CompareTo(y!.Member.Index);
    }
}
