import { Injectable } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment';
import {
  TaskItem,
  CreateTaskRequest,
  UpdateTaskRequest,
  UpdateTaskStatusRequest,
  Dashboard,
} from '../../models/task.models';
import { PagedResponse } from '../../models/project.models';

@Injectable({ providedIn: 'root' })
export class TaskService {
  private apiUrl = `${environment.apiUrl}/tasks`;

  constructor(private http: HttpClient) {}

  /** Dashboard con metricas agregadas */
  getDashboard(): Observable<Dashboard> {
    return this.http.get<Dashboard>(`${this.apiUrl}/dashboard`);
  }

  /** Tareas paginadas con filtros opcionales */
  getAll(
    page = 1,
    pageSize = 10,
    status?: string,
    priority?: string
  ): Observable<PagedResponse<TaskItem>> {
    let params = new HttpParams()
      .set('page', page.toString())
      .set('pageSize', pageSize.toString());

    if (status) params = params.set('status', status);
    if (priority) params = params.set('priority', priority);

    return this.http.get<PagedResponse<TaskItem>>(this.apiUrl, { params });
  }

  /** Tareas por proyecto */
  getByProject(
    projectId: string,
    page = 1,
    pageSize = 10
  ): Observable<PagedResponse<TaskItem>> {
    const params = new HttpParams()
      .set('page', page.toString())
      .set('pageSize', pageSize.toString());

    return this.http.get<PagedResponse<TaskItem>>(
      `${this.apiUrl}/project/${projectId}`,
      { params }
    );
  }

  getById(id: string): Observable<TaskItem> {
    return this.http.get<TaskItem>(`${this.apiUrl}/${id}`);
  }

  create(dto: CreateTaskRequest): Observable<TaskItem> {
    return this.http.post<TaskItem>(this.apiUrl, dto);
  }

  update(id: string, dto: UpdateTaskRequest): Observable<TaskItem> {
    return this.http.put<TaskItem>(`${this.apiUrl}/${id}`, dto);
  }

  updateStatus(id: string, dto: UpdateTaskStatusRequest): Observable<TaskItem> {
    return this.http.patch<TaskItem>(`${this.apiUrl}/${id}/status`, dto);
  }

  delete(id: string): Observable<void> {
    return this.http.delete<void>(`${this.apiUrl}/${id}`);
  }
}
