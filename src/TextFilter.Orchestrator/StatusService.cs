using TextFilter.Contracts;
using TextFilter.Messaging;

namespace TextFilter.Orchestrator;

internal sealed class StatusService
{
    private readonly RabbitBus _bus;
    private readonly DockerWorkerScaler _scaler;
    private readonly HttpClient _http;
    private readonly string _loggingUrl;

    public StatusService(
        RabbitBus bus,
        DockerWorkerScaler scaler,
        IHttpClientFactory httpClientFactory,
        IConfiguration configuration)
    {
        _bus = bus;
        _scaler = scaler;
        _http = httpClientFactory.CreateClient();
        _loggingUrl = configuration["LOGGING_URL"] ?? "http://localhost:5082";
    }

    public async Task<ClusterStatusDto> GetAsync(CancellationToken cancellationToken)
    {
        var workers = await _scaler.ListWorkersAsync(cancellationToken);
        var stats = await ReadStatsAsync(cancellationToken);
        return Merge(workers, stats);
    }

    private async Task<LoggingStatsDto> ReadStatsAsync(CancellationToken cancellationToken)
    {
        try
        {
            var stats = await _http.GetFromJsonAsync<LoggingStatsDto>(
                $"{_loggingUrl.TrimEnd('/')}/api/stats",
                cancellationToken);
            return stats ?? new LoggingStatsDto();
        }
        catch
        {
            return new LoggingStatsDto();
        }
    }

    private ClusterStatusDto Merge(IReadOnlyList<WorkerStatusDto> workers, LoggingStatsDto stats)
    {
        var merged = MergeWorkers(workers, stats.Workers);
        return new ClusterStatusDto
        {
            RunningWorkers = CountRunning(merged),
            QueueDepth = (int)_bus.QueueDepth(RabbitTopology.ChunkQueue),
            TotalProcessed = stats.TotalProcessed,
            TotalFailed = stats.TotalFailed,
            Workers = merged,
            Services = stats.Services
        };
    }

    private static List<WorkerStatusDto> MergeWorkers(
        IReadOnlyList<WorkerStatusDto> containers,
        IReadOnlyList<WorkerStatusDto> heartbeats)
    {
        if (containers.Count == 0)
        {
            return heartbeats.Select(CloneHeartbeat).ToList();
        }

        return containers.Select(container => AttachStats(container, heartbeats)).ToList();
    }

    private static WorkerStatusDto AttachStats(
        WorkerStatusDto container,
        IReadOnlyList<WorkerStatusDto> heartbeats)
    {
        var match = FindHeartbeat(container, heartbeats);
        if (match is null)
        {
            return container;
        }

        container.Processed = match.Processed;
        container.Failed = match.Failed;
        container.LastSeen = match.LastSeen;
        return container;
    }

    private static WorkerStatusDto? FindHeartbeat(
        WorkerStatusDto container,
        IReadOnlyList<WorkerStatusDto> heartbeats) =>
        heartbeats.FirstOrDefault(item =>
            item.WorkerId.Contains(container.WorkerId, StringComparison.OrdinalIgnoreCase)
            || container.WorkerId.Contains(item.WorkerId, StringComparison.OrdinalIgnoreCase)
            || container.ContainerId.Contains(item.WorkerId, StringComparison.OrdinalIgnoreCase));

    private static WorkerStatusDto CloneHeartbeat(WorkerStatusDto heartbeat) =>
        new()
        {
            WorkerId = heartbeat.WorkerId,
            State = heartbeat.State,
            Processed = heartbeat.Processed,
            Failed = heartbeat.Failed,
            LastSeen = heartbeat.LastSeen
        };

    private static int CountRunning(IEnumerable<WorkerStatusDto> workers) =>
        workers.Count(worker =>
            string.Equals(worker.State, "running", StringComparison.OrdinalIgnoreCase));
}
