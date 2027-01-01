namespace TextFilter.Contracts;

public sealed class FilterConditionDto
{
    public string Field { get; set; } = "text";

    public string Operator { get; set; } = "contains";

    public string Value { get; set; } = string.Empty;
}
