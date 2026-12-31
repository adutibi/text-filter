using Microsoft.AspNetCore.SignalR;

namespace TextFilter.Orchestrator;

internal sealed class StatusBroadcaster : BackgroundService
{
    private readonly StatusService _status;
    private readonly JobCoordinator _jobs;
    private readonly IHubContext<StatusHub> _hub;

    public StatusBroadcaster(StatusService status, JobCoordinator jobs, IHubContext<StatusHub> hub)
    {
        _status = status;
        _jobs = jobs;
        _hub = hub;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            var snapshot = await _status.GetAsync(stoppingToken);
            _jobs.ObserveCluster(snapshot.QueueDepth, snapshot.RunningWorkers);
            await _hub.Clients.All.SendAsync("status", snapshot, stoppingToken);
            await Task.Delay(TimeSpan.FromSeconds(1), stoppingToken);
        }
    }
}
