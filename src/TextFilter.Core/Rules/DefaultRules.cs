namespace TextFilter.Core.Rules;

public static class DefaultRules
{
    public static IReadOnlyList<FilterRule> Create() =>
    [
        new FilterRule { Id = "default-vowel", Type = RuleTypes.VowelInMiddle, Enabled = true },
        new FilterRule
        {
            Id = "default-length",
            Type = RuleTypes.MinimumLength,
            Enabled = true,
            Parameters = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
            {
                ["minimumLength"] = "3"
            }
        },
        new FilterRule
        {
            Id = "default-letter",
            Type = RuleTypes.ContainsLetter,
            Enabled = true,
            Parameters = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
            {
                ["letter"] = "t"
            }
        }
    ];
}
