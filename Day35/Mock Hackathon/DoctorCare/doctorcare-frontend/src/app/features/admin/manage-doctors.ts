import { CurrencyPipe } from '@angular/common';
import { Component, OnInit, inject, signal } from '@angular/core';
import { NonNullableFormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { RouterLink } from '@angular/router';
import { APP_CONFIG } from '../../core/config';
import { Doctor, Specialty } from '../../core/models/entities';
import { DoctorService } from '../../core/services/doctor.service';
import { SpecialtyService } from '../../core/services/specialty.service';
import { apiErrorMessage } from '../../core/utils/api-error';
import { fieldError, notBlank, optional } from '../../shared/forms';

@Component({
  selector: 'app-manage-doctors',
  imports: [CurrencyPipe, ReactiveFormsModule, RouterLink],
  templateUrl: './manage-doctors.html',
})
export class ManageDoctors implements OnInit {
  private readonly doctorService = inject(DoctorService);
  private readonly specialtyService = inject(SpecialtyService);

  protected readonly currency = APP_CONFIG.currency;
  protected readonly fieldError = fieldError;
  protected readonly doctors = signal<Doctor[]>([]);
  protected readonly specialties = signal<Specialty[]>([]);
  protected readonly editingId = signal<number | null>(null);
  protected readonly saving = signal(false);
  protected readonly error = signal('');
  protected readonly form = inject(NonNullableFormBuilder).group({
    fullName: ['', [notBlank, Validators.maxLength(100)]],
    email: ['', [Validators.required, Validators.email, Validators.maxLength(200)]],
    phone: ['', [Validators.maxLength(20)]],
    qualification: ['', [notBlank, Validators.maxLength(150)]],
    experienceYears: [0, [Validators.required, Validators.min(0), Validators.max(70), Validators.pattern(/^\d+$/)]],
    consultationFee: [0, [Validators.required, Validators.min(0), Validators.max(100000)]],
    specialtyId: [0, [Validators.min(1)]],
  });

  ngOnInit(): void {
    this.load();
    this.specialtyService.getAll().subscribe({
      next: (list) => this.specialties.set(list),
      error: (err) => this.error.set(apiErrorMessage(err)),
    });
  }

  protected edit(id: number): void {
    this.error.set('');
    this.doctorService.get(id).subscribe({
      next: (d) => {
        this.editingId.set(d.id);
        this.form.reset({
          fullName: d.fullName,
          email: d.email,
          phone: d.phone ?? '',
          qualification: d.qualification,
          experienceYears: d.experienceYears,
          consultationFee: d.consultationFee,
          specialtyId: d.specialtyId,
        });
        window.scrollTo({ top: 0, behavior: 'smooth' });
      },
      error: (err) => this.error.set(apiErrorMessage(err)),
    });
  }

  protected reset(): void {
    this.editingId.set(null);
    this.form.reset();
  }

  protected save(): void {
    if (this.form.invalid) {
      this.form.markAllAsTouched();
      return;
    }
    const value = this.form.getRawValue();
    const request = {
      ...value,
      // The API compares emails before lower-casing them, so normalise here.
      email: value.email.trim().toLowerCase(),
      phone: optional(value.phone),
      qualification: value.qualification.trim(),
    };
    const id = this.editingId();
    this.saving.set(true);
    this.error.set('');
    const call = id ? this.doctorService.update(id, request) : this.doctorService.create(request);
    call.subscribe({
      next: () => {
        this.saving.set(false);
        this.reset();
        this.load();
      },
      error: (err) => {
        this.error.set(apiErrorMessage(err));
        this.saving.set(false);
      },
    });
  }

  protected deactivate(doctor: Doctor): void {
    if (!confirm(`Deactivate ${doctor.fullName}? The app cannot reactivate a doctor.`)) return;
    this.error.set('');
    this.doctorService.deactivate(doctor.id).subscribe({
      next: () => {
        if (this.editingId() === doctor.id) this.reset();
        this.load();
      },
      error: (err) => this.error.set(apiErrorMessage(err)),
    });
  }

  private load(): void {
    this.doctorService.getAll().subscribe({
      next: (list) => this.doctors.set(list),
      error: (err) => this.error.set(apiErrorMessage(err)),
    });
  }
}
