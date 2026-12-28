namespace TextFilter.Core.Processing;

public sealed class ProcessingOptions
{
    public int ChunkSizeChars { get; init; } = 64 * 1024;

    public long LargeFileThresholdBytes { get; init; } = 1 * 1024 * 1024;

    public bool UseParallel { get; init; } = true;

    public int MaxDegreeOfParallelism { get; init; } = Math.Max(1, Environment.ProcessorCount);
}
