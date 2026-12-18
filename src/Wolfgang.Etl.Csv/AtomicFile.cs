using System.IO;

namespace Wolfgang.Etl.Csv;

/// <summary>
/// Moves a finished temporary file over its destination in one step, shared by the checkpoint writer
/// and the path-based loader builder.
/// </summary>
internal static class AtomicFile
{
    /// <summary>
    /// Moves <paramref name="temporaryPath"/> to <paramref name="path"/>, replacing any existing file.
    /// </summary>
    /// <remarks>
    /// <c>File.Move(source, destination, overwrite)</c> exists from .NET Core 3.0, so every net5.0+
    /// asset uses it. The net462 / netstandard assets have no such overload: they try a plain Move
    /// first and fall back to <see cref="File.Replace(string, string, string)"/> when the destination
    /// exists. Trying the Move first, instead of checking <see cref="File.Exists(string)"/>, leaves no
    /// window in which a second writer creating the destination makes a valid write fail.
    /// </remarks>
    internal static void MoveOverwrite(string temporaryPath, string path)
    {
#if NET5_0_OR_GREATER
        File.Move(temporaryPath, path, overwrite: true);
#else
        try
        {
            File.Move(temporaryPath, path);
        }
        catch (IOException) when (File.Exists(path))
        {
            File.Replace(temporaryPath, path, destinationBackupFileName: null);
        }
#endif
    }
}
