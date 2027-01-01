using System.Globalization;

namespace TextFilter.Core.Rules;

internal sealed class FormulaParser
{
    private readonly FormulaLexer _lexer;
    private FormulaToken _current;

    public FormulaParser(string formula)
    {
        _lexer = new FormulaLexer(formula);
        _current = _lexer.Next();
    }

    public IFormulaNode Parse()
    {
        var node = ParseOr();
        Expect(FormulaTokenKind.End, "The formula has unexpected extra text.");
        return node;
    }

    private IFormulaNode ParseOr()
    {
        var left = ParseAnd();
        while (IsKeyword("OR"))
        {
            Next();
            left = new BinaryFormulaNode("OR", left, ParseAnd());
        }

        return left;
    }

    private IFormulaNode ParseAnd()
    {
        var left = ParseCompare();
        while (IsKeyword("AND"))
        {
            Next();
            left = new BinaryFormulaNode("AND", left, ParseCompare());
        }

        return left;
    }

    private IFormulaNode ParseCompare()
    {
        var left = ParseAdd();
        if (!IsCompare(_current.Text))
        {
            return left;
        }

        var op = _current.Text;
        Next();
        return new BinaryFormulaNode(op, left, ParseAdd());
    }

    private IFormulaNode ParseAdd()
    {
        var left = ParseUnary();
        while (_current.Text is "+" or "-")
        {
            var op = _current.Text;
            Next();
            left = new BinaryFormulaNode(op, left, ParseUnary());
        }

        return left;
    }

    private IFormulaNode ParseUnary()
    {
        if (_current.Text is "-" or "NOT")
        {
            var op = _current.Text;
            Next();
            return new UnaryFormulaNode(op, ParseUnary());
        }

        return ParsePrimary();
    }

    private IFormulaNode ParsePrimary()
    {
        if (_current.Kind == FormulaTokenKind.Number)
        {
            return ReadNumber();
        }

        if (_current.Kind == FormulaTokenKind.String)
        {
            return ReadString();
        }

        if (_current.Text == "(")
        {
            return ReadGroup();
        }

        return ReadNameOrCall();
    }

    private IFormulaNode ReadNumber()
    {
        var value = double.Parse(_current.Text, CultureInfo.InvariantCulture);
        Next();
        return new LiteralFormulaNode(FormulaValue.FromNumber(value));
    }

    private IFormulaNode ReadString()
    {
        var value = _current.Text;
        Next();
        return new LiteralFormulaNode(FormulaValue.FromText(value));
    }

    private IFormulaNode ReadGroup()
    {
        Next();
        var node = ParseOr();
        ExpectSymbol(")", "The formula is missing a closing parenthesis.");
        return node;
    }

    private IFormulaNode ReadNameOrCall()
    {
        if (_current.Kind != FormulaTokenKind.Identifier)
        {
            throw new ArgumentException("The formula is missing a name or value.");
        }

        var name = _current.Text;
        Next();
        return _current.Text == "(" ? ReadCall(name) : new NameFormulaNode(name);
    }

    private IFormulaNode ReadCall(string name)
    {
        Next();
        var arguments = ReadArguments();
        ExpectSymbol(")", "The formula function is missing a closing parenthesis.");
        return new CallFormulaNode(name, arguments);
    }

    private List<IFormulaNode> ReadArguments()
    {
        var arguments = new List<IFormulaNode>();
        if (_current.Text == ")")
        {
            return arguments;
        }

        arguments.Add(ParseOr());
        while (_current.Text == ",")
        {
            Next();
            arguments.Add(ParseOr());
        }

        return arguments;
    }

    private bool IsKeyword(string keyword) =>
        _current.Kind == FormulaTokenKind.Identifier
        && _current.Text.Equals(keyword, StringComparison.OrdinalIgnoreCase);

    private static bool IsCompare(string text) =>
        text is "=" or "==" or "<>" or ">" or ">=" or "<" or "<=";

    private void Expect(FormulaTokenKind kind, string message)
    {
        if (_current.Kind != kind)
        {
            throw new ArgumentException(message);
        }

        if (kind != FormulaTokenKind.End)
        {
            Next();
        }
    }

    private void ExpectSymbol(string symbol, string message)
    {
        if (_current.Text != symbol)
        {
            throw new ArgumentException(message);
        }

        Next();
    }

    private void Next() => _current = _lexer.Next();
}
