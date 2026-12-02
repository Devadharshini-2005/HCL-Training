import { AbstractControl, ValidationErrors } from '@angular/forms';

/** Matches C# [Required], which also rejects whitespace-only strings. */
export function notBlank(control: AbstractControl): ValidationErrors | null {
  return String(control.value ?? '').trim() ? null : { required: true };
}

/** Error text for a control, shown only after the user has touched it. */
export function fieldError(control: AbstractControl, label: string): string {
  const errors = control.errors;
  if (!errors || !control.touched) return '';
  if (errors['required']) return `${label} is required.`;
  if (errors['email']) return 'Enter a valid email address.';
  if (errors['minlength']) return `${label} needs at least ${errors['minlength'].requiredLength} characters.`;
  if (errors['maxlength']) return `${label} allows at most ${errors['maxlength'].requiredLength} characters.`;
  if (errors['min']) return `${label} must be at least ${errors['min'].min}.`;
  if (errors['max']) return `${label} must be at most ${errors['max'].max}.`;
  if (errors['pattern']) return `${label} must be a whole number.`;
  return `${label} is invalid.`;
}

/** Optional text fields are sent as null when left empty. */
export function optional(value: string): string | null {
  return value.trim() || null;
}
