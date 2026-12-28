namespace TextFilter.Core.Processing;

public sealed class TextFilterResult
{
    private TextFilterResult(bool succeeded, string output, string? error)
    {
        Succeeded = succeeded;
        Output = output;
        Error = error;
    }

    public bool Succeeded { get; }

    public string Output { get; }

    public string? Error { get; }

    internal static TextFilterResult Success(string output) =>
        new(true, output, null);

    internal static TextFilterResult Failure(string error) =>
        new(false, string.Empty, error);
}
