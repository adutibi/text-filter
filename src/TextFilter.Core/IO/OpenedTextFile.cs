namespace TextFilter.Core.IO;

internal sealed class OpenedTextFile : IDisposable
{
    /// <summary>Wraps an open text reader and the file length.</summary>
    /// <param name="reader">The reader for the opened file.</param>
    /// <param name="length">The file size in bytes.</param>
    internal OpenedTextFile(TextReader reader, long length)
    {
        Reader = reader ?? throw new ArgumentNullException(nameof(reader));
        Length = length;
    }

    internal TextReader Reader { get; }

    internal long Length { get; }

    /// <summary>Closes the underlying text reader.</summary>
    public void Dispose() => Reader.Dispose();
}
