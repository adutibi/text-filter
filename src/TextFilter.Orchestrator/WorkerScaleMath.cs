namespace TextFilter.Orchestrator;

internal static class WorkerScaleMath
{
    public static int DesiredCount(uint queueDepth, int running, ScalerOptions options)
    {
        if (queueDepth == 0)
        {
            return options.MinWorkers;
        }

        return Math.Max(running, DesiredForChunks((int)queueDepth, options));
    }

    public static int DesiredForChunks(int chunkCount, ScalerOptions options)
    {
        var workers = (int)Math.Ceiling(chunkCount / (double)options.ChunksPerWorker);
        var atLeastMin = Math.Max(workers, options.MinWorkers);
        return Math.Clamp(atLeastMin, options.MinWorkers, options.MaxWorkers);
    }
}
