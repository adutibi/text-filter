namespace TextFilter.Core.IO;

internal sealed class OpenedTextFile : IDisposable
{
    internal OpenedTextFile(TextReader reader, long length)
    {
        Reader = reader ?? throw new ArgumentNullException(nameof(reader));
        Length = length;
    }

    internal TextReader Reader { get; }

    internal long Length { get; }

    public void Dispose() => Reader.Dispose();
}
