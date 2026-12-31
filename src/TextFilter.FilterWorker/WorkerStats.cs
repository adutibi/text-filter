namespace TextFilter.FilterWorker;

internal sealed class WorkerStats
{
    private int _processed;
    private int _failed;

    public int Processed => _processed;

    public int Failed => _failed;

    public void RecordSuccess() => Interlocked.Increment(ref _processed);

    public void RecordFailure() => Interlocked.Increment(ref _failed);
}
