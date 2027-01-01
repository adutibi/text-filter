namespace TextFilter.Core.Filtering;

internal interface ITextFilter
{
    /// <summary>Applies one filter to the supplied text and returns the surviving words.</summary>
    /// <param name="input">The text to filter.</param>
    string Apply(string input);
}
