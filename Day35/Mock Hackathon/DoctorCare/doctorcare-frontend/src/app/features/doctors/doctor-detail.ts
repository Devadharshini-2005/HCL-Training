import { CurrencyPipe, DatePipe } from '@angular/common';
import { Component, OnInit, computed, inject, input, signal } from '@angular/core';
import { NonNullableFormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { Router, RouterLink } from '@angular/router';
import { APP_CONFIG } from '../../core/config';
import { Availability, Doctor } from '../../core/models/entities';
import { CONSULTATION_MODE_LABELS, ConsultationMode } from '../../core/models/enums';
import { AppointmentService } from '../../core/services/appointment.service';
import { AuthService } from '../../core/services/auth.service';
import { AvailabilityService } from '../../core/services/availability.service';
import { DoctorService } from '../../core/services/doctor.service';
import { apiErrorMessage } from '../../core/utils/api-error';
import { parseApiDate, toDateKey } from '../../core/utils/date';
import { fieldError, optional } from '../../shared/forms';
import { ApiDatePipe } from '../../shared/pipes';

@Component({
  selector: 'app-doctor-detail',
  imports: [ApiDatePipe, CurrencyPipe, DatePipe, ReactiveFormsModule, RouterLink],
  templateUrl: './doctor-detail.html',
})
export class DoctorDetail implements OnInit {
  private readonly doctorService = inject(DoctorService);
  private readonly availabilityService = inject(AvailabilityService);
  private readonly appointmentService = inject(AppointmentService);
  private readonly router = inject(Router);
  protected readonly auth = inject(AuthService);

  /** Bound from the :id route parameter. */
  readonly id = input.required<string>();

  protected readonly currency = APP_CONFIG.currency;
  protected readonly fieldError = fieldError;
  protected readonly modes = [ConsultationMode.InPerson, ConsultationMode.Online];
  protected readonly modeLabels = CONSULTATION_MODE_LABELS;
  protected readonly today = toDateKey(new Date());

  protected readonly doctor = signal<Doctor | null>(null);
  protected readonly slots = signal<Availability[]>([]);
  protected readonly dateFilter = signal('');
  protected readonly selected = signal<Availability | null>(null);
  protected readonly saving = signal(false);
  protected readonly error = signal('');

  // Filtered in the browser so "date" means the user's local day, not the UTC day.
  protected readonly visibleSlots = computed(() => {
    const date = this.dateFilter();
    return this.slots().filter((s) => !date || toDateKey(parseApiDate(s.slotStart)) === date);
  });

  protected readonly form = inject(NonNullableFormBuilder).group({
    mode: [ConsultationMode.InPerson],
    notes: ['', [Validators.maxLength(1000)]],
  });

  ngOnInit(): void {
    this.doctorService.get(Number(this.id())).subscribe({
      next: (doctor) => {
        this.doctor.set(doctor);
        if (doctor.isActive) this.loadSlots();
      },
      error: (err) => this.error.set(apiErrorMessage(err)),
    });
  }

  protected setDate(value: string): void {
    this.dateFilter.set(value);
    this.selected.set(null);
  }

  protected book(): void {
    const slot = this.selected();
    const user = this.auth.user();
    if (!slot || !user || this.form.invalid) {
      this.form.markAllAsTouched();
      return;
    }
    this.saving.set(true);
    this.error.set('');
    const { mode, notes } = this.form.getRawValue();
    this.appointmentService
      .book(user.patientId, {
        doctorId: slot.doctorId,
        availabilityId: slot.id,
        mode,
        notes: optional(notes),
      })
      .subscribe({
        next: (appointment) =>
          this.router.navigate(['/appointments', appointment.id], { queryParams: { booked: true } }),
        error: (err) => {
          this.error.set(apiErrorMessage(err));
          this.saving.set(false);
          this.selected.set(null);
          this.loadSlots(); // someone else may have taken the slot
        },
      });
  }

  private loadSlots(): void {
    this.availabilityService.getSlots(Number(this.id())).subscribe({
      next: (slots) => this.slots.set(slots),
      error: (err) => this.error.set(apiErrorMessage(err)),
    });
  }
}
