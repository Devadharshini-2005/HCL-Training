import { DatePipe } from '@angular/common';
import { Component, OnInit, inject, signal } from '@angular/core';
import { Patient } from '../../core/models/entities';
import { AuthService } from '../../core/services/auth.service';
import { PatientService } from '../../core/services/patient.service';
import { apiErrorMessage } from '../../core/utils/api-error';
import { ApiDatePipe } from '../../shared/pipes';

@Component({
  selector: 'app-profile',
  imports: [ApiDatePipe, DatePipe],
  templateUrl: './profile.html',
})
export class Profile implements OnInit {
  private readonly patientService = inject(PatientService);
  private readonly auth = inject(AuthService);

  protected readonly patient = signal<Patient | null>(null);
  protected readonly error = signal('');

  ngOnInit(): void {
    const user = this.auth.user();
    if (!user) return;
    this.patientService.get(user.patientId).subscribe({
      next: (patient) => this.patient.set(patient),
      error: (err) => this.error.set(apiErrorMessage(err)),
    });
  }
}
