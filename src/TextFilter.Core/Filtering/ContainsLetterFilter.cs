using TextFilter.Core.Logging;

namespace TextFilter.Core.Filtering;

internal sealed class ContainsLetterFilter : WordFilterBase
{
    private readonly char _letter;
    private readonly IAppLogger _logger;

    internal ContainsLetterFilter(
        char letter = 't',
        IWordTokenizer? tokenizer = null,
        IAppLogger? logger = null)
        : base(tokenizer ?? new WordTokenizer(logger), logger ?? NLogAppLogger.For<ContainsLetterFilter>())
    {
        _letter = char.ToLowerInvariant(letter);
        _logger = logger ?? NLogAppLogger.For<ContainsLetterFilter>();
    }

    public override bool ShouldRemove(string core)
    {
        try
        {
            return Evaluate(core);
        }
        catch (Exception exception)
        {
            _logger.Error(exception, $"Filter3 failed while checking '{core}'.");
            throw;
        }
        finally
        {
            _logger.Trace($"Filter3 finished checking '{core}'.");
        }
    }

    private bool Evaluate(string core)
    {
        ArgumentNullException.ThrowIfNull(core);

        foreach (var character in core)
        {
            if (char.ToLowerInvariant(character) == _letter)
            {
                return true;
            }
        }

        return false;
    }
}
