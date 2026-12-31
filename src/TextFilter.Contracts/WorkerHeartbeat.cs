namespace TextFilter.Contracts;

public sealed class WorkerHeartbeat
{
    public string WorkerId { get; set; } = string.Empty;

    public string Service { get; set; } = "filter-worker";

    public int Processed { get; set; }

    public int Failed { get; set; }

    public DateTimeOffset Timestamp { get; set; } = DateTimeOffset.UtcNow;
}
