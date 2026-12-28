namespace TextFilter.Core.Processing;

internal interface IChunkReader
{
    IEnumerable<string> ReadChunks(TextReader reader, int chunkSizeChars);
}
