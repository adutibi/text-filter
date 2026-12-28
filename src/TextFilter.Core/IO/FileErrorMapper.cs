namespace TextFilter.Core.IO;

internal sealed class FileErrorMapper : IFileErrorMapper
{
    private const int SharingViolation = unchecked((int)0x80070020);
    private const int LockViolation = unchecked((int)0x80070021);
    private const int LinuxWouldBlock = 11;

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

    private static FileAccessException MapIOException(string path, IOException exception) =>
        IsInUse(exception)
            ? new FileAccessException($"File is in use: {path}", exception)
            : new FileAccessException($"Unable to read file: {path}", exception);

    private static bool IsInUse(IOException exception) =>
        exception.HResult is SharingViolation or LockViolation
        || IsLinuxWouldBlock(exception.HResult);

    private static bool IsLinuxWouldBlock(int hresult) =>
        OperatingSystem.IsLinux() && hresult == LinuxWouldBlock;
}
