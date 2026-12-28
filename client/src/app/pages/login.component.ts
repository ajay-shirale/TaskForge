import { Component } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { Router, RouterLink } from '@angular/router';
import { AuthService } from '../core/auth.service';

@Component({
  selector: 'app-login',
  standalone: true,
  imports: [CommonModule, FormsModule, RouterLink],
  template: `
    <main class="wrap">
      <section class="card">
        <h1>⚒️ TaskForge</h1>
        <p class="muted">Sign in to your workspace.</p>
        <form (ngSubmit)="submit()">
          <label>Email</label>
          <input type="email" [(ngModel)]="email" name="email" required autocomplete="email">
          <label>Password</label>
          <input type="password" [(ngModel)]="password" name="password" required autocomplete="current-password">
          <p class="error" *ngIf="error">{{ error }}</p>
          <button type="submit" [disabled]="loading">{{ loading ? 'Signing in…' : 'Sign in' }}</button>
        </form>
        <p class="muted">Demo account: demo&#64;taskforge.dev / Demo&#64;123</p>
        <p>No account yet? <a routerLink="/register">Create one</a></p>
      </section>
    </main>
  `,
  styles: [`.wrap{display:grid;place-items:center;min-height:100vh;padding:1rem}
            .card{width:min(420px,100%)} h1{margin-top:0}`]
})
export class LoginComponent {
  email = 'demo@taskforge.dev';
  password = '';
  error = '';
  loading = false;

  constructor(private auth: AuthService, private router: Router) {}

  submit(): void {
    this.loading = true; this.error = '';
    this.auth.login(this.email, this.password).subscribe({
      next: () => this.router.navigate(['/dashboard']),
      error: () => { this.loading = false; this.error = 'Invalid email or password.'; }
    });
  }
}
