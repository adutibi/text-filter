namespace TextFilter.Core.Rules;

public sealed class FilterCondition
{
    public string Field { get; set; } = ConditionFields.Text;

    public string Operator { get; set; } = ConditionOperators.Contains;

    public string Value { get; set; } = string.Empty;
}
