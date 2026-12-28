import { Component } from '@angular/core';
import { CommonModule } from '@angular/common';
import { Router, RouterLink, RouterLinkActive, RouterOutlet } from '@angular/router';
import { AuthService } from './core/auth.service';

@Component({
  selector: 'app-root',
  standalone: true,
  imports: [CommonModule, RouterOutlet, RouterLink, RouterLinkActive],
  template: `
    <header *ngIf="auth.user$ | async as user">
      <a class="brand" routerLink="/dashboard">⚒️ TaskForge</a>
      <nav>
        <a routerLink="/dashboard" routerLinkActive="active">Dashboard</a>
        <a routerLink="/projects" routerLinkActive="active">Projects</a>
      </nav>
      <span class="muted">{{ user.fullName }}</span>
      <button class="ghost" (click)="logout()">Sign out</button>
    </header>
    <router-outlet></router-outlet>
  `,
  styles: [`
    header{display:flex;align-items:center;gap:1.4rem;padding:.9rem 1.5rem;
      border-bottom:1px solid var(--violet-deep);background:rgba(7,11,31,.75);
      position:sticky;top:0;backdrop-filter:blur(8px);z-index:10}
    .brand{font-weight:800;font-size:1.2rem;color:var(--text)}
    nav{display:flex;gap:1rem;margin-right:auto} nav a{color:var(--muted)}
    nav a.active{color:var(--sky);font-weight:700}
  `]
})
export class AppComponent {
  constructor(public auth: AuthService, private router: Router) {}

  logout(): void {
    this.auth.logout();
    this.router.navigate(['/login']);
  }
}
