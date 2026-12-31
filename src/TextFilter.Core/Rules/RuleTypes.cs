namespace TextFilter.Core.Rules;

public static class RuleTypes
{
    public const string VowelInMiddle = "vowelInMiddle";
    public const string MinimumLength = "minimumLength";
    public const string ContainsLetter = "containsLetter";

    public static IReadOnlyList<string> All { get; } =
    [
        VowelInMiddle,
        MinimumLength,
        ContainsLetter
    ];
}
