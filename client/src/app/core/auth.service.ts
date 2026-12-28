import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { BehaviorSubject, Observable, tap } from 'rxjs';
import { environment } from '../../environments/environment';
import { AuthResponse, User } from './models';

@Injectable({ providedIn: 'root' })
export class AuthService {
  private readonly tokenKey = 'taskforge_token';
  private readonly userSubject = new BehaviorSubject<User | null>(this.readUser());
  readonly user$ = this.userSubject.asObservable();

  constructor(private http: HttpClient) {}

  register(fullName: string, email: string, password: string): Observable<AuthResponse> {
    return this.http
      .post<AuthResponse>(`${environment.apiUrl}/auth/register`, { fullName, email, password })
      .pipe(tap(r => this.store(r)));
  }

  login(email: string, password: string): Observable<AuthResponse> {
    return this.http
      .post<AuthResponse>(`${environment.apiUrl}/auth/login`, { email, password })
      .pipe(tap(r => this.store(r)));
  }

  logout(): void {
    localStorage.removeItem(this.tokenKey);
    localStorage.removeItem('taskforge_user');
    this.userSubject.next(null);
  }

  get token(): string | null { return localStorage.getItem(this.tokenKey); }
  get isAuthenticated(): boolean { return !!this.token; }

  private store(response: AuthResponse): void {
    localStorage.setItem(this.tokenKey, response.token);
    localStorage.setItem('taskforge_user', JSON.stringify(response.user));
    this.userSubject.next(response.user);
  }

  private readUser(): User | null {
    const raw = localStorage.getItem('taskforge_user');
    return raw ? (JSON.parse(raw) as User) : null;
  }
}
