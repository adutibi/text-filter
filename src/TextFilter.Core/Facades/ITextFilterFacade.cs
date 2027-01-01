using TextFilter.Core.Processing;

namespace TextFilter.Core.Facades;

public interface ITextFilterFacade
{
    /// <summary>Filters the supplied text and returns the surviving words.</summary>
    /// <param name="input">The text to filter.</param>
    TextFilterResult ProcessText(string input);

    /// <summary>Reads a file, filters its contents, and returns the surviving words.</summary>
    /// <param name="path">The path of the file to read.</param>
    TextFilterResult ProcessFile(string path);

    /// <summary>Reads a file, filters its contents, and reports progress while large files are processed.</summary>
    /// <param name="path">The path of the file to read.</param>
    /// <param name="progress">Optional progress sink that receives values from 0 to 100.</param>
    TextFilterResult ProcessFile(string path, IProgress<int>? progress);
}
