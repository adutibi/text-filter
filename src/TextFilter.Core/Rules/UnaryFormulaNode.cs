using TextFilter.Core.Filtering;

namespace TextFilter.Core.Rules;

internal sealed class UnaryFormulaNode : IFormulaNode
{
    private readonly string _op;
    private readonly IFormulaNode _inner;

    public UnaryFormulaNode(string op, IFormulaNode inner)
    {
        _op = op;
        _inner = inner;
    }

    public FormulaValue Evaluate(WordToken token)
    {
        var value = _inner.Evaluate(token);
        if (_op == "-")
        {
            return FormulaValue.FromNumber(-ToNumber(value));
        }

        return FormulaValue.FromBool(!value.IsTruthy());
    }

    private static double ToNumber(FormulaValue value) =>
        value.Kind == FormulaKind.Number
            ? value.Number
            : throw new ArgumentException("Unary minus needs a number.");
}
