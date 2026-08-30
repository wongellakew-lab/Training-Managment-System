import { TestBed } from '@angular/core/testing';
import { provideHttpClient } from '@angular/common/http';
import { provideHttpClientTesting } from '@angular/common/http/testing';
import { EnrollmentStore } from './enrollment.store';
import { Enrollment } from '../models/enrollment.model';

describe('EnrollmentStore', () => {
  let store: InstanceType<typeof EnrollmentStore>;

  beforeEach(() => {
    TestBed.configureTestingModule({
      providers: [provideHttpClient(), provideHttpClientTesting(), EnrollmentStore],
    });
    store = TestBed.inject(EnrollmentStore);
  });

  it('verifies entities() length + first row courseName after store.seed(...)', () => {
    const mockEnrollments: Enrollment[] = [
      {
        id: 1,
        studentId: 11,
        studentName: 'Abeba',
        courseId: 101,
        courseName: 'Intro to CS',
        status: 'Pending',
        enrolledAt: '2026-08-12T10:00:00Z',
      },
      {
        id: 2,
        studentId: 12,
        studentName: 'Kebede',
        courseId: 102,
        courseName: 'Data Structures',
        status: 'Approved',
        enrolledAt: '2026-08-12T10:05:00Z',
      },
    ];

    store.seed(mockEnrollments);

    expect(store.entities()).toHaveLength(2);
    expect(store.entities()[0].courseName).toBe('Intro to CS');
  });

  it('verifies pendingCount() computed signal returns the right count', () => {
    const mockEnrollments: Enrollment[] = [
      {
        id: 1,
        studentId: 11,
        studentName: 'Abeba',
        courseId: 101,
        courseName: 'Intro to CS',
        status: 'Pending',
        enrolledAt: '2026-08-12T10:00:00Z',
      },
      {
        id: 2,
        studentId: 12,
        studentName: 'Kebede',
        courseId: 102,
        courseName: 'Data Structures',
        status: 'Pending',
        enrolledAt: '2026-08-12T10:05:00Z',
      },
      {
        id: 3,
        studentId: 13,
        studentName: 'Almaz',
        courseId: 103,
        courseName: 'Algorithms',
        status: 'Approved',
        enrolledAt: '2026-08-12T10:10:00Z',
      },
    ];

    store.seed(mockEnrollments);

    expect(store.pendingCount()).toBe(2);
  });
});
