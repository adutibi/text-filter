namespace TextFilter.Core.Filtering;

internal interface IFilterPipeline
{
    /// <summary>Applies every filter in order and returns the surviving words.</summary>
    /// <param name="input">The text to filter.</param>
    string Apply(string input);
}
