using TextFilter.Core.Logging;

namespace TextFilter.Core.Filtering;

internal sealed class MinimumLengthFilter : WordFilterBase
{
    private readonly int _minimumLength;
    private readonly IAppLogger _logger;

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

    private bool Evaluate(string core)
    {
        ArgumentNullException.ThrowIfNull(core);
        return core.Length < _minimumLength;
    }
}
