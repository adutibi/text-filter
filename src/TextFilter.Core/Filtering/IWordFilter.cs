namespace TextFilter.Core.Filtering;

internal interface IWordFilter
{
    bool ShouldRemove(string core);
}
