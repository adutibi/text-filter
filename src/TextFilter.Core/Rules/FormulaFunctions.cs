namespace TextFilter.Core.Rules;

internal static class FormulaFunctions
{
    private static readonly Dictionary<string, Func<IReadOnlyList<FormulaValue>, FormulaValue>> Handlers =
        new(StringComparer.OrdinalIgnoreCase)
        {
            ["AND"] = args => FormulaValue.FromBool(args.All(value => value.IsTruthy())),
            ["OR"] = args => FormulaValue.FromBool(args.Any(value => value.IsTruthy())),
            ["NOT"] = args => FormulaValue.FromBool(!args[0].IsTruthy()),
            ["LEN"] = args => FormulaValue.FromNumber(Text(args, 0).Length),
            ["LOWER"] = args => FormulaValue.FromText(Text(args, 0).ToLowerInvariant()),
            ["UPPER"] = args => FormulaValue.FromText(Text(args, 0).ToUpperInvariant()),
            ["LEFT"] = Left,
            ["RIGHT"] = Right,
            ["MID"] = Mid,
            ["FIND"] = args => Find(args, ignoreCase: false),
            ["SEARCH"] = args => Find(args, ignoreCase: true),
            ["CONTAINS"] = args => FormulaValue.FromBool(Contains(args)),
            ["STARTSWITH"] = args => FormulaValue.FromBool(Starts(args)),
            ["ENDSWITH"] = args => FormulaValue.FromBool(Ends(args)),
            ["EXACT"] = args => FormulaValue.FromBool(Text(args, 0) == Text(args, 1)),
            ["VOWELS"] = args => FormulaValue.FromNumber(WordMetrics.VowelCount(Text(args, 0))),
            ["MIDDLE"] = args => FormulaValue.FromText(WordMetrics.Middle(Text(args, 0))),
            ["HASVOWEL"] = args => FormulaValue.FromBool(WordMetrics.VowelCount(Text(args, 0)) > 0),
            ["ISNUMBER"] = args => FormulaValue.FromBool(args.Count == 1 && args[0].Kind == FormulaKind.Number),
            ["INT"] = args => FormulaValue.FromNumber(Math.Truncate(Number(args, 0))),
            ["MOD"] = args => FormulaValue.FromNumber(Number(args, 0) % Number(args, 1))
        };

    public static FormulaValue Invoke(string name, IReadOnlyList<FormulaValue> args)
    {
        if (!Handlers.TryGetValue(name, out var handler))
        {
            throw new ArgumentException($"Unknown formula function '{name}'.");
        }

        return handler(args);
    }

    private static string Text(IReadOnlyList<FormulaValue> args, int index) =>
        args[index].AsText();

    private static double Number(IReadOnlyList<FormulaValue> args, int index) =>
        args[index].Kind == FormulaKind.Number
            ? args[index].Number
            : throw new ArgumentException("This formula function needs a number.");

    private static FormulaValue Left(IReadOnlyList<FormulaValue> args)
    {
        var text = Text(args, 0);
        var count = Count(args, 1, text.Length);
        return FormulaValue.FromText(text[..Math.Min(count, text.Length)]);
    }

    private static FormulaValue Right(IReadOnlyList<FormulaValue> args)
    {
        var text = Text(args, 0);
        var count = Count(args, 1, text.Length);
        return FormulaValue.FromText(text[^Math.Min(count, text.Length)..]);
    }

    private static FormulaValue Mid(IReadOnlyList<FormulaValue> args)
    {
        var text = Text(args, 0);
        var start = Math.Max(1, (int)Number(args, 1));
        var count = Count(args, 2, 0);
        return FormulaValue.FromText(Slice(text, start, count));
    }

    private static string Slice(string text, int start, int count)
    {
        if (start > text.Length)
        {
            return string.Empty;
        }

        return text.Substring(start - 1, Math.Min(count, text.Length - start + 1));
    }

    private static FormulaValue Find(IReadOnlyList<FormulaValue> args, bool ignoreCase)
    {
        var comparison = ignoreCase ? StringComparison.OrdinalIgnoreCase : StringComparison.Ordinal;
        var index = Text(args, 1).IndexOf(Text(args, 0), comparison);
        return index < 0
            ? FormulaValue.Error("The text was not found.")
            : FormulaValue.FromNumber(index + 1);
    }

    private static bool Contains(IReadOnlyList<FormulaValue> args) =>
        Text(args, 0).Contains(Text(args, 1), StringComparison.OrdinalIgnoreCase);

    private static bool Starts(IReadOnlyList<FormulaValue> args) =>
        Text(args, 0).StartsWith(Text(args, 1), StringComparison.OrdinalIgnoreCase);

    private static bool Ends(IReadOnlyList<FormulaValue> args) =>
        Text(args, 0).EndsWith(Text(args, 1), StringComparison.OrdinalIgnoreCase);

    private static int Count(IReadOnlyList<FormulaValue> args, int index, int fallback) =>
        args.Count > index ? Math.Max(0, (int)Number(args, index)) : fallback;
}
