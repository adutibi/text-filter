namespace TextFilter.Core.Rules;

internal static class WordMetrics
{
    private static readonly HashSet<char> Vowels = ['a', 'e', 'i', 'o', 'u'];

    public static string Middle(string core)
    {
        if (string.IsNullOrEmpty(core))
        {
            return string.Empty;
        }

        if (core.Length % 2 == 1)
        {
            return core[core.Length / 2].ToString();
        }

        var right = core.Length / 2;
        return core[(right - 1)..(right + 1)];
    }

    public static int VowelCount(string core) =>
        core.Count(character => Vowels.Contains(char.ToLowerInvariant(character)));

    public static bool MiddleHasVowel(string core)
    {
        var middle = Middle(core);
        return middle.Any(character => Vowels.Contains(char.ToLowerInvariant(character)));
    }

    public static string FirstLetter(string core) =>
        core.Length == 0 ? string.Empty : core[0].ToString();

    public static string LastLetter(string core) =>
        core.Length == 0 ? string.Empty : core[^1].ToString();
}
