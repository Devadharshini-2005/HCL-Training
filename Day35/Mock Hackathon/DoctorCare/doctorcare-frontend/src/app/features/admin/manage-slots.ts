import { DatePipe } from '@angular/common';
import { Component, OnInit, inject, input, signal } from '@angular/core';
import { takeUntilDestroyed, toObservable } from '@angular/core/rxjs-interop';
import { NonNullableFormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { Router } from '@angular/router';
import { catchError, of, switchMap, tap } from 'rxjs';
import { Availability, Doctor } from '../../core/models/entities';
import { AvailabilityService } from '../../core/services/availability.service';
import { DoctorService } from '../../core/services/doctor.service';
import { apiErrorMessage } from '../../core/utils/api-error';
import { ApiDatePipe } from '../../shared/pipes';

@Component({
  selector: 'app-manage-slots',
  imports: [ApiDatePipe, DatePipe, ReactiveFormsModule],
  templateUrl: './manage-slots.html',
})
export class ManageSlots implements OnInit {
  private readonly doctorService = inject(DoctorService);
  private readonly availabilityService = inject(AvailabilityService);
  private readonly router = inject(Router);

  /** Bound from the ?doctorId= query parameter. */
  readonly doctorId = input<string>();

  protected readonly doctors = signal<Doctor[]>([]);
  protected readonly slots = signal<Availability[]>([]);
  protected readonly saving = signal(false);
  protected readonly error = signal('');
  protected readonly form = inject(NonNullableFormBuilder).group({
    start: ['', Validators.required],
    end: ['', Validators.required],
  });

  constructor() {
    toObservable(this.doctorId)
      .pipe(
        tap(() => {
          this.slots.set([]);
          this.error.set('');
        }),
        switchMap((id) =>
          id
            ? this.availabilityService.getSlots(Number(id)).pipe(
                catchError((err) => {
                  this.error.set(apiErrorMessage(err));
                  return of<Availability[]>([]);
                }),
              )
            : of<Availability[]>([]),
        ),
        takeUntilDestroyed(),
      )
      .subscribe((slots) => this.slots.set(slots));
  }

  ngOnInit(): void {
    this.doctorService.getAll().subscribe({
      next: (list) => this.doctors.set(list),
      error: (err) => this.error.set(apiErrorMessage(err)),
    });
  }

  protected selectDoctor(id: string): void {
    this.router.navigate(['/admin/slots'], { queryParams: { doctorId: id || null } });
  }

  protected add(): void {
    const doctorId = Number(this.doctorId());
    if (!doctorId || this.form.invalid) {
      this.form.markAllAsTouched();
      this.error.set('Choose a doctor, a start time and an end time.');
      return;
    }
    // datetime-local values are local time; the API expects UTC.
    const start = new Date(this.form.getRawValue().start);
    const end = new Date(this.form.getRawValue().end);
    if (start <= new Date() || end <= start) {
      this.error.set('The slot must start in the future and end after it starts.');
      return;
    }
    this.saving.set(true);
    this.error.set('');
    this.availabilityService
      .create(doctorId, { slotStart: start.toISOString(), slotEnd: end.toISOString() })
      .subscribe({
        next: () => {
          this.saving.set(false);
          this.form.reset();
          this.reload(doctorId);
        },
        error: (err) => {
          this.error.set(apiErrorMessage(err));
          this.saving.set(false);
        },
      });
  }

  protected remove(slot: Availability): void {
    if (!confirm('Delete this slot?')) return;
    this.error.set('');
    this.availabilityService.delete(slot.doctorId, slot.id).subscribe({
      next: () => this.reload(slot.doctorId),
      error: (err) => this.error.set(apiErrorMessage(err)),
    });
  }

  private reload(doctorId: number): void {
    this.availabilityService.getSlots(doctorId).subscribe({
      next: (slots) => {
        // Ignore the response if another doctor was selected meanwhile.
        if (Number(this.doctorId()) === doctorId) this.slots.set(slots);
      },
      error: (err) => this.error.set(apiErrorMessage(err)),
    });
  }
}
