import { DatePipe } from '@angular/common';
import { Component, DestroyRef, OnInit, inject, signal } from '@angular/core';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { RouterLink } from '@angular/router';
import { catchError, forkJoin, map, of, switchMap } from 'rxjs';
import { Appointment, DashboardSummary } from '../../core/models/entities';
import { AppointmentStatus } from '../../core/models/enums';
import { AppointmentService } from '../../core/services/appointment.service';
import { AuthService } from '../../core/services/auth.service';
import { DashboardService } from '../../core/services/dashboard.service';
import { DoctorService } from '../../core/services/doctor.service';
import { apiErrorMessage } from '../../core/utils/api-error';
import { parseApiDate } from '../../core/utils/date';
import { ApiDatePipe, ModeLabelPipe, StatusLabelPipe } from '../../shared/pipes';

const UPCOMING_LIMIT = 5;

@Component({
  selector: 'app-dashboard',
  imports: [ApiDatePipe, DatePipe, ModeLabelPipe, RouterLink, StatusLabelPipe],
  templateUrl: './dashboard.html',
  styleUrl: './dashboard.css',
})
export class Dashboard implements OnInit {
  private readonly dashboardService = inject(DashboardService);
  private readonly doctorService = inject(DoctorService);
  private readonly appointmentService = inject(AppointmentService);
  private readonly destroyRef = inject(DestroyRef);
  protected readonly auth = inject(AuthService);

  /** `icon` values are SVG path data on a 24x24 grid. */
  protected readonly cards: {
    key: keyof DashboardSummary;
    label: string;
    tone: string;
    icon: string;
  }[] = [
    {
      key: 'patients',
      label: 'Registered Patients',
      tone: 'teal',
      icon: 'M9 11a4 4 0 1 0 0-8 4 4 0 0 0 0 8zM2 21a7 7 0 0 1 14 0M16 3.5a4 4 0 0 1 0 7M18 15a6 6 0 0 1 4 6',
    },
    {
      key: 'doctors',
      label: 'Available Doctors',
      tone: 'blue',
      icon: 'M9 3h6v6h6v6h-6v6H9v-6H3V9h6z',
    },
    {
      key: 'specialties',
      label: 'Specialties',
      tone: 'sky',
      icon: 'M12 20S3 15 3 8.8A4.8 4.8 0 0 1 12 6a4.8 4.8 0 0 1 9 2.8C21 15 12 20 12 20z',
    },
    {
      key: 'todayAppointments',
      label: "Today's Appointments",
      tone: 'slate',
      icon: 'M4 5h16v16H4zM4 10h16M8 3v4M16 3v4M9 15l2 2 4-4',
    },
  ];

  protected readonly actions = [
    {
      title: 'Manage Doctors',
      text: 'Add, edit or deactivate doctors',
      link: '/admin/doctors',
      icon: 'M12 11a4 4 0 1 0 0-8 4 4 0 0 0 0 8zM5 21a7 7 0 0 1 14 0',
    },
    {
      title: 'Manage Availability',
      text: 'Create and remove time slots',
      link: '/admin/slots',
      icon: 'M12 21a9 9 0 1 0 0-18 9 9 0 0 0 0 18zM12 7v5l3 2',
    },
    {
      title: 'View Appointments',
      text: 'Complete or cancel bookings',
      link: '/admin/appointments',
      icon: 'M4 5h16v16H4zM4 10h16M8 3v4M16 3v4',
    },
    {
      title: 'Manage Specialties',
      text: 'Organise medical departments',
      link: '/admin/specialties',
      icon: 'M4 4h7v7H4zM13 4h7v7h-7zM4 13h7v7H4zM13 13h7v7h-7z',
    },
  ];

  protected readonly summary = signal<DashboardSummary | null>(null);
  protected readonly summaryError = signal('');
  /** null while loading. */
  protected readonly upcoming = signal<Appointment[] | null>(null);
  protected readonly upcomingError = signal('');
  protected readonly partial = signal(false);

  ngOnInit(): void {
    this.loadSummary();
    this.loadUpcoming();
  }

  protected loadSummary(): void {
    this.summaryError.set('');
    this.dashboardService
      .summary()
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        next: (summary) => this.summary.set(summary),
        error: (err) => this.summaryError.set(apiErrorMessage(err)),
      });
  }

  /**
   * The API has no "all appointments" endpoint, so this asks for each active
   * doctor's appointments and merges the results.
   */
  protected loadUpcoming(): void {
    this.upcoming.set(null);
    this.upcomingError.set('');
    this.partial.set(false);

    this.doctorService
      .getAll()
      .pipe(
        switchMap((doctors) => {
          if (!doctors.length) return of<Appointment[]>([]);
          let firstError: unknown;
          const requests = doctors.map((doctor) =>
            this.appointmentService.forDoctor(doctor.id).pipe(
              // This endpoint omits the doctor, so attach the one already loaded.
              map((list) => list.map((a): Appointment => ({ ...a, doctor }))),
              catchError((err) => {
                firstError ??= err;
                return of(null);
              }),
            ),
          );
          return forkJoin(requests).pipe(
            map((results) => {
              const loaded = results.filter((list) => list !== null);
              if (!loaded.length) throw firstError;
              this.partial.set(loaded.length < results.length);
              return loaded.flat();
            }),
          );
        }),
        takeUntilDestroyed(this.destroyRef),
      )
      .subscribe({
        next: (appointments) => this.upcoming.set(this.nextBooked(appointments)),
        error: (err) => this.upcomingError.set(apiErrorMessage(err)),
      });
  }

  protected initials(name: string | undefined): string {
    const words = (name ?? '').trim().split(/\s+/);
    return words.slice(0, 2).map((w) => w.charAt(0).toUpperCase()).join('') || '?';
  }

  private nextBooked(appointments: Appointment[]): Appointment[] {
    const now = Date.now();
    const time = (a: Appointment) => parseApiDate(a.appointmentDate).getTime();
    return appointments
      .filter((a) => a.status === AppointmentStatus.Booked && time(a) >= now)
      .sort((a, b) => time(a) - time(b))
      .slice(0, UPCOMING_LIMIT);
  }
}