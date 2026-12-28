namespace TextFilter.Core.IO;

internal interface IFileErrorMapper
{
    FileAccessException Map(string path, Exception exception);
}
