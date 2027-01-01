namespace TextFilter.Contracts;

public sealed class RulePreviewRequest
{
    public string Text { get; set; } = string.Empty;

    public List<FilterRuleDto> Rules { get; set; } = [];
}
