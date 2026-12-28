namespace TextFilter.Core.Processing;

internal interface ITextProcessor
{
    TextFilterResult ProcessText(string input);

    TextFilterResult ProcessFile(string path);

    TextFilterResult ProcessFile(string path, IProgress<int>? progress);
}
