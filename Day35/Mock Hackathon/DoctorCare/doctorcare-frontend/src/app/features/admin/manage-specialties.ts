import { Component, OnInit, inject, signal } from '@angular/core';
import { NonNullableFormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { Specialty } from '../../core/models/entities';
import { SpecialtyService } from '../../core/services/specialty.service';
import { apiErrorMessage } from '../../core/utils/api-error';
import { fieldError, notBlank, optional } from '../../shared/forms';

@Component({
  selector: 'app-manage-specialties',
  imports: [ReactiveFormsModule],
  templateUrl: './manage-specialties.html',
})
export class ManageSpecialties implements OnInit {
  private readonly specialtyService = inject(SpecialtyService);

  protected readonly fieldError = fieldError;
  protected readonly specialties = signal<Specialty[]>([]);
  protected readonly editingId = signal<number | null>(null);
  protected readonly saving = signal(false);
  protected readonly error = signal('');
  protected readonly form = inject(NonNullableFormBuilder).group({
    name: ['', [notBlank, Validators.maxLength(100)]],
    description: ['', [Validators.maxLength(500)]],
  });

  ngOnInit(): void {
    this.load();
  }

  protected edit(id: number): void {
    this.error.set('');
    this.specialtyService.get(id).subscribe({
      next: (s) => {
        this.editingId.set(s.id);
        this.form.reset({ name: s.name, description: s.description ?? '' });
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
    const request = { name: value.name.trim(), description: optional(value.description) };
    const id = this.editingId();
    this.saving.set(true);
    this.error.set('');
    const call = id
      ? this.specialtyService.update(id, request)
      : this.specialtyService.create(request);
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

  protected remove(specialty: Specialty): void {
    if (!confirm(`Delete "${specialty.name}"?`)) return;
    this.error.set('');
    this.specialtyService.delete(specialty.id).subscribe({
      next: () => {
        if (this.editingId() === specialty.id) this.reset();
        this.load();
      },
      error: (err) => this.error.set(apiErrorMessage(err)),
    });
  }

  private load(): void {
    this.specialtyService.getAll().subscribe({
      next: (list) => this.specialties.set(list),
      error: (err) => this.error.set(apiErrorMessage(err)),
    });
  }
}
