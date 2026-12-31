using TextFilter.Orchestrator;

namespace TextFilter.Orchestrator.Tests;

public class WorkerScaleMathTests
{
    [Fact]
    public void EmptyQueueKeepsTheMinimum()
    {
        var options = Options(maxWorkers: 8);

        Assert.Equal(1, WorkerScaleMath.DesiredCount(0, 4, options));
    }

    [Fact]
    public void LargeQueueStopsAtTheConfiguredMaximum()
    {
        var options = Options(maxWorkers: 8);

        Assert.Equal(8, WorkerScaleMath.DesiredForChunks(2048, options));
    }

    [Fact]
    public void ScaleUpDoesNotDropBelowTheRunningCount()
    {
        var options = Options(maxWorkers: 8);

        Assert.Equal(6, WorkerScaleMath.DesiredCount(4, 6, options));
    }

    private static ScalerOptions Options(int maxWorkers) =>
        new()
        {
            MinWorkers = 1,
            MaxWorkers = maxWorkers,
            ChunksPerWorker = 2
        };
}
