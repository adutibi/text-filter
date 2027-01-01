namespace TextFilter.Core.Processing;

internal interface IChunkReader
{
    /// <summary>Splits a text reader into chunks that end on whitespace.</summary>
    /// <param name="reader">The reader that supplies the file contents.</param>
    /// <param name="chunkSizeChars">The preferred chunk size in characters.</param>
    IEnumerable<string> ReadChunks(TextReader reader, int chunkSizeChars);
}
