import { HttpErrorResponse } from '@angular/common/http';

/** The parts of the API's ProblemDetails that we show. */
interface Problem {
  detail?: string;
  errors?: Record<string, string[]>;
}

/** Turns a failed request into a sentence for the user, using the API's own message when it sent one. */
export function errorMessage(error: unknown): string {
  if (error instanceof HttpErrorResponse) {
    const problem = error.error as Problem | null;

    if (problem?.errors) {
      return Object.values(problem.errors).flat().join(' ');
    }
    if (problem?.detail) {
      return problem.detail;
    }
  }

  return 'QuickBite could not be reached. Check that the API is running, then try again.';
}
