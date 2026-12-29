using System;
using System.Collections;
using System.Collections.Generic;
using System.Numerics;

namespace Wolfgang.Etl.Csv.Binding;

/// <summary>
/// Classifies member types by the value conversion the library gives them (#931). The set is the one
/// CsvHelper 33 shipped converters for, so a convention layout binds the same properties as before.
/// </summary>
internal static class CsvConverterKinds
{
    // The types converted to and from one field. DateOnly and TimeOnly have a conversion only on the
    // targets where CsvHelper 33 had one (its net8.0 build): elsewhere they bind like any other struct.
    private static readonly HashSet<Type> ValueTypes = new()
    {
        typeof(BigInteger),
        typeof(bool),
        typeof(byte),
        typeof(byte[]),
        typeof(char),
        typeof(DateTime),
        typeof(DateTimeOffset),
        typeof(decimal),
        typeof(double),
        typeof(float),
        typeof(Guid),
        typeof(short),
        typeof(int),
        typeof(long),
        typeof(sbyte),
        typeof(string),
        typeof(TimeSpan),
        typeof(Type),
        typeof(ushort),
        typeof(uint),
        typeof(ulong),
        typeof(Uri),
#if NET8_0_OR_GREATER
        typeof(DateOnly),
        typeof(TimeOnly),
#endif
    };



    /// <summary>Returns the kind of conversion <paramref name="type"/> has.</summary>
    /// <param name="type">The member type.</param>
    /// <returns>The conversion kind.</returns>
    public static CsvConverterKind Of(Type type)
    {
        if (ValueTypes.Contains(type) || typeof(Enum).IsAssignableFrom(type) || Nullable.GetUnderlyingType(type) is not null)
        {
            return CsvConverterKind.Value;
        }

        return typeof(IEnumerable).IsAssignableFrom(type)
            ? CsvConverterKind.Collection
            : CsvConverterKind.None;
    }
}
