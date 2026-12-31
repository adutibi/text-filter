import { JobStats, JobStatus } from './models';
import { formatBytes } from './job-progress';

export interface StatsRow {
  label: string;
  value: string;
}

export function statsRows(job: JobStatus, uploadMs: number): StatsRow[] {
  const stats = job.stats;
  if (!stats) {
    return [{ label: 'Status', value: job.state }];
  }

  return [
    { label: 'Status', value: job.state },
    { label: 'Total time', value: formatDuration(uploadMs + stats.processingMs) },
    { label: 'Upload time', value: formatDuration(uploadMs) },
    { label: 'Processing time', value: formatDuration(stats.processingMs) },
    { label: 'Time per token', value: formatTokenTime(stats.timePerTokenMs) },
    { label: 'Maximum queue depth', value: String(stats.maxQueueDepth) },
    { label: 'Peak workers', value: String(stats.peakWorkers) },
    { label: 'Chunks', value: `${job.completedChunks} / ${stats.chunkCount || job.chunkCount}` },
    { label: 'Input tokens', value: formatCount(stats.inputTokens) },
    { label: 'Output tokens', value: formatCount(stats.outputTokens) },
    { label: 'Input size', value: formatBytes(stats.inputBytes) },
    { label: 'Output size', value: formatBytes(stats.outputBytes) }
  ];
}

export function formatDuration(ms: number): string {
  if (ms < 1000) {
    return `${Math.round(ms)} ms`;
  }

  const seconds = ms / 1000;
  if (seconds < 60) {
    return `${seconds.toFixed(2)} s`;
  }

  const minutes = Math.floor(seconds / 60);
  return `${minutes} min ${(seconds % 60).toFixed(1)} s`;
}

export function formatTokenTime(ms: number): string {
  if (ms <= 0) {
    return '—';
  }

  if (ms < 1) {
    return `${(ms * 1000).toFixed(1)} µs`;
  }

  return `${ms.toFixed(3)} ms`;
}

export function formatCount(value: number): string {
  return new Intl.NumberFormat('en-US').format(value);
}

export function hasStats(stats: JobStats | null | undefined): boolean {
  return !!stats;
}
