namespace TextFilter.Contracts;

public sealed class JobStatsDto
{
    public DateTimeOffset? StartedAt { get; set; }

    public DateTimeOffset? CompletedAt { get; set; }

    public long ProcessingMs { get; set; }

    public long InputBytes { get; set; }

    public long OutputBytes { get; set; }

    public long InputTokens { get; set; }

    public long OutputTokens { get; set; }

    public double TimePerTokenMs { get; set; }

    public int MaxQueueDepth { get; set; }

    public int PeakWorkers { get; set; }

    public int ChunkCount { get; set; }
}
