import { HttpClient } from '@angular/common/http';
import { Injectable, computed, inject, signal } from '@angular/core';
import { Observable, tap } from 'rxjs';
import { APP_CONFIG } from '../config';
import { AuthResponse, LoginRequest, RegisterRequest } from '../models/auth.models';
import { hasAdminRole, isTokenExpired } from '../utils/jwt';

const STORAGE_KEY = 'doctorcare.session';

@Injectable({ providedIn: 'root' })
export class AuthService {
  private readonly http = inject(HttpClient);
  private readonly url = `${APP_CONFIG.apiUrl}/auth`;
  private readonly session = signal<AuthResponse | null>(this.restore());

  readonly user = this.session.asReadonly();
  readonly isLoggedIn = computed(() => this.session() !== null);
  readonly isAdmin = computed(() => {
    const current = this.session();
    return !!current && (APP_CONFIG.openAdminPages || hasAdminRole(current.token));
  });

  register(request: RegisterRequest): Observable<AuthResponse> {
    return this.http
      .post<AuthResponse>(`${this.url}/register`, request)
      .pipe(tap((response) => this.save(response)));
  }

  login(request: LoginRequest): Observable<AuthResponse> {
    return this.http
      .post<AuthResponse>(`${this.url}/login`, request)
      .pipe(tap((response) => this.save(response)));
  }

  logout(): void {
    localStorage.removeItem(STORAGE_KEY);
    this.session.set(null);
  }

  /** Returns the token, signing the user out first if it has expired. */
  validToken(): string | null {
    const current = this.session();
    if (!current) return null;
    if (isTokenExpired(current.token)) {
      this.logout();
      return null;
    }
    return current.token;
  }

  private save(response: AuthResponse): void {
    localStorage.setItem(STORAGE_KEY, JSON.stringify(response));
    this.session.set(response);
  }

  private restore(): AuthResponse | null {
    try {
      const saved = JSON.parse(localStorage.getItem(STORAGE_KEY) ?? 'null') as AuthResponse | null;
      return saved && !isTokenExpired(saved.token) ? saved : null;
    } catch {
      return null;
    }
  }
}
