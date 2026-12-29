using System;
using System.Collections;

namespace Wolfgang.Etl.Csv.Binding;

/// <summary>
/// Classifies member types by the value conversion the library gives them (#931), which decides how a
/// convention layout binds a property of that type.
/// </summary>
internal static class CsvConverterKinds
{
    /// <summary>Returns the kind of conversion <paramref name="type"/> has.</summary>
    /// <param name="type">The member type.</param>
    /// <returns>The conversion kind.</returns>
    public static CsvConverterKind Of(Type type)
    {
        if (CsvValueConverter.HasConversion(type))
        {
            return CsvConverterKind.Value;
        }

        return typeof(IEnumerable).IsAssignableFrom(type)
            ? CsvConverterKind.Collection
            : CsvConverterKind.None;
    }
}
