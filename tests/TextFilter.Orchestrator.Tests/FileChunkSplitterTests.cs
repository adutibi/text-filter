using TextFilter.Orchestrator;

namespace TextFilter.Orchestrator.Tests;

public class FileChunkSplitterTests
{
    [Fact]
    public void EmptyFileStillProducesOneChunk()
    {
        using var folder = new TempFolder();
        var input = folder.Write("empty.txt", string.Empty);

        var count = FileChunkSplitter.WriteChunks(input, folder.PathFor("chunks"), 8);

        Assert.Equal(1, count);
        Assert.Equal(string.Empty, File.ReadAllText(FileChunkSplitter.ChunkPath(folder.PathFor("chunks"), 0)));
    }

    [Fact]
    public void SplitsOnWhitespaceBoundaries()
    {
        using var folder = new TempFolder();
        var input = folder.Write("words.txt", "alpha beta gamma");

        var count = FileChunkSplitter.WriteChunks(input, folder.PathFor("chunks"), 8);
        var joined = string.Concat(
            Enumerable.Range(0, count).Select(index =>
                File.ReadAllText(FileChunkSplitter.ChunkPath(folder.PathFor("chunks"), index))));

        Assert.True(count >= 2);
        Assert.Equal("alpha beta gamma", joined);
    }
}
