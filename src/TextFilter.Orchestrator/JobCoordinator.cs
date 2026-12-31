using System.Collections.Concurrent;
using TextFilter.Contracts;
using TextFilter.Messaging;

namespace TextFilter.Orchestrator;

internal sealed class JobCoordinator
{
    private readonly ConcurrentDictionary<string, JobRecord> _jobs = new();
    private readonly RabbitBus _bus;
    private readonly RuleStore _rules;
    private readonly EventPublisher _events;
    private readonly DockerWorkerScaler _scaler;
    private readonly string _jobsRoot;
    private readonly int _chunkSize;
    private readonly int _maxChunks;

    public JobCoordinator(
        RabbitBus bus,
        RuleStore rules,
        EventPublisher events,
        DockerWorkerScaler scaler,
        IConfiguration configuration)
    {
        _bus = bus;
        _rules = rules;
        _events = events;
        _scaler = scaler;
        _jobsRoot = JobsRoot(configuration);
        _chunkSize = ReadPositive(configuration["CHUNK_SIZE_CHARS"], 65536);
        _maxChunks = ReadPositive(configuration["MAX_CHUNKS"], 2048);
        Directory.CreateDirectory(_jobsRoot);
    }

    public JobRecord CreateQueued()
    {
        var job = NewJob();
        Directory.CreateDirectory(job.Directory);
        Directory.CreateDirectory(job.ResultsDirectory);
        _jobs[job.JobId] = job;
        return job;
    }

    public static async Task SaveUploadAsync(JobRecord job, IFormFile file)
    {
        await UploadReader.SaveAsync(file, job.InputPath);
        JobStats.CaptureInput(job);
    }

    public void ObserveCluster(int queueDepth, int workers)
    {
        foreach (var job in _jobs.Values)
        {
            lock (job.Gate)
            {
                JobStats.Observe(job, queueDepth, workers);
            }
        }
    }

    public void Begin(JobRecord job) =>
        _ = Task.Run(() => RunAsync(job));

    public static JobStatusDto ToStatus(JobRecord job) => ToDto(job);

    public JobStatusDto? Get(string jobId) =>
        _jobs.TryGetValue(jobId, out var job) ? ToDto(job) : null;

    public string? OutputPath(string jobId) =>
        _jobs.TryGetValue(jobId, out var job) && JobFiles.OutputReady(job) ? job.OutputPath : null;

    public void Apply(ChunkResult result)
    {
        if (!_jobs.TryGetValue(result.JobId, out var job))
        {
            return;
        }

        var finished = false;
        lock (job.Gate)
        {
            ApplyLocked(job, result);
            finished = MarkFinished(job);
        }

        if (finished)
        {
            JobStats.Finish(job);
        }
    }

    private async Task RunAsync(JobRecord job)
    {
        try
        {
            await PrepareAndPublish(job);
        }
        catch (Exception exception)
        {
            Fail(job, exception.Message);
            MarkFinished(job);
            JobStats.Finish(job);
            _events.Error(exception.Message, job.JobId);
        }
    }

    private async Task PrepareAndPublish(JobRecord job)
    {
        var chunkSize = ChooseChunkSize(job.InputPath);
        var count = FileChunkSplitter.WriteChunks(job.InputPath, job.ChunksDirectory, chunkSize);
        PrepareChunks(job, count);
        SetRunning(job);
        await _scaler.EnsureCapacityAsync(count, CancellationToken.None);
        PublishChunks(job);
        ObservePublished(job);
        DeleteChunks(job);
        _events.Info($"Started job {job.JobId} with {job.ChunkCount} chunks.", job.JobId);
    }

    private void PublishChunks(JobRecord job)
    {
        var rules = RuleMapper.ToDtos(_rules.Get());
        for (var index = 0; index < job.ChunkCount; index++)
        {
            PublishChunk(job, index, rules);
        }
    }

    private void PublishChunk(JobRecord job, int index, List<FilterRuleDto> rules)
    {
        var message = new ChunkJob
        {
            JobId = job.JobId,
            ChunkIndex = index,
            ChunkCount = job.ChunkCount,
            Text = File.ReadAllText(FileChunkSplitter.ChunkPath(job.ChunksDirectory, index)),
            Rules = rules
        };
        _bus.Publish(RabbitTopology.WorkExchange, RabbitTopology.ChunkRoutingKey, message);
        ObservePublished(job);
    }

    private static void ApplyLocked(JobRecord job, ChunkResult result)
    {
        if (!CanApply(job, result))
        {
            return;
        }

        if (!result.Succeeded)
        {
            Fail(job, result.Error ?? "A filter worker failed.");
            return;
        }

        StoreSuccess(job, result);
    }

    private static void StoreSuccess(JobRecord job, ChunkResult result)
    {
        JobFiles.WriteResult(job, result.ChunkIndex, result.Output);
        job.Completed[result.ChunkIndex] = true;
        if (job.CompletedChunks != job.ChunkCount)
        {
            return;
        }

        JobFiles.Join(job);
        job.State = "completed";
    }

    private static bool CanApply(JobRecord job, ChunkResult result) =>
        result.ChunkIndex >= 0
        && result.ChunkIndex < job.ChunkCount
        && job.State != "failed";

    private int ChooseChunkSize(string path)
    {
        var length = new FileInfo(path).Length;
        if (length <= 0)
        {
            return _chunkSize;
        }

        var fitted = (int)Math.Min(int.MaxValue, Math.Max(1, (length + _maxChunks - 1) / _maxChunks));
        return Math.Max(_chunkSize, fitted);
    }

    private JobRecord NewJob()
    {
        var jobId = Guid.NewGuid().ToString("N");
        return new JobRecord
        {
            JobId = jobId,
            Directory = Path.Combine(_jobsRoot, jobId)
        };
    }

    private static void PrepareChunks(JobRecord job, int count)
    {
        job.ChunkCount = count;
        job.Completed = new bool[count];
    }

    private static void SetRunning(JobRecord job)
    {
        lock (job.Gate)
        {
            if (job.State == "queued")
            {
                job.State = "running";
                job.StartedAt ??= DateTimeOffset.UtcNow;
            }
        }
    }

    private static void Fail(JobRecord job, string error)
    {
        job.State = "failed";
        job.Error = error;
    }

    private static bool MarkFinished(JobRecord job)
    {
        if (job.StatsReady || job.State is not ("completed" or "failed"))
        {
            return false;
        }

        job.StatsReady = true;
        return true;
    }

    private void ObservePublished(JobRecord job)
    {
        var depth = (int)_bus.QueueDepth(RabbitTopology.ChunkQueue);
        lock (job.Gate)
        {
            JobStats.Observe(job, depth, Math.Max(job.PeakWorkers, 1));
        }
    }

    private static void DeleteChunks(JobRecord job)
    {
        if (Directory.Exists(job.ChunksDirectory))
        {
            Directory.Delete(job.ChunksDirectory, recursive: true);
        }
    }

    private static JobStatusDto ToDto(JobRecord job) =>
        new()
        {
            JobId = job.JobId,
            State = job.State,
            ChunkCount = job.ChunkCount,
            CompletedChunks = job.CompletedChunks,
            Output = JobFiles.ReadPreview(job),
            OutputReady = JobFiles.OutputReady(job),
            Error = job.Error,
            Stats = JobStats.ToDto(job)
        };

    private static string JobsRoot(IConfiguration configuration)
    {
        var dataPath = configuration["DATA_PATH"] ?? Path.Combine(AppContext.BaseDirectory, "data");
        return Path.Combine(dataPath, "jobs");
    }

    private static int ReadPositive(string? raw, int fallback) =>
        int.TryParse(raw, out var size) && size > 0 ? size : fallback;
}
