import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { RouterLink } from '@angular/router';
import { ApiService } from '../core/api.service';
import { Project } from '../core/models';

@Component({
  selector: 'app-projects',
  standalone: true,
  imports: [CommonModule, FormsModule, RouterLink],
  template: `
    <main class="page">
      <h1>Projects</h1>
      <p class="error" *ngIf="error">{{ error }}</p>

      <form class="card create" (ngSubmit)="create()">
        <h2>New project</h2>
        <label>Name</label>
        <input [(ngModel)]="name" name="name" required placeholder="e.g. Mobile app launch">
        <label>Description</label>
        <textarea [(ngModel)]="description" name="description" rows="2"></textarea>
        <label>Colour</label>
        <input type="color" [(ngModel)]="color" name="color" class="color">
        <button type="submit" [disabled]="!name.trim()">Create project</button>
      </form>

      <section class="grid">
        <article class="card" *ngFor="let project of projects">
          <h2><span class="dot" [style.background]="project.color"></span>{{ project.name }}</h2>
          <p class="muted">{{ project.description || 'No description yet.' }}</p>
          <div class="bar"><div [style.width.%]="project.completionPercent"></div></div>
          <p class="muted">{{ project.doneTasks }}/{{ project.totalTasks }} tasks done
             · {{ project.completionPercent }}%</p>
          <div class="actions">
            <a class="btn" [routerLink]="['/projects', project.id, 'board']">Open board</a>
            <button class="ghost" (click)="remove(project)">Delete</button>
          </div>
        </article>
      </section>
      <p class="muted" *ngIf="!projects.length && !error">No projects yet — create your first one above.</p>
    </main>
  `,
  styles: [`
    .page{max-width:1100px;margin:0 auto;padding:1.5rem;display:grid;gap:1.2rem}
    .grid{display:grid;grid-template-columns:repeat(auto-fit,minmax(300px,1fr));gap:1rem}
    .dot{display:inline-block;width:14px;height:14px;border-radius:50%;margin-right:.5rem}
    .bar{height:12px;border-radius:6px;background:var(--panel);overflow:hidden}
    .bar>div{height:100%;background:linear-gradient(90deg,var(--cyan),var(--violet))}
    .actions{display:flex;gap:.7rem;margin-top:1rem} .color{width:70px;padding:.2rem;height:44px}
  `]
})
export class ProjectsComponent implements OnInit {
  projects: Project[] = [];
  name = ''; description = ''; color = '#818cf8';
  error = '';

  constructor(private api: ApiService) {}

  ngOnInit(): void { this.load(); }

  load(): void {
    this.api.getProjects().subscribe({
      next: p => (this.projects = p),
      error: () => (this.error = 'Could not load projects.')
    });
  }

  create(): void {
    this.api.createProject(this.name.trim(), this.description.trim(), this.color).subscribe({
      next: () => { this.name = ''; this.description = ''; this.load(); },
      error: () => (this.error = 'Could not create the project.')
    });
  }

  remove(project: Project): void {
    if (!confirm(`Delete "${project.name}" and all its tasks?`)) return;
    this.api.deleteProject(project.id).subscribe({ next: () => this.load() });
  }
}
