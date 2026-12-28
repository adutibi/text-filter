namespace TextFilter.Core.Filtering;

internal interface IWordTokenizer
{
    IEnumerable<WordToken> Tokenize(string input);
}
