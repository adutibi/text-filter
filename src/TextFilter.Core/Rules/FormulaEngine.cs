using TextFilter.Core.Filtering;

namespace TextFilter.Core.Rules;

internal static class FormulaEngine
{
    public static bool Matches(string formula, WordToken token)
    {
        var value = Parse(formula).Evaluate(token);
        if (value.Kind == FormulaKind.Error)
        {
            return false;
        }

        return value.IsTruthy();
    }

    public static void Validate(string formula)
    {
        if (string.IsNullOrWhiteSpace(formula))
        {
            throw new ArgumentException("A formula rule needs a formula.");
        }

        Parse(formula).Evaluate(new WordToken("Sample", "Sample"));
    }

    private static IFormulaNode Parse(string formula) =>
        new FormulaParser(formula).Parse();
}
