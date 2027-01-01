namespace TextFilter.Core.Rules;

internal static class WildcardMatcher
{
    public static bool IsMatch(string text, string pattern)
    {
        var source = text.ToLowerInvariant();
        var mask = pattern.ToLowerInvariant();
        return Match(source, mask, 0, 0);
    }

    private static bool Match(string text, string pattern, int textIndex, int patternIndex)
    {
        while (patternIndex < pattern.Length)
        {
            if (pattern[patternIndex] == '*')
            {
                return MatchStar(text, pattern, textIndex, patternIndex);
            }

            if (!MatchOne(text, pattern, textIndex, patternIndex))
            {
                return false;
            }

            textIndex++;
            patternIndex++;
        }

        return textIndex == text.Length;
    }

    private static bool MatchStar(string text, string pattern, int textIndex, int patternIndex)
    {
        for (var skip = textIndex; skip <= text.Length; skip++)
        {
            if (Match(text, pattern, skip, patternIndex + 1))
            {
                return true;
            }
        }

        return false;
    }

    private static bool MatchOne(string text, string pattern, int textIndex, int patternIndex)
    {
        if (textIndex >= text.Length)
        {
            return false;
        }

        return pattern[patternIndex] == '?' || pattern[patternIndex] == text[textIndex];
    }
}
