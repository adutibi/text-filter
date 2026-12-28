using TextFilter.Core.Logging;

namespace TextFilter.Core.Filtering;

internal sealed class VowelInMiddleFilter : WordFilterBase
{
    private static readonly HashSet<char> Vowels = ['a', 'e', 'i', 'o', 'u'];
    private readonly IAppLogger _logger;

    internal VowelInMiddleFilter(IWordTokenizer? tokenizer = null, IAppLogger? logger = null)
        : base(tokenizer ?? new WordTokenizer(logger), logger ?? NLogAppLogger.For<VowelInMiddleFilter>())
    {
        _logger = logger ?? NLogAppLogger.For<VowelInMiddleFilter>();
    }

    public override bool ShouldRemove(string core)
    {
        try
        {
            return Evaluate(core);
        }
        catch (Exception exception)
        {
            _logger.Error(exception, $"Filter1 failed while checking '{core}'.");
            throw;
        }
        finally
        {
            _logger.Trace($"Filter1 finished checking '{core}'.");
        }
    }

    private static bool Evaluate(string core)
    {
        ArgumentNullException.ThrowIfNull(core);

        if (core.Length == 0)
        {
            return false;
        }

        if (core.Length % 2 == 1)
        {
            return IsVowel(core[core.Length / 2]);
        }

        var rightMiddle = core.Length / 2;
        return IsVowel(core[rightMiddle - 1]) || IsVowel(core[rightMiddle]);
    }

    private static bool IsVowel(char value) =>
        Vowels.Contains(char.ToLowerInvariant(value));
}
