namespace TextFilter.Core.Rules;

public sealed class FilterRule
{
    public string Id { get; set; } = Guid.NewGuid().ToString("N");

    public string Type { get; set; } = string.Empty;

    public bool Enabled { get; set; } = true;

    public Dictionary<string, string> Parameters { get; set; } = new(StringComparer.OrdinalIgnoreCase);
}
