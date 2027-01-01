namespace TextFilter.Core.Rules;

internal readonly struct FormulaValue
{
    private FormulaValue(string text, double number, bool flag, FormulaKind kind)
    {
        Text = text;
        Number = number;
        Flag = flag;
        Kind = kind;
    }

    public string Text { get; }

    public double Number { get; }

    public bool Flag { get; }

    public FormulaKind Kind { get; }

    public static FormulaValue FromText(string text) =>
        new(text, 0, false, FormulaKind.Text);

    public static FormulaValue FromNumber(double number) =>
        new(string.Empty, number, false, FormulaKind.Number);

    public static FormulaValue FromBool(bool flag) =>
        new(string.Empty, 0, flag, FormulaKind.Boolean);

    public static FormulaValue Error(string message) =>
        new(message, 0, false, FormulaKind.Error);

    public bool IsTruthy() =>
        Kind switch
        {
            FormulaKind.Boolean => Flag,
            FormulaKind.Number => Number != 0,
            FormulaKind.Text => Text.Length > 0,
            _ => false
        };

    public string AsText() =>
        Kind switch
        {
            FormulaKind.Text => Text,
            FormulaKind.Number => Number.ToString(System.Globalization.CultureInfo.InvariantCulture),
            FormulaKind.Boolean => Flag ? "TRUE" : "FALSE",
            _ => Text
        };
}

internal enum FormulaKind
{
    Text,
    Number,
    Boolean,
    Error
}
