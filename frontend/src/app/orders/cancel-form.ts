import { afterNextRender, Component, ElementRef, input, output, viewChild } from '@angular/core';
import { ReactiveFormsModule } from '@angular/forms';

import { requiredText } from '../core/form-rules';

/** US-16: asks why, which also gives the customer a chance to change their mind. */
@Component({
  selector: 'app-cancel-form',
  imports: [ReactiveFormsModule],
  template: `
    <form class="card px-5 py-5 sm:px-6" novalidate (submit)="$event.preventDefault(); submit()">
      <label for="cancel-reason" class="field-label">Why are you cancelling?</label>
      <textarea
        #box
        id="cancel-reason"
        class="field"
        rows="2"
        [formControl]="reason"
        aria-describedby="cancel-reason-error"
        [attr.aria-invalid]="reason.touched && reason.invalid"
      ></textarea>
      <p id="cancel-reason-error" class="field-error" role="alert">
        @if (reason.touched && reason.invalid) {
          {{
            reason.hasError('maxlength')
              ? 'Use 250 characters or fewer.'
              : 'Say why you are cancelling.'
          }}
        }
      </p>
      <p class="mt-3 text-sm text-muted">
        The restaurant sees your reason. A cancelled order cannot be brought back.
      </p>
      <div class="mt-4 flex flex-wrap gap-2">
        <button class="btn btn-danger" [disabled]="saving()">Cancel this order</button>
        <button
          type="button"
          class="btn btn-outline"
          [disabled]="saving()"
          (click)="dismissed.emit()"
        >
          Keep order
        </button>
      </div>
    </form>
  `,
})
export class CancelForm {
  readonly saving = input(false);
  /** The reason, trimmed. */
  readonly confirmed = output<string>();
  readonly dismissed = output();

  private readonly box = viewChild.required<ElementRef<HTMLTextAreaElement>>('box');
  protected readonly reason = requiredText(250);

  constructor() {
    afterNextRender(() => this.box().nativeElement.focus());
  }

  protected submit() {
    this.reason.markAsTouched();
    if (this.reason.valid && !this.saving()) {
      this.confirmed.emit(this.reason.value.trim());
    }
  }
}
