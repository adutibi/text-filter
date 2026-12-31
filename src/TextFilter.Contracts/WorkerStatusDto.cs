namespace TextFilter.Contracts;

public sealed class WorkerStatusDto
{
    public string WorkerId { get; set; } = string.Empty;

    public string ContainerId { get; set; } = string.Empty;

    public string State { get; set; } = "unknown";

    public int Processed { get; set; }

    public int Failed { get; set; }

    public DateTimeOffset? LastSeen { get; set; }
}
