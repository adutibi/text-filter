using TextFilter.Core.Filtering;

namespace TextFilter.Core.Rules;

public static class RuleEngine
{
    public static string Apply(string input, IEnumerable<FilterRule> rules)
    {
        ArgumentNullException.ThrowIfNull(input);
        ArgumentNullException.ThrowIfNull(rules);

        var tokenizer = new WordTokenizer();
        var result = input;
        foreach (var rule in rules)
        {
            result = ApplyRule(result, rule, tokenizer);
        }

        return result;
    }

    public static void Validate(FilterRule rule)
    {
        ArgumentNullException.ThrowIfNull(rule);
        CreateFilter(rule, new WordTokenizer());
    }

    private static string ApplyRule(string input, FilterRule rule, IWordTokenizer tokenizer)
    {
        if (!rule.Enabled)
        {
            return input;
        }

        return CreateFilter(rule, tokenizer).Apply(input);
    }

    private static ITextFilter CreateFilter(FilterRule rule, IWordTokenizer tokenizer)
    {
        ArgumentNullException.ThrowIfNull(rule);

        return rule.Type switch
        {
            RuleTypes.VowelInMiddle => new VowelInMiddleFilter(tokenizer),
            RuleTypes.MinimumLength => CreateMinimumLength(rule, tokenizer),
            RuleTypes.ContainsLetter => CreateContainsLetter(rule, tokenizer),
            _ => throw new ArgumentException($"Unknown filter type '{rule.Type}'.", nameof(rule))
        };
    }

    private static MinimumLengthFilter CreateMinimumLength(FilterRule rule, IWordTokenizer tokenizer)
    {
        var minimumLength = ReadInt(rule, "minimumLength", 3);
        return new MinimumLengthFilter(minimumLength, tokenizer);
    }

    private static ContainsLetterFilter CreateContainsLetter(FilterRule rule, IWordTokenizer tokenizer)
    {
        var letter = ReadLetter(rule, "letter", 't');
        return new ContainsLetterFilter(letter, tokenizer);
    }

    private static int ReadInt(FilterRule rule, string name, int fallback)
    {
        if (!rule.Parameters.TryGetValue(name, out var raw) || string.IsNullOrWhiteSpace(raw))
        {
            return fallback;
        }

        if (!int.TryParse(raw, out var value) || value < 0)
        {
            throw new ArgumentException($"Parameter '{name}' must be a non-negative integer.");
        }

        return value;
    }

    private static char ReadLetter(FilterRule rule, string name, char fallback)
    {
        if (!rule.Parameters.TryGetValue(name, out var raw) || string.IsNullOrWhiteSpace(raw))
        {
            return fallback;
        }

        var trimmed = raw.Trim();
        if (trimmed.Length != 1 || !char.IsLetter(trimmed[0]))
        {
            throw new ArgumentException($"Parameter '{name}' must be a single letter.");
        }

        return trimmed[0];
    }
}
