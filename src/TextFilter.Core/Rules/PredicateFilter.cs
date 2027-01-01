using TextFilter.Core.Filtering;

namespace TextFilter.Core.Rules;

internal sealed class PredicateFilter : ITextFilter
{
    private readonly IWordTokenizer _tokenizer;
    private readonly Func<WordToken, bool> _keep;

    public PredicateFilter(IWordTokenizer tokenizer, Func<WordToken, bool> keep)
    {
        _tokenizer = tokenizer;
        _keep = keep;
    }

    public string Apply(string input)
    {
        ArgumentNullException.ThrowIfNull(input);
        var survivors = _tokenizer.Tokenize(input)
            .Where(token => _keep(token))
            .Select(token => token.Original);
        return string.Join(" ", survivors);
    }
}
