import { DatePipe } from '@angular/common';
import { Component, OnInit, computed, inject, input, signal } from '@angular/core';
import { takeUntilDestroyed, toObservable } from '@angular/core/rxjs-interop';
import { Router, RouterLink } from '@angular/router';
import { Observable, catchError, of, switchMap, tap } from 'rxjs';
import { Appointment, Doctor } from '../../core/models/entities';
import { AppointmentStatus } from '../../core/models/enums';
import { AppointmentService } from '../../core/services/appointment.service';
import { DoctorService } from '../../core/services/doctor.service';
import { apiErrorMessage } from '../../core/utils/api-error';
import { parseApiDate, toDateKey } from '../../core/utils/date';
import { ApiDatePipe, ModeLabelPipe, StatusLabelPipe } from '../../shared/pipes';

@Component({
  selector: 'app-doctor-appointments',
  imports: [ApiDatePipe, DatePipe, ModeLabelPipe, RouterLink, StatusLabelPipe],
  templateUrl: './doctor-appointments.html',
})
export class DoctorAppointments implements OnInit {
  private readonly doctorService = inject(DoctorService);
  private readonly appointmentService = inject(AppointmentService);
  private readonly router = inject(Router);

  /** Bound from the ?doctorId= query parameter. */
  readonly doctorId = input<string>();

  protected readonly Status = AppointmentStatus;
  protected readonly doctors = signal<Doctor[]>([]);
  protected readonly appointments = signal<Appointment[]>([]);
  protected readonly dateFilter = signal('');
  protected readonly busyId = signal<number | null>(null);
  protected readonly error = signal('');
  protected readonly visible = computed(() => {
    const date = this.dateFilter();
    return this.appointments().filter(
      (a) => !date || toDateKey(parseApiDate(a.appointmentDate)) === date,
    );
  });

  constructor() {
    toObservable(this.doctorId)
      .pipe(
        tap(() => {
          this.appointments.set([]);
          this.error.set('');
        }),
        switchMap((id) =>
          id
            ? this.appointmentService.forDoctor(Number(id)).pipe(
                catchError((err) => {
                  this.error.set(apiErrorMessage(err));
                  return of<Appointment[]>([]);
                }),
              )
            : of<Appointment[]>([]),
        ),
        takeUntilDestroyed(),
      )
      .subscribe((list) => this.appointments.set(list));
  }

  ngOnInit(): void {
    this.doctorService.getAll().subscribe({
      next: (list) => this.doctors.set(list),
      error: (err) => this.error.set(apiErrorMessage(err)),
    });
  }

  protected selectDoctor(id: string): void {
    this.router.navigate(['/admin/appointments'], { queryParams: { doctorId: id || null } });
  }

  protected complete(appointment: Appointment): void {
    this.update(appointment, this.appointmentService.complete(appointment.id));
  }

  protected cancel(appointment: Appointment): void {
    if (!confirm('Cancel this appointment?')) return;
    this.update(appointment, this.appointmentService.cancel(appointment.id));
  }

  private update(appointment: Appointment, call: Observable<Appointment>): void {
    this.busyId.set(appointment.id);
    this.error.set('');
    call.subscribe({
      next: (updated) => {
        // PATCH responses omit the patient, so only the status is copied over.
        this.appointments.update((list) =>
          list.map((a) => (a.id === updated.id ? { ...a, status: updated.status } : a)),
        );
        this.busyId.set(null);
      },
      error: (err) => {
        this.error.set(apiErrorMessage(err));
        this.busyId.set(null);
      },
    });
  }
}
