using TextFilter.Contracts;
using TextFilter.Core.Rules;

namespace TextFilter.FilterWorker;

internal static class RuleMapper
{
    public static List<FilterRule> ToRules(IEnumerable<FilterRuleDto> rules) =>
        rules.Select(ToRule).ToList();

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

    private static FilterCondition ToCondition(FilterConditionDto dto) =>
        new()
        {
            Field = dto.Field,
            Operator = dto.Operator,
            Value = dto.Value
        };
}
