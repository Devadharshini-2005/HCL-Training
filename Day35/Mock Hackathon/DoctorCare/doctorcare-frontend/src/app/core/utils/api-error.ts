import { HttpErrorResponse } from '@angular/common/http';

/** Turns the API's error shapes into one readable message. */
export function apiErrorMessage(error: unknown): string {
  if (!(error instanceof HttpErrorResponse)) return 'Something went wrong. Please try again.';

  if (error.status === 0) return 'Cannot reach the server. Check that the API is running.';

  // { message: "..." } from the controllers
  const body = error.error;
  if (body?.message) return body.message;

  // ASP.NET Core validation problem: { errors: { Field: ["..."] } }
  if (body?.errors) return Object.values(body.errors as Record<string, string[]>).flat().join(' ');

  if (error.status === 404) return 'The requested record was not found.';
  if (error.status >= 500) {
    return 'Server error. Check that the API is running and look at its console log.';
  }
  return body?.title ?? 'The server sent an unexpected response.';
}
