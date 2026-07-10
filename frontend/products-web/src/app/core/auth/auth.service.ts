import { HttpClient } from '@angular/common/http';
import { Injectable, computed, signal } from '@angular/core';
import { Router } from '@angular/router';
import { tap } from 'rxjs';
import { environment } from '../../../environments/environment';
import { AuthResponse, AuthSession, AuthUser, LoginRequest } from '../models/auth.models';

const localKey = 'products.auth.local';
const sessionKey = 'products.auth.session';

@Injectable({ providedIn: 'root' })
export class AuthService {
  private readonly sessionState = signal<AuthSession | null>(this.restoreSession());
  readonly session = this.sessionState.asReadonly();
  readonly user = computed<AuthUser | null>(() => this.sessionState()?.user ?? null);
  readonly isAuthenticated = computed(() => {
    const session = this.sessionState();
    return !!session && new Date(session.expiresAtUtc).getTime() > Date.now();
  });
  redirectUrl = '/dashboard';

  constructor(private readonly http: HttpClient, private readonly router: Router) {}

  login(request: LoginRequest, remember: boolean) {
    return this.http.post<AuthResponse>(`${environment.apiBaseUrl}/auth/login`, request).pipe(
      tap(response => this.storeSession({ ...response, remember }))
    );
  }

  token(): string | null {
    return this.isAuthenticated() ? this.sessionState()?.accessToken ?? null : null;
  }

  logout(redirect = true): void {
    localStorage.removeItem(localKey);
    sessionStorage.removeItem(sessionKey);
    this.sessionState.set(null);
    if (redirect) {
      void this.router.navigate(['/login']);
    }
  }

  private storeSession(session: AuthSession): void {
    localStorage.removeItem(localKey);
    sessionStorage.removeItem(sessionKey);
    const key = session.remember ? localKey : sessionKey;
    const storage = session.remember ? localStorage : sessionStorage;
    storage.setItem(key, JSON.stringify(session));
    this.sessionState.set(session);
  }

  private restoreSession(): AuthSession | null {
    const raw = localStorage.getItem(localKey) ?? sessionStorage.getItem(sessionKey);
    if (!raw) {
      return null;
    }

    try {
      const session = JSON.parse(raw) as AuthSession;
      if (new Date(session.expiresAtUtc).getTime() <= Date.now()) {
        localStorage.removeItem(localKey);
        sessionStorage.removeItem(sessionKey);
        return null;
      }

      return session;
    } catch {
      localStorage.removeItem(localKey);
      sessionStorage.removeItem(sessionKey);
      return null;
    }
  }
}
