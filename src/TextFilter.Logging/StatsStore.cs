using System.Collections.Concurrent;
using TextFilter.Contracts;

namespace TextFilter.Logging;

internal sealed class StatsStore
{
    private readonly ConcurrentDictionary<string, WorkerStatusDto> _workers = new();
    private readonly ConcurrentDictionary<string, ServiceFailureDto> _failures = new();
    private readonly ConcurrentQueue<LogEvent> _errors = new();
    private int _processed;
    private int _failed;

    public void Apply(ServiceEvent serviceEvent)
    {
        if (serviceEvent.Kind == "heartbeat" && serviceEvent.Heartbeat is not null)
        {
            ApplyHeartbeat(serviceEvent.Heartbeat);
            return;
        }

        if (serviceEvent.Kind == "log" && serviceEvent.Log is not null)
        {
            ApplyLog(serviceEvent.Log);
        }
    }

    public LoggingStatsDto Snapshot()
    {
        return new LoggingStatsDto
        {
            TotalProcessed = _processed,
            TotalFailed = _failed,
            Workers = _workers.Values.OrderBy(worker => worker.WorkerId).ToList(),
            Services = _failures.Values.OrderBy(item => item.Service).ToList(),
            RecentErrors = _errors.Reverse().Take(50).ToList()
        };
    }

    private void ApplyHeartbeat(WorkerHeartbeat heartbeat)
    {
        var status = _workers.AddOrUpdate(
            heartbeat.WorkerId,
            _ => CreateWorker(heartbeat),
            (_, existing) => UpdateWorker(existing, heartbeat));

        _processed = _workers.Values.Sum(worker => worker.Processed);
        _failed = _workers.Values.Sum(worker => worker.Failed);
        _ = status;
    }

    private void ApplyLog(LogEvent log)
    {
        if (!string.Equals(log.Level, "Error", StringComparison.OrdinalIgnoreCase))
        {
            return;
        }

        EnqueueError(log);
        RecordFailure(log);
    }

    private void EnqueueError(LogEvent log)
    {
        _errors.Enqueue(log);
        while (_errors.Count > 50)
        {
            _errors.TryDequeue(out _);
        }
    }

    private void RecordFailure(LogEvent log)
    {
        var key = $"{log.Service}:{log.InstanceId}";
        _failures.AddOrUpdate(
            key,
            _ => CreateFailure(log),
            (_, existing) => UpdateFailure(existing, log));
    }

    private static WorkerStatusDto CreateWorker(WorkerHeartbeat heartbeat) =>
        new()
        {
            WorkerId = heartbeat.WorkerId,
            State = "running",
            Processed = heartbeat.Processed,
            Failed = heartbeat.Failed,
            LastSeen = heartbeat.Timestamp
        };

    private static WorkerStatusDto UpdateWorker(WorkerStatusDto existing, WorkerHeartbeat heartbeat)
    {
        existing.Processed = heartbeat.Processed;
        existing.Failed = heartbeat.Failed;
        existing.LastSeen = heartbeat.Timestamp;
        existing.State = "running";
        return existing;
    }

    private static ServiceFailureDto CreateFailure(LogEvent log) =>
        new()
        {
            Service = log.Service,
            InstanceId = log.InstanceId,
            Failures = 1,
            LastError = log.Message,
            LastFailure = log.Timestamp
        };

    private static ServiceFailureDto UpdateFailure(ServiceFailureDto existing, LogEvent log)
    {
        existing.Failures++;
        existing.LastError = log.Message;
        existing.LastFailure = log.Timestamp;
        return existing;
    }
}
