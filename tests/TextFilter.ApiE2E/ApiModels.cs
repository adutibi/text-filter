namespace TextFilter.ApiE2E;

internal sealed class ClusterStatus
{
    public int RunningWorkers { get; set; }

    public int QueueDepth { get; set; }

    public List<WorkerStatus> Workers { get; set; } = [];
}

internal sealed class WorkerStatus
{
    public string WorkerId { get; set; } = string.Empty;

    public string State { get; set; } = string.Empty;
}

internal sealed class FilterRule
{
    public string Id { get; set; } = string.Empty;

    public string Name { get; set; } = string.Empty;

    public string Type { get; set; } = string.Empty;

    public bool Enabled { get; set; }

    public string Action { get; set; } = string.Empty;

    public string Match { get; set; } = string.Empty;

    public string Formula { get; set; } = string.Empty;

    public List<FilterCondition> Conditions { get; set; } = [];

    public Dictionary<string, string> Parameters { get; set; } = [];
}

internal sealed class FilterCondition
{
    public string Field { get; set; } = string.Empty;

    public string Operator { get; set; } = string.Empty;

    public string Value { get; set; } = string.Empty;
}

internal sealed class RulePreview
{
    public string Output { get; set; } = string.Empty;
}

internal sealed class JobStatus
{
    public string JobId { get; set; } = string.Empty;

    public string State { get; set; } = string.Empty;

    public int ChunkCount { get; set; }

    public int CompletedChunks { get; set; }

    public string? Output { get; set; }

    public bool OutputReady { get; set; }

    public string? Error { get; set; }

    public JobStats? Stats { get; set; }
}

internal sealed class JobStats
{
    public DateTimeOffset? CompletedAt { get; set; }

    public long ProcessingMs { get; set; }

    public long InputTokens { get; set; }

    public long OutputTokens { get; set; }

    public double TimePerTokenMs { get; set; }

    public int MaxQueueDepth { get; set; }

    public int PeakWorkers { get; set; }

    public int ChunkCount { get; set; }
}
