import { Component, inject, signal } from '@angular/core';
import { RouterLink, RouterLinkActive } from '@angular/router';
import { FormsModule } from '@angular/forms';
import { HttpClient } from '@angular/common/http';
import { firstValueFrom } from 'rxjs';
import { AuthService } from '../../services/auth.service';

@Component({
  selector: 'tms-navbar',
  standalone: true,
  imports: [RouterLink, RouterLinkActive, FormsModule],
  templateUrl: './navbar.component.html',
  styleUrl: './navbar.component.scss',
})
export class NavbarComponent {
  public auth = inject(AuthService);
  private http = inject(HttpClient);

  username = signal('admin');
  password = signal('Password123!');
  authMessage = signal('');
  isLoggingIn = signal(false);

  async handleLogin() {
    this.isLoggingIn.set(true);
    this.authMessage.set('Logging in...');
    try {
      await this.auth.login({
        username: this.username(),
        password: this.password(),
      });
      this.authMessage.set('Authenticated successfully!');
    } catch (err: any) {
      this.authMessage.set(`Login failed: ${err.error?.detail || err.message || 'Error'}`);
    } finally {
      this.isLoggingIn.set(false);
    }
  }

  async testPostAction() {
    try {
      this.authMessage.set('Sending POST test to verify XSRF header...');
      await firstValueFrom(
        this.http.post('/api/grades', {
          studentId: 1,
          courseId: 1,
          score: 95,
        })
      );
      this.authMessage.set('POST succeeded! Check DevTools Request Headers for X-XSRF-TOKEN.');
    } catch (err: any) {
      this.authMessage.set(`POST completed: ${err.message}`);
    }
  }
}
