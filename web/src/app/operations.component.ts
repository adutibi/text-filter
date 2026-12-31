import { Component, computed, inject } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { HttpEvent, HttpEventType } from '@angular/common/http';
import { ApiService } from './api.service';
import { StatusService } from './status.service';
import { ClusterStatus, JobStatus, WorkerStatus } from './models';
import { JobProgressComponent } from './job-progress.component';
import { JobStatsDialogComponent } from './job-stats-dialog.component';
import { processProgress, ProgressView, uploadProgress } from './job-progress';

interface HexCell {
  id: string;
  title: string;
  score: string;
  state: string;
  leftLabel: string;
  leftValue: string;
  rightLabel: string;
  rightValue: string;
  tone: 'healthy' | 'failed';
}

@Component({
  selector: 'app-operations',
  standalone: true,
  imports: [CommonModule, FormsModule, JobProgressComponent, JobStatsDialogComponent],
  templateUrl: './operations.component.html',
  styleUrl: './operations.component.css'
})
export class OperationsComponent {
  private readonly api = inject(ApiService);
  readonly live = inject(StatusService);
  selectedFile: File | null = null;
  job: JobStatus | null = null;
  error = '';
  busy = false;
  progress: ProgressView | null = null;
  showStats = false;
  uploadMs = 0;
  private uploadStartedAt = 0;

  readonly hexRows = computed(() => this.buildRows(this.live.status()));
  readonly healthyCount = computed(() => this.countHealthy(this.live.status()));
  readonly totalCount = computed(() => this.buildCells(this.live.status()).length);

  onFile(event: Event): void {
    const input = event.target as HTMLInputElement;
    this.selectedFile = input.files?.[0] ?? null;
  }

  submit(): void {
    if (!this.selectedFile) {
      this.error = 'Choose a text file first.';
      return;
    }

    this.busy = true;
    this.error = '';
    this.job = null;
    this.showStats = false;
    this.uploadStartedAt = Date.now();
    this.progress = uploadProgress(0, this.selectedFile.size);
    this.api.upload(this.selectedFile).subscribe({
      next: (event) => this.handleUpload(event),
      error: (response) => {
        this.busy = false;
        this.progress = null;
        this.error = response?.error?.error || 'The file could not be submitted.';
      }
    });
  }

  closeStats(): void {
    this.showStats = false;
  }

  refresh(): void {
    this.api.getStatus().subscribe({
      next: (status) => this.live.status.set(status),
      error: () => undefined
    });
  }

  private pollJob(jobId: string): void {
    this.api.getJob(jobId).subscribe({
      next: (job) => this.handleJob(job),
      error: () => {
        this.busy = false;
        this.progress = null;
        this.error = 'The job status could not be read.';
      }
    });
  }

  private handleUpload(event: HttpEvent<JobStatus>): void {
    if (event.type === HttpEventType.UploadProgress) {
      this.progress = uploadProgress(event.loaded, event.total ?? this.selectedFile?.size);
      return;
    }

    if (event.type === HttpEventType.Response && event.body) {
      this.uploadMs = Date.now() - this.uploadStartedAt;
      this.progress = processProgress(event.body.completedChunks, event.body.chunkCount);
      this.pollJob(event.body.jobId);
    }
  }

  private handleJob(job: JobStatus): void {
    this.job = job;
    this.progress = processProgress(job.completedChunks, job.chunkCount);
    if (job.state === 'completed' || job.state === 'failed') {
      if (!job.stats?.completedAt) {
        setTimeout(() => this.pollJob(job.jobId), 300);
        return;
      }

      this.busy = false;
      this.progress = job.state === 'completed' ? processProgress(job.chunkCount, job.chunkCount) : null;
      this.error = job.error ?? '';
      this.showStats = true;
      return;
    }

    setTimeout(() => this.pollJob(job.jobId), 500);
  }

  private buildRows(status: ClusterStatus | null): HexCell[][] {
    const cells = this.buildCells(status);
    const rows: HexCell[][] = [];
    const width = 4;

    for (let index = 0; index < cells.length; index += width) {
      rows.push(cells.slice(index, index + width));
    }

    return rows;
  }

  private buildCells(status: ClusterStatus | null): HexCell[] {
    return [
      this.serviceCell('orchestrator', 'Orchestrator', status),
      this.serviceCell('logging', 'Logging', status),
      ...(status?.workers ?? []).map((worker) => this.workerCell(worker))
    ];
  }

  private workerCell(worker: WorkerStatus): HexCell {
    const failed = worker.failed > 0 || worker.state !== 'running';
    return {
      id: (worker.containerId || worker.workerId).slice(0, 8),
      title: this.shortName(worker.workerId),
      score: this.successRate(worker.processed, worker.failed),
      state: failed ? 'FAILED' : 'HEALTHY',
      leftLabel: 'OK',
      leftValue: String(worker.processed),
      rightLabel: 'FAIL',
      rightValue: String(worker.failed),
      tone: failed ? 'failed' : 'healthy'
    };
  }

  private serviceCell(id: string, title: string, status: ClusterStatus | null): HexCell {
    const failure = status?.services.find((item) => item.service === id);
    const failed = (failure?.failures ?? 0) > 0;
    return {
      id,
      title,
      score: failed ? '0%' : '100%',
      state: failed ? 'FAILED' : 'HEALTHY',
      leftLabel: 'QUEUE',
      leftValue: id === 'orchestrator' ? String(status?.queueDepth ?? 0) : '—',
      rightLabel: 'FAIL',
      rightValue: String(failure?.failures ?? 0),
      tone: failed ? 'failed' : 'healthy'
    };
  }

  private countHealthy(status: ClusterStatus | null): number {
    return this.buildCells(status).filter((cell) => cell.tone === 'healthy').length;
  }

  private shortName(workerId: string): string {
    return workerId.replace('textfilter-', '');
  }

  downloadUrl(jobId: string): string {
    return `/api/jobs/${jobId}/output`;
  }

  private successRate(processed: number, failed: number): string {
    const total = processed + failed;
    if (total === 0) {
      return '100%';
    }

    return `${Math.round((processed / total) * 1000) / 10}%`;
  }
}
