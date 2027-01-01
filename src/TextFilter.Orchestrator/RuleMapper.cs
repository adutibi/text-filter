using TextFilter.Contracts;
using TextFilter.Core.Rules;

namespace TextFilter.Orchestrator;

internal static class RuleMapper
{
    public static List<FilterRuleDto> ToDtos(IEnumerable<FilterRule> rules) =>
        rules.Select(ToDto).ToList();

    public static List<FilterRule> ToRules(IEnumerable<FilterRuleDto> rules) =>
        rules.Select(ToRule).ToList();

    public static FilterRuleDto ToDto(FilterRule rule)
    {
        var clone = RuleCloner.Clone(rule);
        return new FilterRuleDto
        {
            Id = clone.Id,
            Name = clone.Name,
            Type = clone.Type,
            Enabled = clone.Enabled,
            Action = clone.Action,
            Match = clone.Match,
            Formula = clone.Formula,
            Conditions = clone.Conditions.Select(ToDto).ToList(),
            Parameters = clone.Parameters
        };
    }

    public static FilterRule ToRule(FilterRuleDto dto) =>
        RuleCloner.Clone(new FilterRule
        {
            Id = dto.Id,
            Name = dto.Name,
            Type = dto.Type,
            Enabled = dto.Enabled,
            Action = dto.Action,
            Match = dto.Match,
            Formula = dto.Formula,
            Conditions = (dto.Conditions ?? []).Select(ToCondition).ToList(),
            Parameters = dto.Parameters ?? new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
        });

    private static FilterConditionDto ToDto(FilterCondition condition) =>
        new()
        {
            Field = condition.Field,
            Operator = condition.Operator,
            Value = condition.Value
        };

    private static FilterCondition ToCondition(FilterConditionDto dto) =>
        new()
        {
            Field = dto.Field,
            Operator = dto.Operator,
            Value = dto.Value
        };
}
