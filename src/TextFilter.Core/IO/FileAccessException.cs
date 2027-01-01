namespace TextFilter.Core.IO;

internal sealed class FileAccessException : Exception
{
    /// <summary>Creates a file access error with a caller-facing message.</summary>
    /// <param name="message">The message that describes the file problem.</param>
    internal FileAccessException(string message)
        : base(message)
    {
    }

    /// <summary>Creates a file access error that keeps the original exception.</summary>
    /// <param name="message">The message that describes the file problem.</param>
    /// <param name="innerException">The exception thrown by the file system.</param>
    internal FileAccessException(string message, Exception innerException)
        : base(message, innerException)
    {
    }
}
