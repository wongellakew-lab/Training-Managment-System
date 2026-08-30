import { Component, inject, signal, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { CourseService } from '../../services/course.service';
import { AuthService } from '../../services/auth.service';
import { Course } from '../../models/course.model';

@Component({
  selector: 'tms-admin-course-list',
  standalone: true,
  imports: [CommonModule],
  template: `
    <div class="admin-courses-container">
      <div class="header-section">
        <h1>Course Administration</h1>
        <p class="subtitle">Manage course offerings and catalog records.</p>
      </div>

      <div class="courses-table-container">
        @if (isLoading()) {
          <div class="loading-state">Loading courses...</div>
        } @else if (courses().length === 0) {
          <div class="empty-state">No courses found.</div>
        } @else {
          <table class="courses-table">
            <thead>
              <tr>
                <th>Code</th>
                <th>Title</th>
                <th>Capacity</th>
                <th>Enrolled</th>
                <th>Actions</th>
              </tr>
            </thead>
            <tbody>
              @for (course of courses(); track course.id) {
                <tr>
                  <td><span class="badge">{{ course.code }}</span></td>
                  <td><strong>{{ course.title }}</strong></td>
                  <td>{{ course.maxCapacity }}</td>
                  <td>{{ course.enrollmentCount }}</td>
                  <td>
                    @if (auth.hasRole('Admin')) {
                      <button (click)="deleteCourse(course.id)" class="btn-danger">
                        Delete Course
                      </button>
                    }
                  </td>
                </tr>
              }
            </tbody>
          </table>
        }
      </div>
    </div>
  `,
  styles: [`
    .admin-courses-container {
      padding: 1.5rem;
      max-width: 1200px;
      margin: 0 auto;
    }
    .header-section {
      margin-bottom: 1.5rem;
    }
    .header-section h1 {
      font-size: 1.75rem;
      color: #0f172a;
      margin-bottom: 0.25rem;
    }
    .subtitle {
      color: #64748b;
      font-size: 0.95rem;
    }
    .courses-table-container {
      background: #ffffff;
      border: 1px solid #e2e8f0;
      border-radius: 8px;
      overflow-x: auto;
      box-shadow: 0 1px 3px 0 rgba(0, 0, 0, 0.1);
    }
    .courses-table {
      width: 100%;
      border-collapse: collapse;
      text-align: left;
      font-size: 0.9rem;
    }
    .courses-table th,
    .courses-table td {
      padding: 0.875rem 1rem;
      border-bottom: 1px solid #e2e8f0;
    }
    .courses-table th {
      background-color: #f8fafc;
      font-weight: 600;
      color: #475569;
    }
    .badge {
      display: inline-block;
      padding: 0.25rem 0.5rem;
      font-size: 0.75rem;
      font-weight: 600;
      color: #1e40af;
      background-color: #dbeafe;
      border-radius: 4px;
    }
    .btn-danger {
      padding: 0.4rem 0.8rem;
      background-color: #ef4444;
      color: white;
      border: none;
      border-radius: 4px;
      cursor: pointer;
      font-size: 0.8rem;
      font-weight: 600;
      transition: background-color 0.2s;
    }
    .btn-danger:hover {
      background-color: #dc2626;
    }
    .loading-state, .empty-state {
      padding: 3rem;
      text-align: center;
      color: #64748b;
    }
  `]
})
export class AdminCourseListComponent implements OnInit {
  auth = inject(AuthService);
  private courseService = inject(CourseService);

  courses = signal<Course[]>([]);
  isLoading = signal<boolean>(true);

  ngOnInit(): void {
    this.loadCourses();
  }

  loadCourses(): void {
    this.isLoading.set(true);
    this.courseService.getAll().subscribe({
      next: (data) => {
        this.courses.set(data);
        this.isLoading.set(false);
      },
      error: () => {
        this.isLoading.set(false);
      }
    });
  }

  deleteCourse(id: number): void {
    if (!confirm('Are you sure you want to delete this course?')) return;

    this.courseService.delete(id).subscribe({
      next: () => {
        this.courses.update((list) => list.filter((c) => c.id !== id));
      },
      error: (err) => {
        alert(err.message || 'Failed to delete course');
      }
    });
  }
}
