import { Component, inject, signal } from '@angular/core';
import { FormBuilder, FormGroup, Validators } from '@angular/forms';
import { GradeService, GradePayload } from '../../services/grade.service';
import { exhaustMap, Subject } from 'rxjs';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { MatCardModule } from '@angular/material/card';
import { MatFormField, MatLabel, MatError } from '@angular/material/form-field';
import { MatProgressSpinnerModule } from '@angular/material/progress-spinner';
import { ReactiveFormsModule } from '@angular/forms';
import { MatInput } from '@angular/material/input';

@Component({
  selector: 'tms-grade-submission',
  standalone: true,
  imports: [
    MatCardModule,
    MatFormField,
    MatLabel,
    MatError,
    MatProgressSpinnerModule,
    ReactiveFormsModule,
    MatInput,
  ],
  templateUrl: './grade-submission.component.html',
})
export class GradeSubmissionComponent {
  private api = inject(GradeService);
  private fb = inject(FormBuilder);

  gradeForm = this.fb.group({
    studentId: [10, [Validators.required, Validators.min(1)]],
    courseId: [302, [Validators.required, Validators.min(1)]],
    score: [88, [Validators.required, Validators.min(0), Validators.max(100)]],
  });

  isSubmitting = signal(false);
  submissionStatus = signal('');
  private submitClick$ = new Subject<GradePayload>();

  constructor() {
    this.submitClick$
      .pipe(
        exhaustMap((payload) => {
          this.isSubmitting.set(true);
          this.submissionStatus.set('Submitting grade to server...');
          return this.api.postGrade(payload);
        }),
        takeUntilDestroyed(),
      )
      .subscribe({
        next: (result) => {
          console.log('2. API call successful - Result:', result);
          this.isSubmitting.set(false);
          this.submissionStatus.set(`Grade saved successfully! Record ID:${result.id}`);
        },
        error: (err) => {
          this.isSubmitting.set(false);
          this.submissionStatus.set(`Submission failed: ${err.message || 'Server error'}`);
        },
      });
  }

  onSubmit() {
    if (this.gradeForm.valid) {
      const rawValue = this.gradeForm.getRawValue();
      this.submitClick$.next({
        studentId: Number(rawValue.studentId),
        courseId: Number(rawValue.courseId),
        score: Number(rawValue.score),
      });
    }
  }
}
