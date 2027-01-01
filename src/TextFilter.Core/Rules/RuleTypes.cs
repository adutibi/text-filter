namespace TextFilter.Core.Rules;

public static class RuleTypes
{
    public const string VowelInMiddle = "vowelInMiddle";
    public const string MinimumLength = "minimumLength";
    public const string ContainsLetter = "containsLetter";
    public const string Condition = "condition";
    public const string Formula = "formula";

    public static IReadOnlyList<string> All { get; } =
    [
        VowelInMiddle,
        MinimumLength,
        ContainsLetter,
        Condition,
        Formula
    ];
}
