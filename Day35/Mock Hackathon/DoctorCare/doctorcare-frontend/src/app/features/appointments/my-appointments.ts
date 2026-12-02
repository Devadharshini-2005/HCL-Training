import { DatePipe } from '@angular/common';
import { Component, OnInit, computed, inject, signal } from '@angular/core';
import { RouterLink } from '@angular/router';
import { Appointment } from '../../core/models/entities';
import { APPOINTMENT_STATUS_LABELS, AppointmentStatus } from '../../core/models/enums';
import { AppointmentService } from '../../core/services/appointment.service';
import { AuthService } from '../../core/services/auth.service';
import { apiErrorMessage } from '../../core/utils/api-error';
import { ApiDatePipe, ModeLabelPipe, PaymentLabelPipe, StatusLabelPipe } from '../../shared/pipes';

@Component({
  selector: 'app-my-appointments',
  imports: [ApiDatePipe, DatePipe, ModeLabelPipe, PaymentLabelPipe, RouterLink, StatusLabelPipe],
  templateUrl: './my-appointments.html',
})
export class MyAppointments implements OnInit {
  private readonly appointmentService = inject(AppointmentService);
  private readonly auth = inject(AuthService);

  protected readonly Status = AppointmentStatus;
  protected readonly statusLabels = APPOINTMENT_STATUS_LABELS;
  protected readonly statuses = [
    AppointmentStatus.Booked,
    AppointmentStatus.Completed,
    AppointmentStatus.Cancelled,
  ];

  protected readonly appointments = signal<Appointment[]>([]);
  protected readonly filter = signal<AppointmentStatus | null>(null);
  protected readonly loading = signal(true);
  protected readonly busyId = signal<number | null>(null);
  protected readonly error = signal('');
  protected readonly visible = computed(() => {
    const status = this.filter();
    return this.appointments().filter((a) => status === null || a.status === status);
  });

  ngOnInit(): void {
    const user = this.auth.user();
    if (!user) return;
    this.appointmentService.forPatient(user.patientId).subscribe({
      next: (list) => {
        this.appointments.set(list);
        this.loading.set(false);
      },
      error: (err) => {
        this.error.set(apiErrorMessage(err));
        this.loading.set(false);
      },
    });
  }

  protected cancel(appointment: Appointment): void {
    if (!confirm('Cancel this appointment?')) return;
    this.busyId.set(appointment.id);
    this.error.set('');
    this.appointmentService.cancel(appointment.id).subscribe({
      next: (updated) => {
        // The cancel response has no doctor details, so only the status is copied over.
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
