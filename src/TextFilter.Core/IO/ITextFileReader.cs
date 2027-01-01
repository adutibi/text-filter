namespace TextFilter.Core.IO;

internal interface ITextFileReader
{
    /// <summary>Opens a text file for reading and returns its reader and length.</summary>
    /// <param name="path">The path of the file to open.</param>
    OpenedTextFile Open(string path);
}
