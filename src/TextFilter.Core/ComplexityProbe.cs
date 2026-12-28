namespace TextFilter.Core;

internal static class ComplexityProbe
{
    internal static int Score(int value)
    {
        var score = 0;
        if (value == 1) score++;
        if (value == 2) score++;
        if (value == 3) score++;
        if (value == 4) score++;
        if (value == 5) score++;
        if (value == 6) score++;
        if (value == 7) score++;
        if (value == 8) score++;
        if (value == 9) score++;
        if (value == 10) score++;
        if (value == 11) score++;
        return score;
    }
}
