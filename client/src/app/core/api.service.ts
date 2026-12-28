import { Injectable } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../environments/environment';
import { Dashboard, PagedResult, Project, TaskItem, TaskItemStatus, TaskPriority } from './models';

@Injectable({ providedIn: 'root' })
export class ApiService {
  private readonly base = environment.apiUrl;
  constructor(private http: HttpClient) {}

  getDashboard(): Observable<Dashboard> {
    return this.http.get<Dashboard>(`${this.base}/dashboard`);
  }

  getProjects(): Observable<Project[]> {
    return this.http.get<Project[]>(`${this.base}/projects`);
  }

  createProject(name: string, description: string, color: string): Observable<Project> {
    return this.http.post<Project>(`${this.base}/projects`, { name, description, color });
  }

  deleteProject(id: number): Observable<void> {
    return this.http.delete<void>(`${this.base}/projects/${id}`);
  }

  getTasks(projectId: number, status?: TaskItemStatus, search?: string,
           page = 1, pageSize = 50): Observable<PagedResult<TaskItem>> {
    let params = new HttpParams().set('page', page).set('pageSize', pageSize);
    if (status) params = params.set('status', status);
    if (search) params = params.set('search', search);
    return this.http.get<PagedResult<TaskItem>>(
      `${this.base}/projects/${projectId}/tasks`, { params });
  }

  createTask(projectId: number, title: string, description: string,
             priority: TaskPriority): Observable<TaskItem> {
    return this.http.post<TaskItem>(`${this.base}/projects/${projectId}/tasks`,
      { title, description, status: 'Todo', priority });
  }

  updateTask(task: TaskItem): Observable<TaskItem> {
    return this.http.put<TaskItem>(`${this.base}/tasks/${task.id}`, {
      title: task.title, description: task.description,
      status: task.status, priority: task.priority, dueDateUtc: task.dueDateUtc
    });
  }

  deleteTask(id: number): Observable<void> {
    return this.http.delete<void>(`${this.base}/tasks/${id}`);
  }
}
