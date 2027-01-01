using Docker.DotNet;
using Docker.DotNet.Models;
using TextFilter.Contracts;
using TextFilter.Messaging;

namespace TextFilter.Orchestrator;

internal sealed class DockerWorkerScaler : BackgroundService
{
    private readonly RabbitBus _bus;
    private readonly EventPublisher _events;
    private readonly ILogger<DockerWorkerScaler> _logger;
    private readonly ScalerOptions _options;
    private readonly DockerClient? _client;
    private readonly SemaphoreSlim _scaleGate = new(1, 1);
    private int _idleChecks;

    public DockerWorkerScaler(
        RabbitBus bus,
        EventPublisher events,
        IConfiguration configuration,
        ILogger<DockerWorkerScaler> logger)
    {
        _bus = bus;
        _events = events;
        _logger = logger;
        _options = ScalerOptions.From(configuration);
        _client = CreateClient(_options);
    }

    public async Task<IReadOnlyList<WorkerStatusDto>> ListWorkersAsync(CancellationToken cancellationToken)
    {
        if (_client is null)
        {
            return [];
        }

        var containers = await ListContainersAsync(cancellationToken, includeStopped: false);
        return containers.Select(ToStatus).ToList();
    }

    public async Task EnsureCapacityAsync(int chunkCount, CancellationToken cancellationToken)
    {
        if (_client is null)
        {
            return;
        }

        await _scaleGate.WaitAsync(cancellationToken);
        try
        {
            var workers = await ListContainersAsync(cancellationToken, includeStopped: true);
            await MatchDesired(workers, DesiredForChunks(chunkCount), cancellationToken);
        }
        finally
        {
            _scaleGate.Release();
        }
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        if (_client is null)
        {
            _logger.LogInformation("Docker scaling is disabled.");
            return;
        }

        while (!stoppingToken.IsCancellationRequested)
        {
            await ScaleOnce(stoppingToken);
            await Task.Delay(TimeSpan.FromMilliseconds(500), stoppingToken);
        }
    }

    public override void Dispose()
    {
        _client?.Dispose();
        _scaleGate.Dispose();
        base.Dispose();
    }

    private async Task ScaleOnce(CancellationToken cancellationToken)
    {
        try
        {
            await ScaleWorkers(cancellationToken);
        }
        catch (OperationCanceledException exception)
        {
            _logger.LogDebug(exception, "Worker scaling stopped.");
        }
        catch (Exception exception)
        {
            _logger.LogError(exception, "Worker scaling failed.");
            _events.Error($"Worker scaling failed: {exception.Message}");
        }
    }

    private async Task ScaleWorkers(CancellationToken cancellationToken)
    {
        await _scaleGate.WaitAsync(cancellationToken);
        try
        {
            await ScaleWorkersLocked(cancellationToken);
        }
        finally
        {
            _scaleGate.Release();
        }
    }

    private async Task ScaleWorkersLocked(CancellationToken cancellationToken)
    {
        var workers = await ListContainersAsync(cancellationToken, includeStopped: true);
        var running = workers.Count(container => container.State == "running");
        var desired = DesiredCount(_bus.QueueDepth(RabbitTopology.ChunkQueue), running);
        if (desired >= running)
        {
            _idleChecks = 0;
            await MatchDesired(workers, desired, cancellationToken);
            return;
        }

        await ScaleDownWhenIdle(workers, desired, cancellationToken);
    }

    private async Task ScaleDownWhenIdle(
        IList<ContainerListResponse> workers,
        int desired,
        CancellationToken cancellationToken)
    {
        _idleChecks++;
        if (_idleChecks >= 6)
        {
            await MatchDesired(workers, desired, cancellationToken);
        }
    }

    private int DesiredCount(uint queueDepth, int running)
    {
        if (queueDepth == 0)
        {
            return _options.MinWorkers;
        }

        return WorkerScaleMath.DesiredCount(queueDepth, running, _options);
    }

    private int DesiredForChunks(int chunkCount) =>
        WorkerScaleMath.DesiredForChunks(chunkCount, _options);

    private async Task MatchDesired(
        IList<ContainerListResponse> workers,
        int desired,
        CancellationToken cancellationToken)
    {
        var running = workers.Where(container => container.State == "running").ToList();
        if (running.Count < desired)
        {
            await StartWorkers(desired - running.Count, cancellationToken);
            return;
        }

        if (running.Count > desired)
        {
            await StopExtraWorkers(running, running.Count - desired, cancellationToken);
        }
    }

    private async Task StartWorkers(int count, CancellationToken cancellationToken)
    {
        for (var index = 0; index < count; index++)
        {
            await StartWorker(cancellationToken);
        }
    }

    private async Task StartWorker(CancellationToken cancellationToken)
    {
        var name = $"textfilter-filter-worker-{Guid.NewGuid():N}"[..32];
        var created = await _client!.Containers.CreateContainerAsync(CreateParameters(name), cancellationToken);
        await _client.Containers.StartContainerAsync(created.ID, new ContainerStartParameters(), cancellationToken);
        _events.Info($"Started filter worker container {name}.");
    }

    private async Task StopExtraWorkers(
        List<ContainerListResponse> running,
        int extra,
        CancellationToken cancellationToken)
    {
        var scaled = running
            .Where(IsScaledWorker)
            .Take(extra)
            .ToList();

        foreach (var container in scaled)
        {
            await StopWorker(container, cancellationToken);
        }
    }

    private async Task StopWorker(ContainerListResponse container, CancellationToken cancellationToken)
    {
        try
        {
            await RemoveWorker(container, cancellationToken);
            _events.Info($"Stopped filter worker container {container.ID[..12]}.");
        }
        catch (DockerApiException exception) when (IsAlreadyGone(exception))
        {
            _logger.LogDebug(exception, "Filter worker {ContainerId} was already stopping.", container.ID);
        }
    }

    private async Task RemoveWorker(ContainerListResponse container, CancellationToken cancellationToken)
    {
        await _client!.Containers.StopContainerAsync(
            container.ID,
            new ContainerStopParameters { WaitBeforeKillSeconds = 5 },
            cancellationToken);
        await _client.Containers.RemoveContainerAsync(
            container.ID,
            new ContainerRemoveParameters { Force = true },
            cancellationToken);
    }

    private static bool IsAlreadyGone(DockerApiException exception) =>
        exception.StatusCode is System.Net.HttpStatusCode.Conflict
            or System.Net.HttpStatusCode.NotFound;

    private CreateContainerParameters CreateParameters(string name) =>
        new()
        {
            Image = _options.Image,
            Name = name,
            Env = WorkerEnvironment(name),
            Labels = new Dictionary<string, string>
            {
                ["textfilter.role"] = "filter-worker",
                ["textfilter.scaled"] = "true"
            },
            HostConfig = new HostConfig
            {
                NetworkMode = _options.Network,
                RestartPolicy = new RestartPolicy { Name = RestartPolicyKind.No }
            }
        };

    private List<string> WorkerEnvironment(string name) =>
    [
        $"RABBITMQ_URI={_options.RabbitUri}",
        $"WORKER_ID={name}",
        "ASPNETCORE_URLS=http://+:8080"
    ];

    private async Task<IList<ContainerListResponse>> ListContainersAsync(
        CancellationToken cancellationToken,
        bool includeStopped)
    {
        var filters = new Dictionary<string, IDictionary<string, bool>>
        {
            ["label"] = new Dictionary<string, bool> { ["textfilter.role=filter-worker"] = true }
        };

        return await _client!.Containers.ListContainersAsync(
            new ContainersListParameters { All = includeStopped, Filters = filters },
            cancellationToken);
    }

    private static bool IsScaledWorker(ContainerListResponse container) =>
        container.Labels is not null
        && container.Labels.TryGetValue("textfilter.scaled", out var value)
        && value == "true";

    private static WorkerStatusDto ToStatus(ContainerListResponse container) =>
        new()
        {
            WorkerId = ReadName(container),
            ContainerId = container.ID[..Math.Min(12, container.ID.Length)],
            State = container.State
        };

    private static string ReadName(ContainerListResponse container)
    {
        var name = container.Names?.FirstOrDefault()?.Trim('/');
        return string.IsNullOrWhiteSpace(name) ? container.ID[..12] : name;
    }

    private static DockerClient? CreateClient(ScalerOptions options)
    {
        if (!options.Enabled)
        {
            return null;
        }

        return new DockerClientConfiguration(new Uri(options.Endpoint)).CreateClient();
    }
}
