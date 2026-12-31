namespace TextFilter.Contracts;

public sealed class ChunkResult
{
    public string JobId { get; set; } = string.Empty;

    public int ChunkIndex { get; set; }

    public string WorkerId { get; set; } = string.Empty;

    public bool Succeeded { get; set; }

    public string Output { get; set; } = string.Empty;

    public string? Error { get; set; }
}
