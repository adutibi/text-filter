using TextFilter.Contracts;
using TextFilter.Core.Rules;
using TextFilter.Messaging;

namespace TextFilter.FilterWorker;

internal sealed class ChunkConsumer : BackgroundService
{
    private readonly RabbitBus _bus;
    private readonly EventPublisher _events;
    private readonly WorkerStats _stats;
    private readonly string _workerId;
    private readonly ILogger<ChunkConsumer> _logger;

    public ChunkConsumer(
        RabbitBus bus,
        EventPublisher events,
        WorkerStats stats,
        IConfiguration configuration,
        ILogger<ChunkConsumer> logger)
    {
        _bus = bus;
        _events = events;
        _stats = stats;
        _workerId = ReadWorkerId(configuration);
        _logger = logger;
    }

    protected override Task ExecuteAsync(CancellationToken stoppingToken)
    {
        _bus.Consume<ChunkJob>(RabbitTopology.ChunkQueue, ProcessJob);
        _events.Info($"Filter worker {_workerId} started.");
        return WaitForStop(stoppingToken);
    }

    private async Task ProcessJob(ChunkJob job)
    {
        try
        {
            var output = RuleEngine.Apply(job.Text, RuleMapper.ToRules(job.Rules));
            PublishSuccess(job, output);
            _stats.RecordSuccess();
            _events.Info($"Processed chunk {job.ChunkIndex} for job {job.JobId}.", job.JobId);
        }
        catch (Exception exception)
        {
            _stats.RecordFailure();
            _logger.LogError(exception, "Failed to process chunk {ChunkIndex}", job.ChunkIndex);
            _events.Error(exception.Message, job.JobId);
            PublishFailure(job, exception.Message);
        }

        _events.Heartbeat(_stats.Processed, _stats.Failed);
        await Task.CompletedTask;
    }

    private void PublishSuccess(ChunkJob job, string output) =>
        PublishResult(job, succeeded: true, output, error: null);

    private void PublishFailure(ChunkJob job, string error) =>
        PublishResult(job, succeeded: false, output: string.Empty, error);

    private void PublishResult(ChunkJob job, bool succeeded, string output, string? error)
    {
        var result = new ChunkResult
        {
            JobId = job.JobId,
            ChunkIndex = job.ChunkIndex,
            WorkerId = _workerId,
            Succeeded = succeeded,
            Output = output,
            Error = error
        };

        _bus.Publish(RabbitTopology.ResultExchange, RabbitTopology.ResultRoutingKey, result);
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

    private static string ReadWorkerId(IConfiguration configuration) =>
        configuration["WORKER_ID"]
        ?? Environment.GetEnvironmentVariable("HOSTNAME")
        ?? Guid.NewGuid().ToString("N");
}
