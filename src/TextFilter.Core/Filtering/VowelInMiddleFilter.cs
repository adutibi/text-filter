using TextFilter.Core.Logging;

namespace TextFilter.Core.Filtering;

internal sealed class VowelInMiddleFilter : WordFilterBase
{
    internal const string DefaultVowels = "aeiou";
    private readonly HashSet<char> _vowels;
    private readonly IAppLogger _logger;

    internal VowelInMiddleFilter(
        IWordTokenizer? tokenizer = null,
        IAppLogger? logger = null,
        string vowels = DefaultVowels)
        : base(tokenizer ?? new WordTokenizer(logger), logger ?? NLogAppLogger.For<VowelInMiddleFilter>())
    {
        _vowels = ParseVowels(vowels);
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

    private bool Evaluate(string core)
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

    private bool IsVowel(char value) =>
        _vowels.Contains(char.ToLowerInvariant(value));

    internal static HashSet<char> ParseVowels(string vowels)
    {
        if (string.IsNullOrWhiteSpace(vowels))
        {
            throw new ArgumentException("Vowels must contain at least one letter.", nameof(vowels));
        }

        var parsed = new HashSet<char>();
        foreach (var character in vowels)
        {
            AddVowel(parsed, character);
        }

        if (parsed.Count == 0)
        {
            throw new ArgumentException("Vowels must contain at least one letter.", nameof(vowels));
        }

        return parsed;
    }

    private static void AddVowel(HashSet<char> parsed, char character)
    {
        if (char.IsWhiteSpace(character) || character is ',' or ';')
        {
            return;
        }

        if (!char.IsLetter(character))
        {
            throw new ArgumentException("Vowels must contain letters only.", nameof(character));
        }

        parsed.Add(char.ToLowerInvariant(character));
    }
}
