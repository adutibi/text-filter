namespace TextFilter.Core.Rules;

public static class RuleCloner
{
    public static FilterRule Clone(FilterRule rule) =>
        new()
        {
            Id = string.IsNullOrWhiteSpace(rule.Id) ? Guid.NewGuid().ToString("N") : rule.Id,
            Name = rule.Name ?? string.Empty,
            Type = rule.Type,
            Enabled = rule.Enabled,
            Action = DefaultAction(rule),
            Match = string.IsNullOrWhiteSpace(rule.Match) ? RuleMatchModes.All : rule.Match,
            Formula = rule.Formula ?? string.Empty,
            Conditions = (rule.Conditions ?? []).Select(CloneCondition).ToList(),
            Parameters = new Dictionary<string, string>(
                rule.Parameters ?? new Dictionary<string, string>(),
                StringComparer.OrdinalIgnoreCase)
        };

    private static string DefaultAction(FilterRule rule)
    {
        if (!string.IsNullOrWhiteSpace(rule.Action))
        {
            return rule.Action;
        }

        return rule.Type == RuleTypes.Formula ? RuleActions.Keep : RuleActions.Remove;
    }

    public static FilterCondition CloneCondition(FilterCondition condition) =>
        new()
        {
            Field = condition.Field,
            Operator = condition.Operator,
            Value = condition.Value ?? string.Empty
        };
}
