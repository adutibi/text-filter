using TextFilter.Contracts;
using TextFilter.Core.Rules;

namespace TextFilter.FilterWorker;

internal static class RuleMapper
{
    public static List<FilterRule> ToRules(IEnumerable<FilterRuleDto> rules) =>
        rules.Select(ToRule).ToList();

    public static FilterRuleDto ToDto(FilterRule rule) =>
        new()
        {
            Id = rule.Id,
            Type = rule.Type,
            Enabled = rule.Enabled,
            Parameters = new Dictionary<string, string>(rule.Parameters, StringComparer.OrdinalIgnoreCase)
        };

    public static FilterRule ToRule(FilterRuleDto dto) =>
        new()
        {
            Id = dto.Id,
            Type = dto.Type,
            Enabled = dto.Enabled,
            Parameters = new Dictionary<string, string>(dto.Parameters, StringComparer.OrdinalIgnoreCase)
        };
}
