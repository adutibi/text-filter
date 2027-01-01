using System.Globalization;
using System.Text;

namespace TextFilter.Core.Rules;

internal sealed class FormulaLexer
{
    private readonly string _text;
    private int _index;

    public FormulaLexer(string text)
    {
        _text = text.Trim().TrimStart('=');
    }

    public FormulaToken Next()
    {
        SkipWhitespace();
        if (_index >= _text.Length)
        {
            return new FormulaToken(FormulaTokenKind.End, string.Empty);
        }

        var current = _text[_index];
        if (char.IsLetter(current) || current == '_')
        {
            return ReadIdentifier();
        }

        if (char.IsDigit(current))
        {
            return ReadNumber();
        }

        return current is '"' or '\'' ? ReadString(current) : ReadSymbol();
    }

    private void SkipWhitespace()
    {
        while (_index < _text.Length && char.IsWhiteSpace(_text[_index]))
        {
            _index++;
        }
    }

    private FormulaToken ReadIdentifier()
    {
        var start = _index;
        while (_index < _text.Length && IsIdentifierPart(_text[_index]))
        {
            _index++;
        }

        return new FormulaToken(FormulaTokenKind.Identifier, _text[start.._index]);
    }

    private FormulaToken ReadNumber()
    {
        var start = _index;
        while (_index < _text.Length && IsNumberPart(_text[_index]))
        {
            _index++;
        }

        var raw = _text[start.._index];
        if (!double.TryParse(raw, NumberStyles.Float, CultureInfo.InvariantCulture, out _))
        {
            throw new ArgumentException($"Invalid number '{raw}'.");
        }

        return new FormulaToken(FormulaTokenKind.Number, raw);
    }

    private FormulaToken ReadString(char quote)
    {
        _index++;
        var builder = new StringBuilder();
        while (_index < _text.Length && _text[_index] != quote)
        {
            builder.Append(_text[_index]);
            _index++;
        }

        if (_index >= _text.Length)
        {
            throw new ArgumentException("A formula string is missing its closing quote.");
        }

        _index++;
        return new FormulaToken(FormulaTokenKind.String, builder.ToString());
    }

    private FormulaToken ReadSymbol()
    {
        if (_index + 1 < _text.Length && IsDoubleSymbol(_text[_index], _text[_index + 1]))
        {
            var symbol = _text[_index..(_index + 2)];
            _index += 2;
            return new FormulaToken(FormulaTokenKind.Symbol, symbol);
        }

        var single = _text[_index].ToString();
        _index++;
        return new FormulaToken(FormulaTokenKind.Symbol, single);
    }

    private static bool IsIdentifierPart(char value) =>
        char.IsLetterOrDigit(value) || value == '_';

    private static bool IsNumberPart(char value) =>
        char.IsDigit(value) || value == '.';

    private static bool IsDoubleSymbol(char first, char second) =>
        (first, second) is ('>', '=') or ('<', '=') or ('<', '>') or ('=', '=');
}
