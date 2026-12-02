import { CurrencyPipe } from '@angular/common';
import { Component, OnInit, computed, inject, input, signal } from '@angular/core';
import { takeUntilDestroyed, toObservable } from '@angular/core/rxjs-interop';
import { Router, RouterLink } from '@angular/router';
import { catchError, of, switchMap, tap } from 'rxjs';
import { APP_CONFIG } from '../../core/config';
import { Doctor, Specialty } from '../../core/models/entities';
import { DoctorService } from '../../core/services/doctor.service';
import { SpecialtyService } from '../../core/services/specialty.service';
import { apiErrorMessage } from '../../core/utils/api-error';

@Component({
  selector: 'app-doctor-list',
  imports: [CurrencyPipe, RouterLink],
  templateUrl: './doctor-list.html',
})
export class DoctorList implements OnInit {
  private readonly doctorService = inject(DoctorService);
  private readonly specialtyService = inject(SpecialtyService);
  private readonly router = inject(Router);

  /** Bound from the ?specialtyId= query parameter. */
  readonly specialtyId = input<string>();

  protected readonly currency = APP_CONFIG.currency;
  protected readonly doctors = signal<Doctor[]>([]);
  protected readonly specialties = signal<Specialty[]>([]);
  protected readonly search = signal('');
  protected readonly loading = signal(true);
  protected readonly error = signal('');
  protected readonly filtered = computed(() => {
    const term = this.search().trim().toLowerCase();
    return this.doctors().filter((d) =>
      `${d.fullName} ${d.qualification} ${d.specialty?.name ?? ''}`.toLowerCase().includes(term),
    );
  });

  constructor() {
    // Reload whenever the specialty filter changes; switchMap drops stale responses.
    toObservable(this.specialtyId)
      .pipe(
        tap(() => {
          this.loading.set(true);
          this.error.set('');
        }),
        switchMap((id) =>
          this.doctorService.getAll(Number(id) || undefined).pipe(
            catchError((err) => {
              this.error.set(apiErrorMessage(err));
              return of<Doctor[]>([]);
            }),
          ),
        ),
        takeUntilDestroyed(),
      )
      .subscribe((list) => {
        this.doctors.set(list);
        this.loading.set(false);
      });
  }

  ngOnInit(): void {
    this.specialtyService.getAll().subscribe({
      next: (list) => this.specialties.set(list),
      error: (err) => this.error.set(apiErrorMessage(err)),
    });
  }

  protected filterBySpecialty(id: string): void {
    this.router.navigate(['/doctors'], { queryParams: { specialtyId: id || null } });
  }
}
