using TextFilter.Core.Filtering;

namespace TextFilter.Core.Rules;

internal sealed class CallFormulaNode : IFormulaNode
{
    private readonly string _name;
    private readonly IReadOnlyList<IFormulaNode> _arguments;

    public CallFormulaNode(string name, IReadOnlyList<IFormulaNode> arguments)
    {
        _name = name;
        _arguments = arguments;
    }

    public FormulaValue Evaluate(WordToken token)
    {
        if (_name.Equals("ISERROR", StringComparison.OrdinalIgnoreCase))
        {
            return FormulaValue.FromBool(HasError(token));
        }

        var values = _arguments.Select(argument => argument.Evaluate(token)).ToList();
        return FormulaFunctions.Invoke(_name, values);
    }

    private bool HasError(WordToken token)
    {
        try
        {
            return _arguments.Any(argument => argument.Evaluate(token).Kind == FormulaKind.Error);
        }
        catch (ArgumentException)
        {
            return true;
        }
    }
}
