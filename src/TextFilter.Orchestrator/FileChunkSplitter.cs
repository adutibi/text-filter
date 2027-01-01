using System.Text;

namespace TextFilter.Orchestrator;

internal static class FileChunkSplitter
{
    public static int WriteChunks(string inputPath, string chunksDirectory, int chunkSizeChars)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(inputPath);
        ArgumentException.ThrowIfNullOrWhiteSpace(chunksDirectory);
        if (chunkSizeChars <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(chunkSizeChars));
        }

        Directory.CreateDirectory(chunksDirectory);
        using var reader = OpenReader(inputPath);
        return WriteAll(reader, chunksDirectory, chunkSizeChars);
    }

    public static string ChunkPath(string chunksDirectory, int index) =>
        Path.Combine(chunksDirectory, $"{index:D8}.txt");

    private static StreamReader OpenReader(string path) =>
        new(path, Encoding.UTF8, detectEncodingFromByteOrderMarks: true);

    private static int WriteAll(StreamReader reader, string directory, int chunkSizeChars)
    {
        var index = 0;
        var buffer = new char[Math.Min(chunkSizeChars, 8192)];
        var chunk = new StringBuilder();

        while (true)
        {
            var next = ReadNextChunk(reader, buffer, chunk, chunkSizeChars);
            if (next is null)
            {
                return EnsureAtLeastOne(directory, index);
            }

            File.WriteAllText(ChunkPath(directory, index), next);
            index++;
        }
    }

    private static int EnsureAtLeastOne(string directory, int index)
    {
        if (index > 0)
        {
            return index;
        }

        File.WriteAllText(ChunkPath(directory, 0), string.Empty);
        return 1;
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
