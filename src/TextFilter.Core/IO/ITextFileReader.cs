namespace TextFilter.Core.IO;

internal interface ITextFileReader
{
    OpenedTextFile Open(string path);
}
