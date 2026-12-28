import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterLink } from '@angular/router';
import { ApiService } from '../core/api.service';
import { Dashboard } from '../core/models';

@Component({
  selector: 'app-dashboard',
  standalone: true,
  imports: [CommonModule, RouterLink],
  template: `
    <main class="page">
      <h1>Dashboard</h1>
      <p class="error" *ngIf="error">{{ error }}</p>
      <ng-container *ngIf="data">
        <section class="stats">
          <div class="card"><strong>{{ data.totalProjects }}</strong><span>Projects</span></div>
          <div class="card"><strong>{{ data.totalTasks }}</strong><span>Tasks</span></div>
          <div class="card"><strong>{{ data.doneTasks }}</strong><span>Done</span></div>
          <div class="card"><strong class="overdue">{{ data.overdueTasks }}</strong><span>Overdue</span></div>
          <div class="card"><strong>{{ data.completionPercent }}%</strong><span>Complete</span></div>
        </section>

        <section class="card">
          <h2>Tasks by status</h2>
          <div class="bar-row" *ngFor="let entry of statusEntries">
            <span>{{ entry[0] }}</span>
            <div class="bar"><div [style.width.%]="barWidth(entry[1])"></div></div>
            <span>{{ entry[1] }}</span>
          </div>
        </section>

        <section class="card">
          <h2>Upcoming deadlines</h2>
          <p class="muted" *ngIf="!data.upcomingTasks.length">Nothing due soon. 🎉</p>
          <ul>
            <li *ngFor="let task of data.upcomingTasks">
              <span [class.overdue]="task.isOverdue">{{ task.title }}</span>
              <span class="muted"> · {{ task.priority }} · due {{ task.dueDateUtc | date:'mediumDate' }}</span>
            </li>
          </ul>
          <a class="btn" routerLink="/projects">Open projects →</a>
        </section>
      </ng-container>
    </main>
  `,
  styles: [`
    .page{max-width:1100px;margin:0 auto;padding:1.5rem;display:grid;gap:1.2rem}
    .stats{display:grid;grid-template-columns:repeat(auto-fit,minmax(150px,1fr));gap:1rem}
    .stats strong{display:block;font-size:2.2rem;color:var(--sky)}
    .stats span{color:var(--muted)} .overdue{color:var(--danger)!important}
    .bar-row{display:grid;grid-template-columns:110px 1fr 40px;align-items:center;gap:1rem;margin:.5rem 0}
    .bar{height:14px;border-radius:7px;background:var(--panel);overflow:hidden}
    .bar>div{height:100%;background:linear-gradient(90deg,var(--cyan),var(--violet))}
    ul{padding-left:1.1rem} li{margin:.4rem 0}
  `]
})
export class DashboardComponent implements OnInit {
  data: Dashboard | null = null;
  error = '';

  constructor(private api: ApiService) {}

  ngOnInit(): void {
    this.api.getDashboard().subscribe({
      next: d => (this.data = d),
      error: () => (this.error = 'Could not load the dashboard. Is the API running on port 5080?')
    });
  }

  get statusEntries(): [string, number][] {
    return this.data ? Object.entries(this.data.tasksByStatus) : [];
  }

  barWidth(count: number): number {
    return this.data && this.data.totalTasks
      ? Math.round((count / this.data.totalTasks) * 100) : 0;
  }
}
