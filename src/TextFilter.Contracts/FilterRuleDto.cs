namespace TextFilter.Contracts;

public sealed class FilterRuleDto
{
    public string Id { get; set; } = string.Empty;

    public string Name { get; set; } = string.Empty;

    public string Type { get; set; } = string.Empty;

    public bool Enabled { get; set; } = true;

    public string Action { get; set; } = "remove";

    public string Match { get; set; } = "all";

    public string Formula { get; set; } = string.Empty;

    public List<FilterConditionDto> Conditions { get; set; } = [];

    public Dictionary<string, string> Parameters { get; set; } = new(StringComparer.OrdinalIgnoreCase);
}
