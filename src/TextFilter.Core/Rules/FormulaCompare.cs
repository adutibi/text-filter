namespace TextFilter.Core.Rules;

internal static class FormulaCompare
{
    public static FormulaValue Apply(string op, FormulaValue left, FormulaValue right)
    {
        if (op is "+" or "-")
        {
            return FormulaValue.FromNumber(ApplyMath(op, left, right));
        }

        var comparison = Compare(left, right);
        return FormulaValue.FromBool(Match(op, comparison));
    }

    private static double ApplyMath(string op, FormulaValue left, FormulaValue right)
    {
        var first = ToNumber(left);
        var second = ToNumber(right);
        return op == "+" ? first + second : first - second;
    }

    private static int Compare(FormulaValue left, FormulaValue right)
    {
        if (left.Kind == FormulaKind.Number && right.Kind == FormulaKind.Number)
        {
            return left.Number.CompareTo(right.Number);
        }

        return string.Compare(left.AsText(), right.AsText(), StringComparison.OrdinalIgnoreCase);
    }

    private static bool Match(string op, int comparison) =>
        op switch
        {
            "=" or "==" => comparison == 0,
            "<>" => comparison != 0,
            ">" => comparison > 0,
            ">=" => comparison >= 0,
            "<" => comparison < 0,
            "<=" => comparison <= 0,
            _ => throw new ArgumentException($"Unknown formula operator '{op}'.")
        };

    private static double ToNumber(FormulaValue value) =>
        value.Kind == FormulaKind.Number
            ? value.Number
            : throw new ArgumentException("This formula operator needs numbers.");
}
