using TextFilter.Contracts;
using TextFilter.Messaging;

namespace TextFilter.Orchestrator;

internal sealed class ResultConsumer : BackgroundService
{
    private readonly RabbitBus _bus;
    private readonly JobCoordinator _jobs;

    public ResultConsumer(RabbitBus bus, JobCoordinator jobs)
    {
        _bus = bus;
        _jobs = jobs;
    }

    protected override Task ExecuteAsync(CancellationToken stoppingToken)
    {
        _bus.Consume<ChunkResult>(RabbitTopology.ResultQueue, HandleResult);
        return WaitForStop(stoppingToken);
    }

    private Task HandleResult(ChunkResult result)
    {
        _jobs.Apply(result);
        return Task.CompletedTask;
    }

    private static async Task WaitForStop(CancellationToken stoppingToken)
    {
        try
        {
            await Task.Delay(Timeout.Infinite, stoppingToken);
        }
        catch (OperationCanceledException)
        {
        }
    }
}
