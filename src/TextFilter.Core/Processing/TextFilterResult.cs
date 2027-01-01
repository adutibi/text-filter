namespace TextFilter.Core.Processing;

public sealed class TextFilterResult
{
    /// <summary>Creates a success or failure result.</summary>
    /// <param name="succeeded">True when filtering completed without error.</param>
    /// <param name="output">The surviving words, or an empty string on failure.</param>
    /// <param name="error">The error message when filtering failed.</param>
    private TextFilterResult(bool succeeded, string output, string? error)
    {
        Succeeded = succeeded;
        Output = output;
        Error = error;
    }

    public bool Succeeded { get; }

    public string Output { get; }

    public string? Error { get; }

    /// <summary>Creates a successful result that contains the filtered text.</summary>
    /// <param name="output">The surviving words joined with a single space.</param>
    internal static TextFilterResult Success(string output) =>
        new(true, output, null);

    /// <summary>Creates a failed result that contains an error message.</summary>
    /// <param name="error">The message that describes why filtering failed.</param>
    internal static TextFilterResult Failure(string error) =>
        new(false, string.Empty, error);
}
