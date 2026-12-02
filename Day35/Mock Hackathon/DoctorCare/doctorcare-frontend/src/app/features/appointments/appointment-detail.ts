import { DatePipe } from '@angular/common';
import { Component, OnInit, inject, input, signal } from '@angular/core';
import { RouterLink } from '@angular/router';
import { Appointment } from '../../core/models/entities';
import { AppointmentStatus } from '../../core/models/enums';
import { AppointmentService } from '../../core/services/appointment.service';
import { AuthService } from '../../core/services/auth.service';
import { apiErrorMessage } from '../../core/utils/api-error';
import { ApiDatePipe, ModeLabelPipe, PaymentLabelPipe, StatusLabelPipe } from '../../shared/pipes';

@Component({
  selector: 'app-appointment-detail',
  imports: [ApiDatePipe, DatePipe, ModeLabelPipe, PaymentLabelPipe, RouterLink, StatusLabelPipe],
  templateUrl: './appointment-detail.html',
})
export class AppointmentDetail implements OnInit {
  private readonly appointmentService = inject(AppointmentService);
  private readonly auth = inject(AuthService);

  readonly id = input.required<string>();
  readonly booked = input<string>();

  protected readonly Status = AppointmentStatus;
  protected readonly appointment = signal<Appointment | null>(null);
  protected readonly busy = signal(false);
  protected readonly error = signal('');

  ngOnInit(): void {
    this.appointmentService.get(Number(this.id())).subscribe({
      next: (a) => {
        // UI check only. The API itself must enforce ownership.
        if (a.patientId !== this.auth.user()?.patientId && !this.auth.isAdmin()) {
          this.error.set('You do not have access to this appointment.');
          return;
        }
        this.appointment.set(a);
      },
      error: (err) => this.error.set(apiErrorMessage(err)),
    });
  }

  protected cancel(appointment: Appointment): void {
    if (!confirm('Cancel this appointment?')) return;
    this.busy.set(true);
    this.error.set('');
    this.appointmentService.cancel(appointment.id).subscribe({
      next: (updated) => {
        this.appointment.set({ ...appointment, status: updated.status });
        this.busy.set(false);
      },
      error: (err) => {
        this.error.set(apiErrorMessage(err));
        this.busy.set(false);
      },
    });
  }
}
