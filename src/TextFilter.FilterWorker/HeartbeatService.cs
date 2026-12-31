using TextFilter.Messaging;

namespace TextFilter.FilterWorker;

internal sealed class HeartbeatService : BackgroundService
{
    private readonly EventPublisher _events;
    private readonly WorkerStats _stats;

    public HeartbeatService(EventPublisher events, WorkerStats stats)
    {
        _events = events;
        _stats = stats;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            _events.Heartbeat(_stats.Processed, _stats.Failed);
            await Task.Delay(TimeSpan.FromSeconds(2), stoppingToken);
        }
    }
}
