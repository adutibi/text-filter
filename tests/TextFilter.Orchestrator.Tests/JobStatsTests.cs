using TextFilter.Orchestrator;

namespace TextFilter.Orchestrator.Tests;

public class JobStatsTests
{
    [Fact]
    public void ObserveTracksPeakQueueAndWorkers()
    {
        var job = new JobRecord { State = "running", PeakWorkers = 1 };

        JobStats.Observe(job, 12, 3);
        JobStats.Observe(job, 7, 8);

        Assert.Equal(12, job.MaxQueueDepth);
        Assert.Equal(8, job.PeakWorkers);
    }

    [Fact]
    public void FinishCountsTokensAndTimePerToken()
    {
        using var folder = new TempFolder();
        var job = CompletedJob(folder, "clean what the sky", "sky");

        JobStats.Finish(job);
        var stats = JobStats.ToDto(job);

        Assert.NotNull(stats);
        Assert.Equal(4, stats.InputTokens);
        Assert.Equal(1, stats.OutputTokens);
        Assert.True(stats.ProcessingMs >= 0);
        Assert.Equal(stats.ProcessingMs / 4d, stats.TimePerTokenMs);
    }

    private static JobRecord CompletedJob(TempFolder folder, string input, string output)
    {
        var job = new JobRecord
        {
            JobId = "job",
            State = "completed",
            Directory = folder.Path,
            StartedAt = DateTimeOffset.UtcNow.AddSeconds(-2),
            ChunkCount = 2,
            PeakWorkers = 4,
            MaxQueueDepth = 20
        };
        File.WriteAllText(job.InputPath, input);
        File.WriteAllText(job.OutputPath, output);
        JobStats.CaptureInput(job);
        return job;
    }
}
