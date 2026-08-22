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

  // Form definition using Reactive Forms
  loginForm: FormGroup = this.fb.group({
    username: ['', [Validators.required, Validators.minLength(3)]],
    password: ['', [Validators.required, Validators.minLength(6)]],
  });

  // UI state signals
  hidePassword = signal(true);
  isSubmitting = signal(false);
  errorMessage = signal<string | null>(null);

  // Convenience getters for template form validation
  get usernameControl() {
    return this.loginForm.get('username');
  }

  get passwordControl() {
    return this.loginForm.get('password');
  }

  togglePasswordVisibility(): void {
    this.hidePassword.update((val) => !val);
  }

  fillDemoCredentials(): void {
    this.loginForm.setValue({
      username: 'admin',
      password: 'Password123!',
    });
    this.errorMessage.set(null);
  }

  async onSubmit(): Promise<void> {
    if (this.loginForm.invalid) {
      this.loginForm.markAllAsTouched();
      return;
    }

    this.isSubmitting.set(true);
    this.errorMessage.set(null);

    const { username, password } = this.loginForm.value;

    try {
      await this.authService.login({ username, password });

      // Check if there was a returnUrl before redirecting to dashboard
      const returnUrl =
        this.route.snapshot.queryParams['returnUrl'] || '/dashboard';
      await this.router.navigateByUrl(returnUrl);
    } catch (err: any) {
      this.errorMessage.set(
        err.message || 'Login failed. Please check your credentials.'
      );
    } finally {
      this.isSubmitting.set(false);
    }
  }
}
