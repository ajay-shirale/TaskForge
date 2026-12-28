import { Component } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { Router, RouterLink } from '@angular/router';
import { AuthService } from '../core/auth.service';

@Component({
  selector: 'app-register',
  standalone: true,
  imports: [CommonModule, FormsModule, RouterLink],
  template: `
    <main class="wrap">
      <section class="card">
        <h1>Create your workspace</h1>
        <form (ngSubmit)="submit()">
          <label>Full name</label>
          <input [(ngModel)]="fullName" name="fullName" required autocomplete="name">
          <label>Email</label>
          <input type="email" [(ngModel)]="email" name="email" required autocomplete="email">
          <label>Password (min 8 characters)</label>
          <input type="password" [(ngModel)]="password" name="password" required minlength="8" autocomplete="new-password">
          <p class="error" *ngIf="error">{{ error }}</p>
          <button type="submit" [disabled]="loading">{{ loading ? 'Creating…' : 'Create account' }}</button>
        </form>
        <p>Already registered? <a routerLink="/login">Sign in</a></p>
      </section>
    </main>
  `,
  styles: [`.wrap{display:grid;place-items:center;min-height:100vh;padding:1rem}
            .card{width:min(420px,100%)} h1{margin-top:0}`]
})
export class RegisterComponent {
  fullName = ''; email = ''; password = '';
  error = ''; loading = false;

  constructor(private auth: AuthService, private router: Router) {}

  submit(): void {
    this.loading = true; this.error = '';
    this.auth.register(this.fullName, this.email, this.password).subscribe({
      next: () => this.router.navigate(['/dashboard']),
      error: err => {
        this.loading = false;
        this.error = err?.error?.detail ?? 'Registration failed. Please check your details.';
      }
    });
  }
}
