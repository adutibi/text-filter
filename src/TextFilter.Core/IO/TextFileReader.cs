using System.Text;
using TextFilter.Core.Logging;

namespace TextFilter.Core.IO;

internal sealed class TextFileReader : ITextFileReader
{
    private const int BufferSize = 64 * 1024;
    private readonly IFileErrorMapper _errorMapper;
    private readonly IAppLogger _logger;

    /// <summary>Creates a file reader that maps open failures to readable messages.</summary>
    /// <param name="errorMapper">Optional mapper for file exceptions. Uses the default mapper when omitted.</param>
    /// <param name="logger">Optional logger. Uses the file-reader logger when omitted.</param>
    internal TextFileReader(IFileErrorMapper? errorMapper = null, IAppLogger? logger = null)
    {
        _errorMapper = errorMapper ?? new FileErrorMapper();
        _logger = logger ?? NLogAppLogger.For<TextFileReader>();
    }

    /// <summary>Opens a text file for reading and returns its reader and length.</summary>
    /// <param name="path">The path of the file to open.</param>
    public OpenedTextFile Open(string path)
    {
        try
        {
            ValidatePath(path);
            return OpenCore(path);
        }
        catch (Exception exception)
        {
            var mapped = exception as FileAccessException ?? _errorMapper.Map(path, exception);
            _logger.Error(mapped, mapped.Message);
            throw mapped;
        }
        finally
        {
            _logger.Trace($"File reader finished opening '{path}'.");
        }
    }

    /// <summary>Rejects empty paths and paths that contain invalid characters.</summary>
    /// <param name="path">The path supplied by the caller.</param>
    private static void ValidatePath(string path)
    {
        if (string.IsNullOrWhiteSpace(path))
        {
            throw new FileAccessException("Invalid path: the file path is empty.");
        }

        if (path.IndexOfAny(Path.GetInvalidPathChars()) >= 0)
        {
            throw new FileAccessException($"Invalid path: {path}");
        }
    }

    /// <summary>Resolves the path, opens the file, and wraps it in an encoding-aware reader.</summary>
    /// <param name="path">The validated path of the file to open.</param>
    private static OpenedTextFile OpenCore(string path)
    {
        var fullPath = Path.GetFullPath(path);
        EnsureFilePath(fullPath);

        var stream = new FileStream(
            fullPath,
            FileMode.Open,
            FileAccess.Read,
            FileShare.Read,
            BufferSize,
            FileOptions.SequentialScan);

        var reader = CreateReader(stream);
        return new OpenedTextFile(reader, stream.Length);
    }

    /// <summary>Rejects directory paths before the file is opened.</summary>
    /// <param name="fullPath">The absolute path to inspect.</param>
    private static void EnsureFilePath(string fullPath)
    {
        if (Directory.Exists(fullPath))
        {
            throw new FileAccessException($"Path is a directory: {fullPath}");
        }

        var attributes = File.GetAttributes(fullPath);
        if (attributes.HasFlag(FileAttributes.Directory))
        {
            throw new FileAccessException($"Path is a directory: {fullPath}");
        }
    }

    /// <summary>Creates a reader that honours UTF-8 and UTF-16 byte-order marks.</summary>
    /// <param name="stream">The open file stream to read.</param>
    private static StreamReader CreateReader(FileStream stream) =>
        new(
            stream,
            new UTF8Encoding(encoderShouldEmitUTF8Identifier: false, throwOnInvalidBytes: false),
            detectEncodingFromByteOrderMarks: true,
            BufferSize);
}
