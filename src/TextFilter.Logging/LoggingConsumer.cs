using TextFilter.Contracts;
using TextFilter.Messaging;

namespace TextFilter.Logging;

internal sealed class LoggingConsumer : BackgroundService
{
    private readonly RabbitBus _bus;
    private readonly StatsStore _store;

    public LoggingConsumer(RabbitBus bus, StatsStore store)
    {
        _bus = bus;
        _store = store;
    }

    protected override Task ExecuteAsync(CancellationToken stoppingToken)
    {
        _bus.Consume<ServiceEvent>(RabbitTopology.LoggingQueue, HandleEvent);
        return WaitForStop(stoppingToken);
    }

    private Task HandleEvent(ServiceEvent serviceEvent)
    {
        _store.Apply(serviceEvent);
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
