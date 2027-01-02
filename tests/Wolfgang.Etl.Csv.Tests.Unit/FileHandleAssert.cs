using System.IO;
using Xunit;

namespace Wolfgang.Etl.Csv.Tests.Unit;

/// <summary>
/// Proves that no handle to a file is still open, on every platform the tests run on.
/// </summary>
/// <remarks>
/// Deleting the file alone proves it only on Windows: Linux and macOS unlink a file that is still
/// open. Opening it with <see cref="FileShare.None"/> fails on all three while another handle is
/// open: Windows refuses the share, and on Unix .NET takes an exclusive advisory lock that conflicts
/// with the shared lock every other <see cref="FileStream"/> holds, in the same process too.
/// </remarks>
internal static class FileHandleAssert
{
    public static void Released(string path)
    {
        // Throws IOException while another handle to the file is open.
        var exclusive = new FileStream(path, FileMode.Open, FileAccess.ReadWrite, FileShare.None);
        exclusive.Dispose();

        File.Delete(path);
        Assert.False(File.Exists(path));
    }
}
