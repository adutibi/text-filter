export interface FilterCondition {
  field: string;
  operator: string;
  value: string;
}

export interface FilterRule {
  id: string;
  name: string;
  type: string;
  enabled: boolean;
  action: string;
  match: string;
  formula: string;
  conditions: FilterCondition[];
  parameters: Record<string, string>;
}

export interface RulePreview {
  output: string;
}

export interface WorkerStatus {
  workerId: string;
  containerId: string;
  state: string;
  processed: number;
  failed: number;
  lastSeen?: string | null;
}

export interface ServiceFailure {
  service: string;
  instanceId: string;
  failures: number;
  lastError?: string | null;
  lastFailure?: string | null;
}

export interface ClusterStatus {
  runningWorkers: number;
  queueDepth: number;
  totalProcessed: number;
  totalFailed: number;
  workers: WorkerStatus[];
  services: ServiceFailure[];
}

export interface JobStats {
  startedAt?: string | null;
  completedAt?: string | null;
  processingMs: number;
  inputBytes: number;
  outputBytes: number;
  inputTokens: number;
  outputTokens: number;
  timePerTokenMs: number;
  maxQueueDepth: number;
  peakWorkers: number;
  chunkCount: number;
}

export interface JobStatus {
  jobId: string;
  state: string;
  chunkCount: number;
  completedChunks: number;
  output?: string | null;
  outputReady?: boolean;
  error?: string | null;
  stats?: JobStats | null;
}

export interface LoggingStats {
  totalProcessed: number;
  totalFailed: number;
  workers: WorkerStatus[];
  services: ServiceFailure[];
  recentErrors: { service: string; message: string; timestamp: string }[];
}
