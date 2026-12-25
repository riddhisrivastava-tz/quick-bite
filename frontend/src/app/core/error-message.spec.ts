import { HttpErrorResponse } from '@angular/common/http';

import { errorMessage } from './error-message';

describe('errorMessage', () => {
  it("uses the API's own message", () => {
    const error = new HttpErrorResponse({
      status: 404,
      error: { detail: 'Restaurant 9 was not found.' },
    });
    expect(errorMessage(error)).toBe('Restaurant 9 was not found.');
  });

  it('lists every validation message', () => {
    const error = new HttpErrorResponse({
      status: 400,
      error: { errors: { Name: ['Name is required.'], City: ['City is required.'] } },
    });
    expect(errorMessage(error)).toBe('Name is required. City is required.');
  });

  it('explains when the API cannot be reached', () => {
    expect(errorMessage(new HttpErrorResponse({ status: 0 }))).toContain('could not be reached');
    expect(errorMessage(new HttpErrorResponse({ status: 500, error: '' }))).toContain(
      'could not be reached',
    );
  });
});
