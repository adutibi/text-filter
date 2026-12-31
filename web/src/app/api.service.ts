import { Injectable } from '@angular/core';
import { HttpClient, HttpEvent } from '@angular/common/http';
import { Observable } from 'rxjs';
import { ClusterStatus, FilterRule, JobStatus, LoggingStats } from './models';

@Injectable({ providedIn: 'root' })
export class ApiService {
  constructor(private readonly http: HttpClient) {}

  getStatus(): Observable<ClusterStatus> {
    return this.http.get<ClusterStatus>('/api/status');
  }

  getRules(): Observable<FilterRule[]> {
    return this.http.get<FilterRule[]>('/api/rules');
  }

  saveRules(rules: FilterRule[]): Observable<FilterRule[]> {
    return this.http.put<FilterRule[]>('/api/rules', rules);
  }

  upload(file: File): Observable<HttpEvent<JobStatus>> {
    const body = new FormData();
    body.append('file', file);
    return this.http.post<JobStatus>('/api/jobs', body, {
      reportProgress: true,
      observe: 'events'
    });
  }

  getJob(jobId: string): Observable<JobStatus> {
    return this.http.get<JobStatus>(`/api/jobs/${jobId}`);
  }

  getLogs(): Observable<LoggingStats> {
    return this.http.get<LoggingStats>('/logs/api/stats');
  }
}
