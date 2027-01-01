using TextFilter.Core.Filtering;

namespace TextFilter.Core.Rules;

internal sealed class BinaryFormulaNode : IFormulaNode
{
    private readonly string _op;
    private readonly IFormulaNode _left;
    private readonly IFormulaNode _right;

    public BinaryFormulaNode(string op, IFormulaNode left, IFormulaNode right)
    {
        _op = op;
        _left = left;
        _right = right;
    }

    public FormulaValue Evaluate(WordToken token)
    {
        if (_op is "AND" or "OR")
        {
            return EvaluateLogic(token);
        }

        return FormulaCompare.Apply(_op, _left.Evaluate(token), _right.Evaluate(token));
    }

    private FormulaValue EvaluateLogic(WordToken token)
    {
        var left = _left.Evaluate(token).IsTruthy();
        if (_op == "AND")
        {
            return FormulaValue.FromBool(left && _right.Evaluate(token).IsTruthy());
        }

        return FormulaValue.FromBool(left || _right.Evaluate(token).IsTruthy());
    }
}
