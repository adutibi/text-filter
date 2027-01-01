using TextFilter.Core.Logging;

namespace TextFilter.Core.Filtering;

internal sealed class MinimumLengthFilter : WordFilterBase
{
    private readonly int _minimumLength;
    private readonly IAppLogger _logger;

    /// <summary>Creates the filter that removes words shorter than the minimum length.</summary>
    /// <param name="minimumLength">The shortest core length that is kept. Defaults to 3.</param>
    /// <param name="tokenizer">Optional tokenizer. Uses the default tokenizer when omitted.</param>
    /// <param name="logger">Optional logger. Uses the filter logger when omitted.</param>
    internal MinimumLengthFilter(
        int minimumLength = 3,
        IWordTokenizer? tokenizer = null,
        IAppLogger? logger = null)
        : base(tokenizer ?? new WordTokenizer(logger), logger ?? NLogAppLogger.For<MinimumLengthFilter>())
    {
        if (minimumLength < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(minimumLength));
        }

        _minimumLength = minimumLength;
        _logger = logger ?? NLogAppLogger.For<MinimumLengthFilter>();
    }

    /// <summary>Returns true when the word core is shorter than the minimum length.</summary>
    /// <param name="core">The word after leading and trailing punctuation is stripped.</param>
    public override bool ShouldRemove(string core)
    {
        try
        {
            return Evaluate(core);
        }
        catch (Exception exception)
        {
            _logger.Error(exception, $"Filter2 failed while checking '{core}'.");
            throw;
        }
        finally
        {
            _logger.Trace($"Filter2 finished checking '{core}'.");
        }
    }

    /// <summary>Compares the core length with the configured minimum.</summary>
    /// <param name="core">The word after leading and trailing punctuation is stripped.</param>
    private bool Evaluate(string core)
    {
        ArgumentNullException.ThrowIfNull(core);
        return core.Length < _minimumLength;
    }
}
