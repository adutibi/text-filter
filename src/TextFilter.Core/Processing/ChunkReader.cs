using System.Text;
using TextFilter.Core.Logging;

namespace TextFilter.Core.Processing;

internal sealed class ChunkReader : IChunkReader
{
    private readonly IAppLogger _logger;

    /// <summary>Creates a chunk reader that can log split failures.</summary>
    /// <param name="logger">Optional logger. Uses the chunk-reader logger when omitted.</param>
    internal ChunkReader(IAppLogger? logger = null)
    {
        _logger = logger ?? NLogAppLogger.For<ChunkReader>();
    }

    /// <summary>Splits a text reader into chunks that end on whitespace.</summary>
    /// <param name="reader">The reader that supplies the file contents.</param>
    /// <param name="chunkSizeChars">The preferred chunk size in characters.</param>
    public IEnumerable<string> ReadChunks(TextReader reader, int chunkSizeChars)
    {
        using var enumerator = ReadChunksCore(reader, chunkSizeChars).GetEnumerator();
        while (true)
        {
            string current;
            try
            {
                if (!enumerator.MoveNext())
                {
                    yield break;
                }

                current = enumerator.Current;
            }
            catch (Exception exception)
            {
                _logger.Error(exception, "Chunk reader failed while splitting the file.");
                throw;
            }

            yield return current;
        }
    }

    /// <summary>Yields whitespace-aligned chunks from the reader.</summary>
    /// <param name="reader">The reader that supplies the file contents.</param>
    /// <param name="chunkSizeChars">The preferred chunk size in characters.</param>
    private static IEnumerable<string> ReadChunksCore(TextReader reader, int chunkSizeChars)
    {
        ArgumentNullException.ThrowIfNull(reader);
        if (chunkSizeChars <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(chunkSizeChars));
        }

        var readBuffer = new char[Math.Min(chunkSizeChars, 8192)];
        var chunk = new StringBuilder();

        while (true)
        {
            var nextChunk = ReadNextChunk(reader, readBuffer, chunk, chunkSizeChars);
            if (nextChunk is null)
            {
                yield break;
            }

            yield return nextChunk;
        }
    }

    /// <summary>Reads the next chunk and extends it to the next whitespace boundary.</summary>
    /// <param name="reader">The reader that supplies the file contents.</param>
    /// <param name="readBuffer">The temporary buffer used for stream reads.</param>
    /// <param name="chunk">The buffer that accumulates the current chunk.</param>
    /// <param name="chunkSizeChars">The preferred chunk size in characters.</param>
    private static string? ReadNextChunk(
        TextReader reader,
        char[] readBuffer,
        StringBuilder chunk,
        int chunkSizeChars)
    {
        while (chunk.Length < chunkSizeChars)
        {
            var read = reader.Read(readBuffer, 0, readBuffer.Length);
            if (read == 0)
            {
                return TakeRemaining(chunk);
            }

            chunk.Append(readBuffer, 0, read);
        }

        CompleteWordBoundary(reader, chunk);
        var completed = chunk.ToString();
        chunk.Clear();
        return completed;
    }

    /// <summary>Appends characters until the chunk ends on whitespace or the file ends.</summary>
    /// <param name="reader">The reader that supplies the remaining file contents.</param>
    /// <param name="chunk">The buffer that holds the current chunk.</param>
    private static void CompleteWordBoundary(TextReader reader, StringBuilder chunk)
    {
        if (chunk.Length > 0 && char.IsWhiteSpace(chunk[^1]))
        {
            return;
        }

        int next;
        while ((next = reader.Read()) != -1)
        {
            var current = (char)next;
            chunk.Append(current);
            if (char.IsWhiteSpace(current))
            {
                break;
            }
        }
    }

    /// <summary>Returns the leftover text when the reader reaches the end of the file.</summary>
    /// <param name="chunk">The buffer that holds any unread remainder.</param>
    private static string? TakeRemaining(StringBuilder chunk)
    {
        if (chunk.Length == 0)
        {
            return null;
        }

        var remaining = chunk.ToString();
        chunk.Clear();
        return remaining;
    }
}
