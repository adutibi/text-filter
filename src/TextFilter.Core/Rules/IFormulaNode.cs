using TextFilter.Core.Filtering;

namespace TextFilter.Core.Rules;

internal interface IFormulaNode
{
    FormulaValue Evaluate(WordToken token);
}
