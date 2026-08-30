import { Component } from '@angular/core';
import { RouterLink } from '@angular/router';

@Component({
  selector: 'tms-unauthorized',
  standalone: true,
  imports: [RouterLink],
  template: `
    <div class="unauthorized-container">
      <div class="unauthorized-card">
        <div class="error-badge">403 Forbidden</div>
        <h1>Access Denied</h1>
        <p class="error-message">
          You do not have the required permissions or role to access this resource.
        </p>
        <div class="action-buttons">
          <a routerLink="/dashboard" class="btn btn-primary">Go to Dashboard</a>
          <a routerLink="/login" class="btn btn-outline">Switch Account</a>
        </div>
      </div>
    </div>
  `,
  styles: [`
    .unauthorized-container {
      display: flex;
      justify-content: center;
      align-items: center;
      min-height: 60vh;
      padding: 2rem;
    }
    .unauthorized-card {
      background: #ffffff;
      border: 1px solid #e2e8f0;
      border-radius: 12px;
      padding: 2.5rem;
      max-width: 480px;
      text-align: center;
      box-shadow: 0 4px 6px -1px rgba(0, 0, 0, 0.1), 0 2px 4px -1px rgba(0, 0, 0, 0.06);
    }
    .error-badge {
      display: inline-block;
      padding: 0.25rem 0.75rem;
      font-size: 0.875rem;
      font-weight: 700;
      color: #b91c1c;
      background-color: #fee2e2;
      border-radius: 9999px;
      margin-bottom: 1rem;
    }
    h1 {
      font-size: 1.75rem;
      color: #1e293b;
      margin-bottom: 0.75rem;
    }
    .error-message {
      color: #64748b;
      line-height: 1.5;
      margin-bottom: 1.5rem;
    }
    .action-buttons {
      display: flex;
      gap: 1rem;
      justify-content: center;
    }
    .btn {
      padding: 0.625rem 1.25rem;
      border-radius: 6px;
      font-weight: 600;
      text-decoration: none;
      font-size: 0.9rem;
      transition: all 0.2s ease;
    }
    .btn-primary {
      background-color: #4f46e5;
      color: #ffffff;
    }
    .btn-primary:hover {
      background-color: #4338ca;
    }
    .btn-outline {
      border: 1px solid #cbd5e1;
      color: #334155;
    }
    .btn-outline:hover {
      background-color: #f8fafc;
    }
  `]
})
export class UnauthorizedComponent {}
