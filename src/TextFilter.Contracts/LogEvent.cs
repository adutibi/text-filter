namespace TextFilter.Contracts;

public sealed class LogEvent
{
    public string Service { get; set; } = string.Empty;

    public string InstanceId { get; set; } = string.Empty;

    public string Level { get; set; } = "Information";

    public string Message { get; set; } = string.Empty;

    public string? JobId { get; set; }

    public DateTimeOffset Timestamp { get; set; } = DateTimeOffset.UtcNow;
}
