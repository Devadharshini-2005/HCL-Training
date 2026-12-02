import { Component, OnInit, inject, signal } from '@angular/core';
import { RouterLink } from '@angular/router';
import { Specialty } from '../../core/models/entities';
import { SpecialtyService } from '../../core/services/specialty.service';
import { apiErrorMessage } from '../../core/utils/api-error';

@Component({
  selector: 'app-specialty-list',
  imports: [RouterLink],
  templateUrl: './specialty-list.html',
})
export class SpecialtyList implements OnInit {
  private readonly specialtyService = inject(SpecialtyService);

  protected readonly specialties = signal<Specialty[]>([]);
  protected readonly loading = signal(true);
  protected readonly error = signal('');

  ngOnInit(): void {
    this.specialtyService.getAll().subscribe({
      next: (list) => {
        this.specialties.set(list);
        this.loading.set(false);
      },
      error: (err) => {
        this.error.set(apiErrorMessage(err));
        this.loading.set(false);
      },
    });
  }

  protected activeDoctors(specialty: Specialty): number {
    return (specialty.doctors ?? []).filter((doctor) => doctor?.isActive).length;
  }
}
