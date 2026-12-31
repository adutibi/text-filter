using TextFilter.Contracts;
using TextFilter.Core.Filtering;

namespace TextFilter.Orchestrator;

internal static class JobStats
{
    public static void CaptureInput(JobRecord job)
    {
        job.InputBytes = FileSize(job.InputPath);
        job.StartedAt ??= DateTimeOffset.UtcNow;
        job.PeakWorkers = Math.Max(job.PeakWorkers, 1);
    }

    public static void Observe(JobRecord job, int queueDepth, int workers)
    {
        if (!IsActive(job))
        {
            return;
        }

        job.MaxQueueDepth = Math.Max(job.MaxQueueDepth, queueDepth);
        job.PeakWorkers = Math.Max(job.PeakWorkers, workers);
    }

    public static void Finish(JobRecord job)
    {
        job.OutputBytes = FileSize(job.OutputPath);
        job.InputTokens = CountFile(job.InputPath);
        job.OutputTokens = CountFile(job.OutputPath);
        job.CompletedAt ??= DateTimeOffset.UtcNow;
    }

    public static JobStatsDto? ToDto(JobRecord job)
    {
        if (job.StartedAt is null)
        {
            return null;
        }

        return Build(job);
    }

    private static JobStatsDto Build(JobRecord job)
    {
        var ended = job.CompletedAt ?? DateTimeOffset.UtcNow;
        var started = job.StartedAt ?? ended;
        var processingMs = Math.Max(0, (long)(ended - started).TotalMilliseconds);
        return new JobStatsDto
        {
            StartedAt = job.StartedAt,
            CompletedAt = job.CompletedAt,
            ProcessingMs = processingMs,
            InputBytes = job.InputBytes,
            OutputBytes = job.OutputBytes,
            InputTokens = job.InputTokens,
            OutputTokens = job.OutputTokens,
            TimePerTokenMs = TimePerToken(processingMs, job.InputTokens),
            MaxQueueDepth = job.MaxQueueDepth,
            PeakWorkers = job.PeakWorkers,
            ChunkCount = job.ChunkCount
        };
    }

    private static double TimePerToken(long processingMs, long tokens) =>
        tokens <= 0 ? 0 : processingMs / (double)tokens;

    private static bool IsActive(JobRecord job) =>
        job.State is "queued" or "running";

    private static long FileSize(string path) =>
        File.Exists(path) ? new FileInfo(path).Length : 0;

    private static long CountFile(string path)
    {
        if (!File.Exists(path))
        {
            return 0;
        }

        using var reader = new StreamReader(path);
        return TextTokens.Count(reader);
    }
}
