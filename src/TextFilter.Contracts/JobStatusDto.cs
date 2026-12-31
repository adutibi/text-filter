namespace TextFilter.Contracts;

public sealed class JobStatusDto
{
    public string JobId { get; set; } = string.Empty;

    public string State { get; set; } = "queued";

    public int ChunkCount { get; set; }

    public int CompletedChunks { get; set; }

    public string? Output { get; set; }

    public bool OutputReady { get; set; }

    public string? Error { get; set; }

    public JobStatsDto? Stats { get; set; }
}
