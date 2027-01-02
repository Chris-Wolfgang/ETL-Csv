using System;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.IO;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace Wolfgang.Etl.Csv;

/// <summary>
/// Syntactic sugar for the resumable-extraction pattern: atomically persist and read back a
/// record counter, and resume a <see cref="CsvExtractor{TRecord}"/> from it via
/// <see cref="CsvExtractor{TRecord}.SkipRecordCount"/>.
/// </summary>
/// <remarks>
/// This is <b>not</b> a resumable-extraction feature — it is thin sugar over the existing
/// <see cref="CsvExtractor{TRecord}.SkipRecordCount"/> control. When you construct the extractor yourself,
/// prefer reading the checkpoint and passing it as <c>SkipItemCount</c> on
/// <see cref="CsvExtractorOptions{TRecord}"/>; <c>Resume</c> exists for an already-constructed extractor.
/// All the policy (when to
/// checkpoint, where to persist, exactly-once vs at-least-once semantics) remains the
/// caller's responsibility. The one mechanical piece worth not hand-rolling is the atomic
/// write, so a crash mid-checkpoint never leaves a torn counter file.
/// <para>
/// <b>What to checkpoint.</b> <c>SkipItemCount</c> / <see cref="CsvExtractor{TRecord}.SkipRecordCount"/>
/// skip raw <i>rows</i>, not committed records. The two are equal only while the extractor never drops a
/// row; with validators under <see cref="CsvValidationFailureAction.Skip"/>, an <c>ErrorPolicy</c> that
/// returns <c>Skip</c>, or a discriminator that skips unknown values, checkpoint the number of rows
/// <i>consumed</i> instead — see docs/cookbook/resumable-extraction.md — or resuming re-yields
/// records that were already committed.
/// </para>
/// </remarks>
public static class CsvCheckpointExtensions
{
    // The largest checkpoint file ReadCheckpointAsync accepts, in bytes. Internal so tests can
    // build files exactly at and one past the cap.
    internal const int MaxCheckpointBytes = 64;



    /// <summary>
    /// Reads a 32-bit integer counter from <paramref name="path"/>, returning <c>0</c> when the
    /// file does not exist.
    /// </summary>
    /// <param name="path">The checkpoint file path.</param>
    /// <param name="token">A token to observe while reading.</param>
    /// <returns>The persisted count, or <c>0</c> when the file is absent.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="path"/> is <c>null</c>.</exception>
    /// <exception cref="ArgumentException"><paramref name="path"/> is empty or whitespace.</exception>
    /// <exception cref="FormatException">The file exists but does not contain a valid integer, contains a negative one, or is too large to be one.</exception>
    public static async ValueTask<int> ReadCheckpointAsync(string path, CancellationToken token = default)
    {
        if (path is null)
        {
            throw new ArgumentNullException(nameof(path));
        }

        if (string.IsNullOrWhiteSpace(path))
        {
            throw new ArgumentException("Path must not be empty or whitespace.", nameof(path));
        }

        token.ThrowIfCancellationRequested();

        if (!File.Exists(path))
        {
            return 0;
        }

        string text;
        // FileShare.Delete lets WriteCheckpointAsync's atomic rename succeed while a reader holds
        // the file (Windows); the reader keeps its snapshot, so no torn read.
        using
        (
            var stream = new FileStream
            (
                path,
                FileMode.Open,
                FileAccess.Read,
                FileShare.Read | FileShare.Delete,
                4096,
                // Stryker disable once Boolean : useAsync picks overlapped or synchronous I/O under the same async API; the bytes read are identical
                useAsync: true
            )
        )
        {
            // A checkpoint holds a single small integer. Cap the size before allocating so a
            // corrupt or accidentally-huge file surfaces as a clean FormatException instead of an
            // int-overflow cast or a giant allocation. (int.MinValue is 11 chars; 64 is generous.)
            if (stream.Length > MaxCheckpointBytes)
            {
                throw new FormatException
                (
                    $"Checkpoint file '{path}' is {stream.Length} bytes — too large to be a checkpoint integer."
                );
            }

            // Stryker disable once Boolean : ConfigureAwait only changes which context the continuation resumes on; no test or caller of this library-internal await can observe it
            text = await ReadTextAsync(stream, token).ConfigureAwait(false);
        }

        return ParseCheckpoint(text, path);
    }


    private static async Task<string> ReadTextAsync(FileStream stream, CancellationToken token)
    {
        // Read in one shot via the stream (not StreamReader.ReadToEndAsync) so the token is
        // forwarded on every TFM.
        var length = (int)stream.Length;
        var buffer = new byte[length];
        var read = 0;
        // != rather than <: read never passes length (each read asks for at most length - read
        // bytes), and < would leave an equivalent <= mutant that no test can tell apart.
        while (read != length)
        {
            // Stryker disable once Arithmetic,Boolean : a checkpoint is at most 64 bytes and a local FileStream returns it in the first read (read is 0, so length + read == length - read); ConfigureAwait only changes which context the continuation resumes on; no test or caller of this library-internal await can observe it
            var n = await stream.ReadAsync(buffer, read, length - read, token).ConfigureAwait(false);
            // Stryker disable once Block,Statement : only reached if the file shrinks between the Length check and the read, which a test cannot arrange deterministically
            if (n == 0)
            {
                break;
            }

            read += n;
        }

        return Encoding.UTF8.GetString(buffer, 0, read);
    }


    private static int ParseCheckpoint(string text, string path)
    {
        // A file saved by Notepad ("UTF-8 with BOM") or PowerShell 5's Set-Content -Encoding UTF8
        // starts with the UTF-8 preamble, which GetString keeps as U+FEFF and Trim does not remove.
        if (!int.TryParse(text.TrimStart('\uFEFF').Trim(), NumberStyles.Integer, CultureInfo.InvariantCulture, out var count))
        {
            throw new FormatException($"Checkpoint file '{path}' does not contain a valid integer.");
        }

        // A negative count is never a valid checkpoint (SkipRecordCount rejects it); report it as a
        // bad file here rather than as an argument error naming an internal parameter later.
        if (count < 0)
        {
            throw new FormatException($"Checkpoint file '{path}' contains a negative count ({count}).");
        }

        return count;
    }


    /// <summary>
    /// Writes <paramref name="count"/> to <paramref name="path"/> atomically: the value is written
    /// to a temporary file next to it, named <c>path + "." + &lt;random&gt; + ".tmp"</c> and unique to
    /// this call, and then renamed over <paramref name="path"/>. The temporary file is flushed to disk
    /// before the rename, so a crash or power loss mid-write leaves either the previous value intact or
    /// the new value — never a partial write. Because each call uses its own temporary file, two
    /// writers of the same checkpoint never write into each other's file, and a stale temporary file
    /// left by an earlier crash is never reused. A temporary file is deleted when the write or the
    /// rename fails.
    /// </summary>
    /// <param name="path">The checkpoint file path.</param>
    /// <param name="count">The count to persist.</param>
    /// <param name="token">A token to observe while writing.</param>
    /// <exception cref="ArgumentNullException"><paramref name="path"/> is <c>null</c>.</exception>
    /// <exception cref="ArgumentException"><paramref name="path"/> is empty or whitespace.</exception>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="count"/> is negative.</exception>
    public static async ValueTask WriteCheckpointAsync(string path, int count, CancellationToken token = default)
    {
        if (path is null)
        {
            throw new ArgumentNullException(nameof(path));
        }

        if (string.IsNullOrWhiteSpace(path))
        {
            throw new ArgumentException("Path must not be empty or whitespace.", nameof(path));
        }

        if (count < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(count), count, "A checkpoint count must not be negative.");
        }

        token.ThrowIfCancellationRequested();

        // A name unique to this call (not a fixed "<path>.tmp"): concurrent writers of the same
        // checkpoint cannot collide, and CreateNew below never opens a file another writer holds.
        // Stryker disable once String : the temporary file is renamed over path or deleted before this method returns, so no caller can see its name
        var temporaryPath = path + "." + Path.GetRandomFileName() + ".tmp";
        var bytes = Encoding.UTF8.GetBytes(count.ToString(CultureInfo.InvariantCulture));

        try
        {
            // Stryker disable once Boolean : useAsync picks overlapped or synchronous I/O under the same async API; the bytes written are identical
            using var stream = new FileStream(temporaryPath, FileMode.CreateNew, FileAccess.Write, FileShare.None, 4096, useAsync: true);
            // Stryker disable once Boolean : ConfigureAwait only changes which context the continuation resumes on; no test or caller of this library-internal await can observe it
            await stream.WriteAsync(bytes, 0, bytes.Length, token).ConfigureAwait(false);
            // Stryker disable once Statement,Boolean : disposing the stream flushes its buffer anyway, and the flush-to-disk below empties it too; ConfigureAwait only changes which context the continuation resumes on; no test or caller of this library-internal await can observe it
            await stream.FlushAsync(token).ConfigureAwait(false);

            // FlushAsync only empties the FileStream buffer into the OS cache. Force the bytes to the
            // device before the rename so a power loss cannot leave the renamed file empty. There is
            // no async flush-to-disk API, so this one call is synchronous.
#pragma warning disable CA1849
            // Stryker disable once Statement,Boolean : flushing the OS cache to the device only matters on power loss, which a test cannot simulate
            stream.Flush(flushToDisk: true);
#pragma warning restore CA1849
        }
        // Stryker disable once Equality : the filter only differs from its mutant for an IOException thrown after the temp file exists (disk full, device error), which a test cannot cause; a failed open rethrows the same exception either way
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or OperationCanceledException)
        {
            // Best effort: a failed or cancelled write must not leave a partial temp file behind either.
            // Stryker disable once Statement : the temp file only exists here when the write fails after the open (disk full, cancellation mid-write), which a test cannot cause; a failed open leaves nothing to delete
            TryDeleteTemporaryFile(temporaryPath);
            throw;
        }

        ReplaceDestination(temporaryPath, path);
    }


    private static void ReplaceDestination(string temporaryPath, string path)
    {
        // Atomic replace (see AtomicFile.MoveOverwrite). If the replace itself fails (destination
        // locked, permissions), clean up the temp file so no stray temp file is left behind.
        try
        {
            AtomicFile.MoveOverwrite(temporaryPath, path);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            // Best effort: don't leave the temp file behind if the atomic replace fails.
            TryDeleteTemporaryFile(temporaryPath);
            throw;
        }
    }


    private static void TryDeleteTemporaryFile(string temporaryPath)
    {
        try
        {
            File.Delete(temporaryPath);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            // Best effort — leave any residue for the OS / the next write to reclaim.
        }
    }


    /// <summary>
    /// Reads the checkpoint at <paramref name="path"/> and sets
    /// <see cref="CsvExtractor{TRecord}.SkipRecordCount"/> on <paramref name="extractor"/> to that
    /// value, so the next extraction resumes past the already-acknowledged records.
    /// </summary>
    /// <remarks>
    /// Like <see cref="ReadCheckpointAsync"/>, a checkpoint file larger than 64 bytes is reported as a
    /// <see cref="FormatException"/>.
    /// </remarks>
    /// <typeparam name="TRecord">The extractor's record type.</typeparam>
    /// <param name="extractor">The extractor to resume.</param>
    /// <param name="path">The checkpoint file path.</param>
    /// <param name="token">A token to observe while reading.</param>
    /// <returns>The loaded count, so the caller can keep acknowledging forward.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="extractor"/> or <paramref name="path"/> is <c>null</c>.</exception>
    /// <exception cref="ArgumentException"><paramref name="path"/> is empty or whitespace.</exception>
    /// <exception cref="FormatException">The checkpoint file exists but does not contain a valid integer.</exception>
    [Obsolete("Read the checkpoint with ReadCheckpointAsync and pass it as SkipItemCount on CsvExtractorOptions when constructing the extractor. This method writes the extractor's deprecated SkipItemCount setter and will be removed with it.")]
    [SuppressMessage("Major Code Smell", "S1133:Deprecated code should be removed", Justification = "Intentional deprecation; removal is scheduled with the #283 removal wave.")]
    public static async ValueTask<int> ResumeFromCheckpointAsync<[DynamicallyAccessedMembers(DynamicallyAccessedMemberTypes.PublicProperties)] TRecord>
    (
        this CsvExtractor<TRecord> extractor,
        string path,
        CancellationToken token = default
    )
        where TRecord : notnull
    {
        if (extractor is null)
        {
            throw new ArgumentNullException(nameof(extractor));
        }

        // Stryker disable once Boolean : ConfigureAwait only changes which context the continuation resumes on; no test or caller of this library-internal await can observe it
        var count = await ReadCheckpointAsync(path, token).ConfigureAwait(false);
#pragma warning disable CS0618 // Resume operates on an already-constructed extractor, so the
        // skip count cannot travel through its constructor.
        extractor.SkipRecordCount = count;
#pragma warning restore CS0618
        return count;
    }
}
