using System;
using System.Linq;

namespace Wolfgang.Etl.Csv;

/// <summary>
/// Rejects a dialect (delimiter, quote, escape and, when writing, newline) that the engine cannot read or
/// write (#986), so the mistake fails at construction with an <see cref="ArgumentException"/> that names
/// the option, instead of at enumeration with the engine's own exception.
/// </summary>
internal static class CsvDialect
{
    private static readonly char[] LineEndings = { '\r', '\n' };



    /// <summary>
    /// Throws when the dialect cannot be parsed or written unambiguously.
    /// </summary>
    /// <param name="delimiter">The field delimiter; already checked to be non-empty.</param>
    /// <param name="quote">The quote character.</param>
    /// <param name="escape">The escape character.</param>
    /// <param name="newLine">The record separator written between records, or <see langword="null"/> when reading.</param>
    /// <param name="paramName">The caller's parameter the dialect came from.</param>
    /// <exception cref="ArgumentException">The dialect holds a conflict; the message names the options at fault.</exception>
    internal static void Validate(string delimiter, char quote, char escape, string? newLine, string paramName)
    {
        if (delimiter.IndexOfAny(LineEndings) >= 0)
        {
            throw new ArgumentException("Delimiter must not contain a line ending ('\\r' or '\\n').", paramName);
        }

        if (delimiter.All(c => c == ' '))
        {
            throw new ArgumentException
            (
                "Delimiter must not consist only of spaces: the engine treats a space as white space. Use another delimiter, such as \"\\t\".",
                paramName
            );
        }

        if (string.Equals(delimiter, newLine, StringComparison.Ordinal))
        {
            throw new ArgumentException("Delimiter and NewLine must not be the same.", paramName);
        }

        ValidateCharacter(quote, "Quote", delimiter, newLine, paramName);
        ValidateCharacter(escape, "Escape", delimiter, newLine, paramName);
    }



    private static void ValidateCharacter(char value, string option, string delimiter, string? newLine, string paramName)
    {
        if (value is '\r' or '\n' or ' ')
        {
            throw new ArgumentException($"{option} must not be a line ending ('\\r' or '\\n') or a space.", paramName);
        }

        if (delimiter.Contains(value))
        {
            throw new ArgumentException($"Delimiter must not contain the {option} character '{value}'.", paramName);
        }

        if (string.Equals(value.ToString(), newLine, StringComparison.Ordinal))
        {
            throw new ArgumentException($"{option} and NewLine must not be the same.", paramName);
        }
    }
}
