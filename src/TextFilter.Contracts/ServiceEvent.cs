namespace TextFilter.Contracts;

public sealed class ServiceEvent
{
    public string Kind { get; set; } = string.Empty;

    public LogEvent? Log { get; set; }

    public WorkerHeartbeat? Heartbeat { get; set; }
}
