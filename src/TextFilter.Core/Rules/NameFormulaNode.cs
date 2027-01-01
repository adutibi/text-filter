using TextFilter.Core.Filtering;

namespace TextFilter.Core.Rules;

internal sealed class NameFormulaNode : IFormulaNode
{
    private readonly string _name;

    public NameFormulaNode(string name)
    {
        _name = name;
    }

    public FormulaValue Evaluate(WordToken token)
    {
        if (_name.Equals("word", StringComparison.OrdinalIgnoreCase))
        {
            return FormulaValue.FromText(token.Core);
        }

        if (_name.Equals("original", StringComparison.OrdinalIgnoreCase))
        {
            return FormulaValue.FromText(token.Original);
        }

        if (_name.Equals("TRUE", StringComparison.OrdinalIgnoreCase))
        {
            return FormulaValue.FromBool(true);
        }

        if (_name.Equals("FALSE", StringComparison.OrdinalIgnoreCase))
        {
            return FormulaValue.FromBool(false);
        }

        throw new ArgumentException($"Unknown formula name '{_name}'.");
    }
}
