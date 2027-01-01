namespace TextFilter.Core.IO;

internal sealed class FileErrorMapper : IFileErrorMapper
{
    private const int SharingViolation = unchecked((int)0x80070020);
    private const int LockViolation = unchecked((int)0x80070021);
    private const int LinuxWouldBlock = 11;

    /// <summary>Converts a file exception into a message that can be shown to the caller.</summary>
    /// <param name="path">The path that was being opened.</param>
    /// <param name="exception">The exception thrown while opening or reading the file.</param>
    public FileAccessException Map(string path, Exception exception)
    {
        ArgumentNullException.ThrowIfNull(exception);

        if (exception is FileAccessException fileAccessException)
        {
            return fileAccessException;
        }

        return MapKnownException(path, exception)
            ?? new FileAccessException($"Unable to read file: {path}", exception);
    }

    /// <summary>Maps common file exceptions to a specific access error when possible.</summary>
    /// <param name="path">The path that was being opened.</param>
    /// <param name="exception">The exception thrown while opening or reading the file.</param>
    private static FileAccessException? MapKnownException(string path, Exception exception) =>
        exception switch
        {
            FileNotFoundException => new FileAccessException($"File not found: {path}", exception),
            DirectoryNotFoundException => new FileAccessException($"Directory not found: {path}", exception),
            UnauthorizedAccessException => new FileAccessException($"Access denied: {path}", exception),
            PathTooLongException => new FileAccessException($"Path is too long: {path}", exception),
            ArgumentException => new FileAccessException($"Invalid path: {path}", exception),
            NotSupportedException => new FileAccessException($"Invalid path: {path}", exception),
            IOException ioException => MapIOException(path, ioException),
            _ => null
        };

    /// <summary>Maps an I/O exception to either a lock error or a general read error.</summary>
    /// <param name="path">The path that was being opened.</param>
    /// <param name="exception">The I/O exception thrown by the file system.</param>
    private static FileAccessException MapIOException(string path, IOException exception) =>
        IsInUse(exception)
            ? new FileAccessException($"File is in use: {path}", exception)
            : new FileAccessException($"Unable to read file: {path}", exception);

    /// <summary>Returns true when the I/O exception indicates a sharing or lock conflict.</summary>
    /// <param name="exception">The I/O exception to inspect.</param>
    private static bool IsInUse(IOException exception) =>
        exception.HResult is SharingViolation or LockViolation
        || IsLinuxWouldBlock(exception.HResult);

    /// <summary>Returns true when Linux reports that the file lock would block.</summary>
    /// <param name="hresult">The HRESULT from the I/O exception.</param>
    private static bool IsLinuxWouldBlock(int hresult) =>
        OperatingSystem.IsLinux() && hresult == LinuxWouldBlock;
}
