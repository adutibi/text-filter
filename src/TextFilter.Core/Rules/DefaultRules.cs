namespace TextFilter.Core.Rules;

public static class DefaultRules
{
    public static IReadOnlyList<FilterRule> Create() =>
    [
        VowelRule(),
        LengthRule(),
        LetterRule()
    ];

    private static FilterRule VowelRule() =>
        new()
        {
            Id = "default-vowel",
            Name = "Vowel in the middle",
            Type = RuleTypes.VowelInMiddle,
            Enabled = true,
            Parameters = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
            {
                ["vowels"] = "aeiou"
            }
        };

    private static FilterRule LengthRule() =>
        new()
        {
            Id = "default-length",
            Name = "Minimum length 3",
            Type = RuleTypes.MinimumLength,
            Enabled = true,
            Parameters = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
            {
                ["minimumLength"] = "3"
            }
        };

    private static FilterRule LetterRule() =>
        new()
        {
            Id = "default-letter",
            Name = "Contains t",
            Type = RuleTypes.ContainsLetter,
            Enabled = true,
            Parameters = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
            {
                ["letter"] = "t"
            }
        };
}
