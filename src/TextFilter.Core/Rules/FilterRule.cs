namespace TextFilter.Core.Rules;

public sealed class FilterRule
{
    public string Id { get; set; } = Guid.NewGuid().ToString("N");

    public string Name { get; set; } = string.Empty;

    public string Type { get; set; } = string.Empty;

    public bool Enabled { get; set; } = true;

    public string Action { get; set; } = string.Empty;

    public string Match { get; set; } = RuleMatchModes.All;

    public string Formula { get; set; } = string.Empty;

    public List<FilterCondition> Conditions { get; set; } = [];

    public Dictionary<string, string> Parameters { get; set; } = new(StringComparer.OrdinalIgnoreCase);
}
