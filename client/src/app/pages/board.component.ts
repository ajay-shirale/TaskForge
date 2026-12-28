import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { ActivatedRoute, RouterLink } from '@angular/router';
import { ApiService } from '../core/api.service';
import { TaskItem, TaskItemStatus, TaskPriority } from '../core/models';

@Component({
  selector: 'app-board',
  standalone: true,
  imports: [CommonModule, FormsModule, RouterLink],
  template: `
    <main class="page">
      <a routerLink="/projects">← All projects</a>
      <h1>Kanban board</h1>
      <p class="error" *ngIf="error">{{ error }}</p>

      <form class="card create" (ngSubmit)="addTask()">
        <input [(ngModel)]="newTitle" name="title" placeholder="New task title" required>
        <select [(ngModel)]="newPriority" name="priority">
          <option *ngFor="let p of priorities" [value]="p">{{ p }}</option>
        </select>
        <button type="submit" [disabled]="!newTitle.trim()">Add task</button>
      </form>

      <section class="board">
        <div class="column" *ngFor="let status of statuses">
          <h2>{{ label(status) }} <span class="muted">({{ byStatus(status).length }})</span></h2>
          <article class="card task" *ngFor="let task of byStatus(status)">
            <strong>{{ task.title }}</strong>
            <p class="muted" *ngIf="task.description">{{ task.description }}</p>
            <p>
              <span class="chip" [class]="'chip ' + task.priority.toLowerCase()">{{ task.priority }}</span>
              <span class="overdue" *ngIf="task.isOverdue"> · overdue</span>
            </p>
            <div class="moves">
              <button class="ghost" *ngIf="previous(status)" (click)="move(task, previous(status)!)">←</button>
              <button class="ghost" *ngIf="next(status)" (click)="move(task, next(status)!)">→</button>
              <button class="ghost" (click)="remove(task)">Delete</button>
            </div>
          </article>
          <p class="muted empty" *ngIf="!byStatus(status).length">No tasks</p>
        </div>
      </section>
    </main>
  `,
  styles: [`
    .page{max-width:1300px;margin:0 auto;padding:1.5rem;display:grid;gap:1.1rem}
    .create{display:flex;gap:.8rem;align-items:center}.create input{margin:0}
    .create select{width:160px;margin:0}
    .board{display:grid;grid-template-columns:repeat(auto-fit,minmax(260px,1fr));gap:1rem;align-items:start}
    .column{display:grid;gap:.8rem}.column h2{font-size:1.05rem;letter-spacing:.04em}
    .task{padding:1rem}.moves{display:flex;gap:.5rem}
    .chip{border:1px solid var(--violet);color:var(--sky);border-radius:999px;
          padding:.12rem .6rem;font-size:.8rem;font-weight:700}
    .chip.critical{border-color:var(--danger);color:var(--danger)}
    .chip.high{border-color:#fbbf24;color:#fbbf24}
    .overdue{color:var(--danger);font-weight:700}.empty{padding:.4rem}
  `]
})
export class BoardComponent implements OnInit {
  readonly statuses: TaskItemStatus[] = ['Todo', 'InProgress', 'Review', 'Done'];
  readonly priorities: TaskPriority[] = ['Low', 'Medium', 'High', 'Critical'];
  tasks: TaskItem[] = [];
  newTitle = '';
  newPriority: TaskPriority = 'Medium';
  error = '';
  private projectId = 0;

  constructor(private api: ApiService, private route: ActivatedRoute) {}

  ngOnInit(): void {
    this.projectId = Number(this.route.snapshot.paramMap.get('id'));
    this.load();
  }

  load(): void {
    this.api.getTasks(this.projectId).subscribe({
      next: page => (this.tasks = page.items),
      error: () => (this.error = 'Could not load tasks for this project.')
    });
  }

  byStatus(status: TaskItemStatus): TaskItem[] {
    return this.tasks.filter(t => t.status === status);
  }

  label(status: TaskItemStatus): string {
    return status === 'InProgress' ? 'In Progress' : status;
  }

  previous(status: TaskItemStatus): TaskItemStatus | null {
    const i = this.statuses.indexOf(status);
    return i > 0 ? this.statuses[i - 1] : null;
  }

  next(status: TaskItemStatus): TaskItemStatus | null {
    const i = this.statuses.indexOf(status);
    return i < this.statuses.length - 1 ? this.statuses[i + 1] : null;
  }

  addTask(): void {
    this.api.createTask(this.projectId, this.newTitle.trim(), '', this.newPriority).subscribe({
      next: () => { this.newTitle = ''; this.load(); },
      error: () => (this.error = 'Could not add the task.')
    });
  }

  move(task: TaskItem, status: TaskItemStatus): void {
    this.api.updateTask({ ...task, status }).subscribe({
      next: () => this.load(),
      error: () => (this.error = 'Could not move the task.')
    });
  }

  remove(task: TaskItem): void {
    if (!confirm(`Delete "${task.title}"?`)) return;
    this.api.deleteTask(task.id).subscribe({ next: () => this.load() });
  }
}
