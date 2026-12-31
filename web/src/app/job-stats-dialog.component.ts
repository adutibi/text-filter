import { Component, EventEmitter, Input, Output } from '@angular/core';
import { CommonModule } from '@angular/common';
import { JobStatus } from './models';
import { statsRows } from './job-stats';

@Component({
  selector: 'app-job-stats-dialog',
  standalone: true,
  imports: [CommonModule],
  templateUrl: './job-stats-dialog.component.html',
  styleUrl: './job-stats-dialog.component.css'
})
export class JobStatsDialogComponent {
  @Input({ required: true }) job!: JobStatus;
  @Input() uploadMs = 0;
  @Output() closed = new EventEmitter<void>();

  rows() {
    return statsRows(this.job, this.uploadMs);
  }
}
