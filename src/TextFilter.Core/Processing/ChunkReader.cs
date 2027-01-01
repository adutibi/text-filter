using System.Text;
using TextFilter.Core.Logging;

namespace TextFilter.Core.Processing;

internal sealed class ChunkReader : IChunkReader
{
    private readonly IAppLogger _logger;

    internal ChunkReader(IAppLogger? logger = null)
    {
        _logger = logger ?? NLogAppLogger.For<ChunkReader>();
    }

    public IEnumerable<string> ReadChunks(TextReader reader, int chunkSizeChars)
    {
        Validate(reader, chunkSizeChars);
        return ReadLoggedChunks(reader, chunkSizeChars);
    }

    private IEnumerable<string> ReadLoggedChunks(TextReader reader, int chunkSizeChars)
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

    private static void Validate(TextReader reader, int chunkSizeChars)
    {
        ArgumentNullException.ThrowIfNull(reader);
        if (chunkSizeChars <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(chunkSizeChars));
        }
    }

    private static IEnumerable<string> ReadChunksCore(TextReader reader, int chunkSizeChars)
    {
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
