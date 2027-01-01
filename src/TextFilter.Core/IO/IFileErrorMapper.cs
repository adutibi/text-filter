namespace TextFilter.Core.IO;

internal interface IFileErrorMapper
{
    /// <summary>Converts a file exception into a message that can be shown to the caller.</summary>
    /// <param name="path">The path that was being opened.</param>
    /// <param name="exception">The exception thrown while opening or reading the file.</param>
    FileAccessException Map(string path, Exception exception);
}
