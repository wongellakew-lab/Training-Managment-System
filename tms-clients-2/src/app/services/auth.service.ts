import { Injectable, inject, signal, computed } from '@angular/core';
import { HttpClient, HttpErrorResponse } from '@angular/common/http';
import { Router } from '@angular/router';
import { firstValueFrom } from 'rxjs';

export interface TmsUser {
  userId?: string;
  email?: string;
  firstName?: string;
  lastName?: string;
  displayName: string;
  roles: string[];
  role?: string;
  studentId?: number | null;
  instructorId?: number | null;
}

export interface LoginRequest {
  username?: string;
  email?: string;
  password: string;
}

export interface RegisterStudentRequest {
  email: string;
  password: string;
  firstName: string;
  lastName: string;
  registrationNumber?: string;
}

export interface RegisterInstructorRequest {
  email: string;
  password: string;
  firstName: string;
  lastName: string;
  department?: string;
  employeeNumber?: string;
}

export interface RegistrationResponse {
  message: string;
  userId: string;
  studentId?: number;
  instructorId?: number;
  role: string;
}

const STORAGE_KEY = 'tms_current_user';

@Injectable({
  providedIn: 'root',
})
export class AuthService {
  private http = inject(HttpClient);
  private router = inject(Router);

  private readonly authBaseUrl = '/api/auth';

  private accessToken = signal<string | null>(null);
  readonly currentUser = signal<TmsUser | null>(this.getStoredUser());
  readonly isLoading = signal<boolean>(false);
  readonly errorMessage = signal<string | null>(null);

  readonly isLoggedIn = computed(() => this.currentUser() !== null);
  readonly userRoles = computed(() => {
    const user = this.currentUser();
    if (!user) return [];
    if (user.roles && user.roles.length > 0) return user.roles;
    if (user.role) return [user.role];
    return [];
  });
  readonly userRole = computed(() => {
    const user = this.currentUser();
    if (!user) return '';
    if (user.role) return user.role;
    if (user.roles && user.roles.length > 0) return user.roles[0];
    return 'Student';
  });
  readonly displayName = computed(() => this.currentUser()?.displayName ?? '');
  readonly studentId = computed(() => this.currentUser()?.studentId ?? null);
  readonly instructorId = computed(() => this.currentUser()?.instructorId ?? null);
  readonly isStudent = computed(() => this.userRoles().includes('Student') || !!this.studentId());
  readonly isInstructor = computed(() => this.userRoles().includes('Instructor') || !!this.instructorId());
  readonly isAdmin = computed(() => this.userRoles().includes('Admin') || this.currentUser()?.role === 'Admin');

  constructor() {
    if (this.currentUser()) {
      this.checkSession();
    }
  }

  getAccessToken(): string | null {
    return this.accessToken();
  }

  hasRole(role: string): boolean {
    const user = this.currentUser();
    const roles = this.userRoles();
    return (
      user?.role === role ||
      roles.includes(role) ||
      user?.role === 'Admin' ||
      roles.includes('Admin')
    );
  }

  async login(credentials: LoginRequest): Promise<TmsUser> {
    this.isLoading.set(true);
    this.errorMessage.set(null);

    const payload = {
      email: credentials.email || credentials.username || '',
      password: credentials.password,
    };

    try {
      const response = await firstValueFrom(
        this.http.post<any>(`${this.authBaseUrl}/login`, payload)
      );

      const user: TmsUser = {
        userId: response.userId,
        email: response.email,
        firstName: response.firstName,
        lastName: response.lastName,
        displayName:
          response.displayName ||
          `${response.firstName || ''} ${response.lastName || ''}`.trim() ||
          response.email ||
          'User',
        roles: Array.isArray(response.roles) ? response.roles : [response.role || 'Student'],
        role: Array.isArray(response.roles) && response.roles.length > 0 ? response.roles[0] : (response.role || 'Student'),
        studentId: response.studentId ?? null,
        instructorId: response.instructorId ?? null,
      };

      if (response.accessToken) {
        this.accessToken.set(response.accessToken);
        try {
          const parts = response.accessToken.split('.');
          if (parts.length > 1) {
            const payload = JSON.parse(atob(parts[1]));
            const jwtRole =
              payload['http://schemas.microsoft.com/ws/2008/06/identity/claims/role'] ||
              payload.role;
            if (jwtRole) {
              user.role = Array.isArray(jwtRole) ? jwtRole[0] : jwtRole;
              user.roles = Array.isArray(jwtRole) ? jwtRole : [jwtRole];
            }
            if (payload.email || payload.sub) {
              user.email = payload.email || payload.sub;
            }
            if (payload.name) {
              user.displayName = payload.name;
            }
          }
        } catch {
        }
      }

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

  async registerStudent(request: RegisterStudentRequest): Promise<RegistrationResponse> {
    this.isLoading.set(true);
    this.errorMessage.set(null);

    try {
      const response = await firstValueFrom(
        this.http.post<RegistrationResponse>(`${this.authBaseUrl}/register-student`, request)
      );
      return response;
    } catch (err) {
      const message = this.extractErrorMessage(err);
      this.errorMessage.set(message);
      throw new Error(message);
    } finally {
      this.isLoading.set(false);
    }
  }

  async registerInstructor(request: RegisterInstructorRequest): Promise<RegistrationResponse> {
    this.isLoading.set(true);
    this.errorMessage.set(null);

    try {
      const response = await firstValueFrom(
        this.http.post<RegistrationResponse>(`${this.authBaseUrl}/register-instructor`, request)
      );
      return response;
    } catch (err) {
      const message = this.extractErrorMessage(err);
      this.errorMessage.set(message);
      throw new Error(message);
    } finally {
      this.isLoading.set(false);
    }
  }

  logout(): void {
    this.accessToken.set(null);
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
      const response = await firstValueFrom(
        this.http.get<any>(`${this.authBaseUrl}/me`)
      );
      const user: TmsUser = {
        userId: response.userId,
        email: response.email,
        firstName: response.firstName,
        lastName: response.lastName,
        displayName:
          response.displayName ||
          `${response.firstName || ''} ${response.lastName || ''}`.trim() ||
          response.email ||
          'User',
        roles: Array.isArray(response.roles) ? response.roles : [response.role || 'Student'],
        role: Array.isArray(response.roles) && response.roles.length > 0 ? response.roles[0] : (response.role || 'Student'),
        studentId: response.studentId ?? null,
        instructorId: response.instructorId ?? null,
      };
      this.setUser(user);
      return true;
    } catch (err: any) {
      if (err?.status === 401 || err?.status === 403) {
        this.currentUser.set(null);
        try {
          localStorage.removeItem(STORAGE_KEY);
        } catch {
        }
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
      if (err.status === 423) {
        return err.error?.detail || 'Account is locked out due to multiple failed attempts. Please try again later.';
      }
      if (err.status === 401) {
        return err.error?.detail || 'Invalid email or password. Please try again.';
      }
      if (err.status === 400) {
        if (err.error?.errors && Array.isArray(err.error.errors)) {
          return err.error.errors.join(' ');
        }
        return err.error?.detail || err.error?.message || 'Invalid registration or login details.';
      }
      if (err.status === 0) {
        return 'Cannot connect to backend server. Please verify the API is running.';
      }
      return err.error?.detail || err.error?.message || `Operation failed (Status ${err.status})`;
    }
    if (err instanceof Error) {
      return err.message;
    }
    return 'An unexpected error occurred.';
  }
}


