import { Component, Input } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ProgressView } from './job-progress';

@Component({
  selector: 'app-job-progress',
  standalone: true,
  imports: [CommonModule],
  templateUrl: './job-progress.component.html',
  styleUrl: './job-progress.component.css'
})
export class JobProgressComponent {
  @Input({ required: true }) progress!: ProgressView;
}
