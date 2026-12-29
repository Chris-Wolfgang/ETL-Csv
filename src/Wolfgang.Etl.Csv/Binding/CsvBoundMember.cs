using System.Collections.Generic;

namespace Wolfgang.Etl.Csv.Binding;

/// <summary>
/// A member of a flattened <see cref="CsvRecordBinding"/>: the member and the chain of nested objects,
/// outermost first, that leads from the record to the object holding it (#931).
/// </summary>
internal sealed class CsvBoundMember
{
    /// <summary>
    /// Initializes a new instance of the <see cref="CsvBoundMember"/> class.
    /// </summary>
    /// <param name="member">The member.</param>
    /// <param name="path">The nested objects that lead to it, outermost first.</param>
    internal CsvBoundMember(CsvMemberBinding member, IReadOnlyList<CsvReferenceBinding> path)
    {
        Member = member;
        Path = path;
    }



    /// <summary>Gets the member.</summary>
    public CsvMemberBinding Member { get; }



    /// <summary>Gets the nested objects that lead from the record to the member, outermost first.</summary>
    public IReadOnlyList<CsvReferenceBinding> Path { get; }
}
