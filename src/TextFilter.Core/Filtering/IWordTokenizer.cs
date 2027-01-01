namespace TextFilter.Core.Filtering;

internal interface IWordTokenizer
{
    /// <summary>Splits text into original tokens and stripped cores.</summary>
    /// <param name="input">The text to split on whitespace.</param>
    IEnumerable<WordToken> Tokenize(string input);
}
