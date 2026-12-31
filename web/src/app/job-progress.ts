export type ProgressPhase = 'upload' | 'process';

export interface ProgressView {
  phase: ProgressPhase;
  label: string;
  percent: number;
  detail: string;
}

export function uploadProgress(loaded: number, total?: number): ProgressView {
  const percent = percentOf(loaded, total);
  return {
    phase: 'upload',
    label: 'Uploading file',
    percent,
    detail: total ? `${formatBytes(loaded)} of ${formatBytes(total)}` : formatBytes(loaded)
  };
}

export function processProgress(completed: number, total: number): ProgressView {
  return {
    phase: 'process',
    label: 'Filtering file',
    percent: percentOf(completed, total),
    detail: total > 0 ? `${completed} of ${total} chunks` : 'Preparing chunks'
  };
}

export function percentOf(value: number, total?: number): number {
  if (!total || total <= 0) {
    return 0;
  }

  return Math.max(0, Math.min(100, Math.round((value / total) * 100)));
}

export function formatBytes(bytes: number): string {
  if (bytes < 1024) {
    return `${bytes} B`;
  }

  if (bytes < 1024 * 1024) {
    return `${(bytes / 1024).toFixed(1)} KB`;
  }

  if (bytes < 1024 * 1024 * 1024) {
    return `${(bytes / (1024 * 1024)).toFixed(1)} MB`;
  }

  return `${(bytes / (1024 * 1024 * 1024)).toFixed(2)} GB`;
}
