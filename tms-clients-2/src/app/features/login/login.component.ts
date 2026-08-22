import { Component, inject, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import {
  ReactiveFormsModule,
  FormBuilder,
  FormGroup,
  Validators,
} from '@angular/forms';
import { Router, ActivatedRoute } from '@angular/router';
import { AuthService } from '../../services/auth.service';

@Component({
  selector: 'app-login',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule],
  templateUrl: './login.component.html',
  styleUrl: './login.component.scss',
})
export class LoginComponent {
  private fb = inject(FormBuilder);
  private authService = inject(AuthService);
  private router = inject(Router);
  private route = inject(ActivatedRoute);

  // Mode: 'login' | 'register'
  mode = signal<'login' | 'register'>('login');
  registerRole = signal<'Student' | 'Instructor'>('Student');

  // Login Form
  loginForm: FormGroup = this.fb.group({
    username: ['', [Validators.required]],
    password: ['', [Validators.required]],
  });

  // Register Form
  registerForm: FormGroup = this.fb.group({
    email: ['', [Validators.required, Validators.email]],
    password: ['', [Validators.required, Validators.minLength(8)]],
    firstName: ['', [Validators.required, Validators.minLength(2)]],
    lastName: ['', [Validators.required, Validators.minLength(2)]],
    registrationNumber: [''],
    department: [''],
    employeeNumber: [''],
  });

  // UI state signals
  hidePassword = signal(true);
  isSubmitting = signal(false);
  errorMessage = signal<string | null>(null);
  successMessage = signal<string | null>(null);

  get usernameControl() {
    return this.loginForm.get('username');
  }

  get passwordControl() {
    return this.loginForm.get('password');
  }

  get regEmailControl() {
    return this.registerForm.get('email');
  }

  get regPasswordControl() {
    return this.registerForm.get('password');
  }

  get regFirstNameControl() {
    return this.registerForm.get('firstName');
  }

  get regLastNameControl() {
    return this.registerForm.get('lastName');
  }

  setMode(newMode: 'login' | 'register'): void {
    this.mode.set(newMode);
    this.errorMessage.set(null);
    this.successMessage.set(null);
  }

  setRegisterRole(role: 'Student' | 'Instructor'): void {
    this.registerRole.set(role);
  }

  togglePasswordVisibility(): void {
    this.hidePassword.update((val) => !val);
  }

  fillDemoCredentials(role: 'Student' | 'Instructor' = 'Student'): void {
    if (role === 'Student') {
      this.loginForm.setValue({
        username: 'student@tms.edu',
        password: 'Password123!',
      });
    } else {
      this.loginForm.setValue({
        username: 'instructor@tms.edu',
        password: 'Password123!',
      });
    }
    this.errorMessage.set(null);
    this.successMessage.set(null);
  }

  async onLoginSubmit(): Promise<void> {
    if (this.loginForm.invalid) {
      this.loginForm.markAllAsTouched();
      return;
    }

    this.isSubmitting.set(true);
    this.errorMessage.set(null);
    this.successMessage.set(null);

    const { username, password } = this.loginForm.value;

    try {
      const user = await this.authService.login({ username, password });

      const returnUrl = this.route.snapshot.queryParams['returnUrl'];
      if (returnUrl) {
        await this.router.navigateByUrl(returnUrl);
      } else if (user.roles?.includes('Instructor')) {
        await this.router.navigate(['/instructor']);
      } else {
        await this.router.navigate(['/dashboard']);
      }
    } catch (err: any) {
      this.errorMessage.set(
        err.message || 'Login failed. Please check your credentials.'
      );
    } finally {
      this.isSubmitting.set(false);
    }
  }

  async onRegisterSubmit(): Promise<void> {
    if (this.registerForm.invalid) {
      this.registerForm.markAllAsTouched();
      return;
    }

    this.isSubmitting.set(true);
    this.errorMessage.set(null);
    this.successMessage.set(null);

    const formVal = this.registerForm.value;

    try {
      if (this.registerRole() === 'Student') {
        await this.authService.registerStudent({
          email: formVal.email,
          password: formVal.password,
          firstName: formVal.firstName,
          lastName: formVal.lastName,
          registrationNumber: formVal.registrationNumber || undefined,
        });
      } else {
        await this.authService.registerInstructor({
          email: formVal.email,
          password: formVal.password,
          firstName: formVal.firstName,
          lastName: formVal.lastName,
          department: formVal.department || undefined,
          employeeNumber: formVal.employeeNumber || undefined,
        });
      }

      this.successMessage.set(
        `Registration successful! Logging you in as a ${this.registerRole()}...`
      );

      // Auto login after registration
      await this.authService.login({
        email: formVal.email,
        password: formVal.password,
      });

      if (this.registerRole() === 'Instructor') {
        await this.router.navigate(['/instructor']);
      } else {
        await this.router.navigate(['/dashboard']);
      }
    } catch (err: any) {
      this.errorMessage.set(
        err.message || 'Registration failed. Please check your inputs.'
      );
    } finally {
      this.isSubmitting.set(false);
    }
  }
}

