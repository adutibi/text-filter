using TextFilter.Contracts;

namespace TextFilter.Messaging;

public sealed class EventPublisher
{
    private readonly RabbitBus _bus;
    private readonly string _service;
    private readonly string _instanceId;

    public EventPublisher(RabbitBus bus, string service, string instanceId)
    {
        _bus = bus;
        _service = service;
        _instanceId = instanceId;
    }

    public void Info(string message, string? jobId = null) =>
        PublishLog("Information", message, jobId);

    public void Error(string message, string? jobId = null) =>
        PublishLog("Error", message, jobId);

    public void Heartbeat(int processed, int failed)
    {
        var heartbeat = new WorkerHeartbeat
        {
            WorkerId = _instanceId,
            Service = _service,
            Processed = processed,
            Failed = failed,
            Timestamp = DateTimeOffset.UtcNow
        };

        _bus.Publish(
            RabbitTopology.EventExchange,
            string.Empty,
            new ServiceEvent { Kind = "heartbeat", Heartbeat = heartbeat });
    }

    private void PublishLog(string level, string message, string? jobId)
    {
        var log = new LogEvent
        {
            Service = _service,
            InstanceId = _instanceId,
            Level = level,
            Message = message,
            JobId = jobId,
            Timestamp = DateTimeOffset.UtcNow
        };

        _bus.Publish(
            RabbitTopology.EventExchange,
            string.Empty,
            new ServiceEvent { Kind = "log", Log = log });
    }
}
