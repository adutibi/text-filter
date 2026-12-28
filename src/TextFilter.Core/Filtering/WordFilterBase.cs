using TextFilter.Core.Logging;

namespace TextFilter.Core.Filtering;

internal abstract class WordFilterBase : ITextFilter, IWordFilter
{
    private readonly IWordTokenizer _tokenizer;
    private readonly IAppLogger _logger;

    protected WordFilterBase(IWordTokenizer tokenizer, IAppLogger logger)
    {
        _tokenizer = tokenizer ?? throw new ArgumentNullException(nameof(tokenizer));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    public abstract bool ShouldRemove(string core);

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

    private string ApplyCore(string input)
    {
        ArgumentNullException.ThrowIfNull(input);

        var survivors = _tokenizer.Tokenize(input)
            .Where(token => !ShouldRemove(token.Core))
            .Select(token => token.Original);

        return string.Join(" ", survivors);
    }
}
