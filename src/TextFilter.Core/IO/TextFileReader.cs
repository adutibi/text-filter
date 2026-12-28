using System.Text;
using TextFilter.Core.Logging;

namespace TextFilter.Core.IO;

internal sealed class TextFileReader : ITextFileReader
{
    private const int BufferSize = 64 * 1024;
    private readonly IFileErrorMapper _errorMapper;
    private readonly IAppLogger _logger;

    internal TextFileReader(IFileErrorMapper? errorMapper = null, IAppLogger? logger = null)
    {
        _errorMapper = errorMapper ?? new FileErrorMapper();
        _logger = logger ?? NLogAppLogger.For<TextFileReader>();
    }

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

    private static StreamReader CreateReader(FileStream stream) =>
        new(
            stream,
            new UTF8Encoding(encoderShouldEmitUTF8Identifier: false, throwOnInvalidBytes: false),
            detectEncodingFromByteOrderMarks: true,
            BufferSize);
}
