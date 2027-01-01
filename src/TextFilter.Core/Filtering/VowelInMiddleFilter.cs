using TextFilter.Core.Logging;

namespace TextFilter.Core.Filtering;

internal sealed class VowelInMiddleFilter : WordFilterBase
{
    private static readonly HashSet<char> Vowels = ['a', 'e', 'i', 'o', 'u'];
    private readonly IAppLogger _logger;

    /// <summary>Creates the filter that removes words with a vowel in the middle.</summary>
    /// <param name="tokenizer">Optional tokenizer. Uses the default tokenizer when omitted.</param>
    /// <param name="logger">Optional logger. Uses the filter logger when omitted.</param>
    internal VowelInMiddleFilter(IWordTokenizer? tokenizer = null, IAppLogger? logger = null)
        : base(tokenizer ?? new WordTokenizer(logger), logger ?? NLogAppLogger.For<VowelInMiddleFilter>())
    {
        _logger = logger ?? NLogAppLogger.For<VowelInMiddleFilter>();
    }

    /// <summary>Returns true when the middle letter or letters include a vowel.</summary>
    /// <param name="core">The word after leading and trailing punctuation is stripped.</param>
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

    /// <summary>Checks the centre letter of odd-length words and the centre pair of even-length words.</summary>
    /// <param name="core">The word after leading and trailing punctuation is stripped.</param>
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

    /// <summary>Returns true when the character is a, e, i, o, or u.</summary>
    /// <param name="value">The character to test, ignoring case.</param>
    private static bool IsVowel(char value) =>
        Vowels.Contains(char.ToLowerInvariant(value));
}
