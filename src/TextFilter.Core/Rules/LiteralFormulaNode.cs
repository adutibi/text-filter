using TextFilter.Core.Filtering;

namespace TextFilter.Core.Rules;

internal sealed class LiteralFormulaNode : IFormulaNode
{
    private readonly FormulaValue _value;

    public LiteralFormulaNode(FormulaValue value)
    {
        _value = value;
    }

    public FormulaValue Evaluate(WordToken token) => _value;
}
