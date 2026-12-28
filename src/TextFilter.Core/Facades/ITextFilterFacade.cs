using TextFilter.Core.Processing;

namespace TextFilter.Core.Facades;

public interface ITextFilterFacade
{
    TextFilterResult ProcessText(string input);

    TextFilterResult ProcessFile(string path);

    TextFilterResult ProcessFile(string path, IProgress<int>? progress);
}
