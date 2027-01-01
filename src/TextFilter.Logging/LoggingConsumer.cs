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

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        _bus.Consume<ServiceEvent>(RabbitTopology.LoggingQueue, HandleEvent);
        await Task.Delay(Timeout.Infinite, stoppingToken);
    }

    private Task HandleEvent(ServiceEvent serviceEvent)
    {
        _store.Apply(serviceEvent);
        return Task.CompletedTask;
    }
}
