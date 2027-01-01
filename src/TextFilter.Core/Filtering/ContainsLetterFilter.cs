using TextFilter.Core.Logging;

namespace TextFilter.Core.Filtering;

internal sealed class ContainsLetterFilter : WordFilterBase
{
    private readonly char _letter;
    private readonly IAppLogger _logger;

    /// <summary>Creates the filter that removes words containing the chosen letter.</summary>
    /// <param name="letter">The letter to search for, ignoring case. Defaults to t.</param>
    /// <param name="tokenizer">Optional tokenizer. Uses the default tokenizer when omitted.</param>
    /// <param name="logger">Optional logger. Uses the filter logger when omitted.</param>
    internal ContainsLetterFilter(
        char letter = 't',
        IWordTokenizer? tokenizer = null,
        IAppLogger? logger = null)
        : base(tokenizer ?? new WordTokenizer(logger), logger ?? NLogAppLogger.For<ContainsLetterFilter>())
    {
        _letter = char.ToLowerInvariant(letter);
        _logger = logger ?? NLogAppLogger.For<ContainsLetterFilter>();
    }

    /// <summary>Returns true when the word core contains the configured letter.</summary>
    /// <param name="core">The word after leading and trailing punctuation is stripped.</param>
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

    /// <summary>Scans the core for the configured letter without regard to case.</summary>
    /// <param name="core">The word after leading and trailing punctuation is stripped.</param>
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
