namespace TextFilter.Orchestrator;

internal sealed class JobRecord
{
    public string JobId { get; init; } = string.Empty;

    public string State { get; set; } = "queued";

    public int ChunkCount { get; set; }

    public bool[] Completed { get; set; } = [];

    public string? Error { get; set; }

    public DateTimeOffset CreatedAt { get; init; } = DateTimeOffset.UtcNow;

    public DateTimeOffset? StartedAt { get; set; }

    public DateTimeOffset? CompletedAt { get; set; }

    public long InputBytes { get; set; }

    public long OutputBytes { get; set; }

    public long InputTokens { get; set; }

    public long OutputTokens { get; set; }

    public int MaxQueueDepth { get; set; }

    public int PeakWorkers { get; set; }

    public bool StatsReady { get; set; }

    public string Directory { get; init; } = string.Empty;

    public object Gate { get; } = new();

    public int CompletedChunks => Completed.Count(done => done);

    public string InputPath => Path.Combine(Directory, "input.txt");

    public string ChunksDirectory => Path.Combine(Directory, "chunks");

    public string ResultsDirectory => Path.Combine(Directory, "results");

    public string OutputPath => Path.Combine(Directory, "output.txt");
}
