import { Component, inject, OnInit, computed } from '@angular/core';
import { EnrollmentStore } from '../../store/enrollment.store';
import { AnalyticsChartComponent } from '../../ui/analytics-chart/analytics-chart.component';
import { EnrollmentListComponent } from '../enrollment-list/enrollment-list.component';
import { AuthService } from '../../services/auth.service';

@Component({
  selector: 'tms-instructor-dashboard',
  standalone: true,
  imports: [AnalyticsChartComponent, EnrollmentListComponent],
  templateUrl: './instructor-dashboard.component.html',
  styleUrl: './instructor-dashboard.component.scss',
})
export class InstructorDashboardComponent implements OnInit {
  store = inject(EnrollmentStore);
  public auth = inject(AuthService);

  instructorName = computed(() => this.auth.displayName() || 'Instructor');
  userRole = computed(() => this.auth.userRole() || 'Instructor');

  ngOnInit() {
    this.store.loadEnrollments();
    this.store.listenForLiveUpdates();
  }

  handleLogout(): void {
    this.auth.logout();
  }
}
