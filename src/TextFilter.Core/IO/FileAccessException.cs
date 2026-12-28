namespace TextFilter.Core.IO;

internal sealed class FileAccessException : Exception
{
    internal FileAccessException(string message)
        : base(message)
    {
    }

    internal FileAccessException(string message, Exception innerException)
        : base(message, innerException)
    {
    }
}
