namespace TextFilter.Core.Rules;

public static class ConditionFields
{
    public const string Text = "text";
    public const string Original = "original";
    public const string Length = "length";
    public const string FirstLetter = "firstLetter";
    public const string LastLetter = "lastLetter";
    public const string Middle = "middle";
    public const string VowelCount = "vowelCount";

    public static bool IsNumeric(string field) =>
        field is Length or VowelCount;
}
