namespace TextFilter.Contracts;

public sealed class ClusterStatusDto
{
    public int RunningWorkers { get; set; }

    public int QueueDepth { get; set; }

    public int TotalProcessed { get; set; }

    public int TotalFailed { get; set; }

    public List<WorkerStatusDto> Workers { get; set; } = [];

    public List<ServiceFailureDto> Services { get; set; } = [];
}
