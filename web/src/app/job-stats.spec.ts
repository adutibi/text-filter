import { formatDuration, formatTokenTime, statsRows } from './job-stats';
import { JobStatus } from './models';

describe('job stats', () => {
  it('builds popup rows from a finished job', () => {
    const job: JobStatus = {
      jobId: 'abc',
      state: 'completed',
      chunkCount: 4,
      completedChunks: 4,
      stats: {
        processingMs: 2000,
        inputBytes: 2048,
        outputBytes: 512,
        inputTokens: 100,
        outputTokens: 40,
        timePerTokenMs: 20,
        maxQueueDepth: 18,
        peakWorkers: 8,
        chunkCount: 4
      }
    };

    const rows = statsRows(job, 500);
    const labels = rows.map((row) => row.label);

    expect(labels).toContain('Maximum queue depth');
    expect(labels).toContain('Time per token');
    expect(rows.find((row) => row.label === 'Total time')?.value).toBe('2.50 s');
    expect(rows.find((row) => row.label === 'Peak workers')?.value).toBe('8');
  });

  it('formats short and long durations', () => {
    expect(formatDuration(250)).toBe('250 ms');
    expect(formatDuration(1500)).toBe('1.50 s');
    expect(formatTokenTime(0.25)).toBe('250.0 µs');
  });
});
