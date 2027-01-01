using TextFilter.Core.Logging;

namespace TextFilter.Core.Filtering;

internal abstract class WordFilterBase : ITextFilter, IWordFilter
{
    private readonly IWordTokenizer _tokenizer;
    private readonly IAppLogger _logger;

    /// <summary>Creates a word filter that tokenizes input before testing each core.</summary>
    /// <param name="tokenizer">The tokenizer used to split and strip words.</param>
    /// <param name="logger">The logger used for filter failures and traces.</param>
    protected WordFilterBase(IWordTokenizer tokenizer, IAppLogger logger)
    {
        _tokenizer = tokenizer ?? throw new ArgumentNullException(nameof(tokenizer));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    /// <summary>Returns true when the word core should be removed.</summary>
    /// <param name="core">The word after leading and trailing punctuation is stripped.</param>
    public abstract bool ShouldRemove(string core);

    /// <summary>Removes matching words and returns the surviving original tokens.</summary>
    /// <param name="input">The text to filter.</param>
    public string Apply(string input)
    {
        try
        {
            return ApplyCore(input);
        }
        catch (Exception exception)
        {
            _logger.Error(exception, $"{GetType().Name} failed while applying the filter.");
            throw;
        }
        finally
        {
            _logger.Trace($"{GetType().Name} finished applying the filter.");
        }
    }

    /// <summary>Tokenizes the input and keeps original tokens whose cores survive the filter.</summary>
    /// <param name="input">The text to filter.</param>
    private string ApplyCore(string input)
    {
        ArgumentNullException.ThrowIfNull(input);

        var survivors = _tokenizer.Tokenize(input)
            .Where(token => !ShouldRemove(token.Core))
            .Select(token => token.Original);

        return string.Join(" ", survivors);
    }
}
