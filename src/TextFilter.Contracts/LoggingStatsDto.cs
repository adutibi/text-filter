namespace TextFilter.Contracts;

public sealed class LoggingStatsDto
{
    public int TotalProcessed { get; set; }

    public int TotalFailed { get; set; }

    public List<WorkerStatusDto> Workers { get; set; } = [];

    public List<ServiceFailureDto> Services { get; set; } = [];

    public List<LogEvent> RecentErrors { get; set; } = [];
}
