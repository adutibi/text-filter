import { Injectable, signal } from '@angular/core';
import * as signalR from '@microsoft/signalr';
import { ClusterStatus } from './models';
import { ApiService } from './api.service';

@Injectable({ providedIn: 'root' })
export class StatusService {
  readonly status = signal<ClusterStatus | null>(null);
  private connection?: signalR.HubConnection;
  private started = false;

  constructor(private readonly api: ApiService) {}

  start(): void {
    if (this.started) {
      return;
    }

    this.started = true;
    this.api.getStatus().subscribe({
      next: (status) => this.status.set(status),
      error: () => undefined
    });

    this.connection = new signalR.HubConnectionBuilder()
      .withUrl('/hubs/status')
      .withAutomaticReconnect()
      .build();

    this.connection.on('status', (status: ClusterStatus) => this.status.set(status));
    this.connection.start().catch(() => this.poll());
  }

  private poll(): void {
    setInterval(() => {
      this.api.getStatus().subscribe({
        next: (status) => this.status.set(status),
        error: () => undefined
      });
    }, 1500);
  }
}
