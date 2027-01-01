namespace TextFilter.Core.Filtering;

internal interface IWordFilter
{
    /// <summary>Returns true when the word core should be removed.</summary>
    /// <param name="core">The word after leading and trailing punctuation is stripped.</param>
    bool ShouldRemove(string core);
}
