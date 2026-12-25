import { FormControl, Validators } from '@angular/forms';

/** A text box that must be filled in. The API checks the same rules again; this just answers faster. */
export const requiredText = (maxLength: number) =>
  new FormControl('', {
    nonNullable: true,
    validators: [Validators.required, Validators.pattern(/\S/), Validators.maxLength(maxLength)],
  });
