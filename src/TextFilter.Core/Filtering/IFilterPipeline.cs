namespace TextFilter.Core.Filtering;

internal interface IFilterPipeline
{
    string Apply(string input);
}
