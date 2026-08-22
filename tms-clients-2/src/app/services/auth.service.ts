import { Injectable, inject, signal, computed } from '@angular/core';
import { HttpClient, HttpErrorResponse } from '@angular/common/http';
import { Router } from '@angular/router';
import { firstValueFrom } from 'rxjs';

export interface TmsUser {
  displayName: string;
  role: string;
}

export interface LoginRequest {
  username: string;
  password: string;
}

const STORAGE_KEY = 'tms_current_user';

@Injectable({
  providedIn: 'root',
})
export class AuthService {
  private http = inject(HttpClient);
  private router = inject(Router);

  private readonly authBaseUrl = '/api/auth';

  readonly currentUser = signal<TmsUser | null>(this.getStoredUser());
  readonly isLoading = signal<boolean>(false);
  readonly errorMessage = signal<string | null>(null);

  readonly isLoggedIn = computed(() => this.currentUser() !== null);
  readonly userRole = computed(() => this.currentUser()?.role ?? '');
  readonly displayName = computed(() => this.currentUser()?.displayName ?? '');

  constructor() {
    if (this.currentUser()) {
      this.checkSession();
    }
  }

  hasRole(role: string): boolean {
    const user = this.currentUser();
    return user?.role === role || user?.role === 'Admin';
  }

  
  async login(credentials: LoginRequest): Promise<TmsUser> {
    this.isLoading.set(true);
    this.errorMessage.set(null);

    try {
      const user = await firstValueFrom(
        this.http.post<TmsUser>(`${this.authBaseUrl}/login`, credentials)
      );

      this.setUser(user);
      return user;
    } catch (err) {
      const message = this.extractErrorMessage(err);
      this.errorMessage.set(message);
      throw new Error(message);
    } finally {
      this.isLoading.set(false);
    }
  }

  logout(): void {
    this.currentUser.set(null);
    this.errorMessage.set(null);
    try {
      localStorage.removeItem(STORAGE_KEY);
    } catch {
    }
    this.router.navigate(['/login']);
  }

  async checkSession(): Promise<boolean> {
    try {
      const user = await firstValueFrom(
        this.http.get<TmsUser>(`${this.authBaseUrl}/me`)
      );
      this.setUser(user);
      return true;
    } catch {
      this.currentUser.set(null);
      try {
        localStorage.removeItem(STORAGE_KEY);
      } catch {
      }
      return false;
    }
  }

  private setUser(user: TmsUser): void {
    this.currentUser.set(user);
    try {
      localStorage.setItem(STORAGE_KEY, JSON.stringify(user));
    } catch {
    }
  }

  private getStoredUser(): TmsUser | null {
    try {
      const stored = localStorage.getItem(STORAGE_KEY);
      return stored ? JSON.parse(stored) : null;
    } catch {
      return null;
    }
  }

  private extractErrorMessage(err: unknown): string {
    if (err instanceof HttpErrorResponse) {
      if (err.status === 401) {
        return err.error?.detail || 'Invalid username or password. Please try again.';
      }
      if (err.status === 0) {
        return 'Cannot connect to backend server. Please verify the API is running.';
      }
      return err.error?.detail || err.error?.message || `Login failed (Status ${err.status})`;
    }
    if (err instanceof Error) {
      return err.message;
    }
    return 'An unexpected error occurred during login.';
  }
}

