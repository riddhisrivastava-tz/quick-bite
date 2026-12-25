import { Component, computed, input, output } from '@angular/core';

import { errorMessage } from '../core/error-message';

/** Shown when a page's data could not be loaded. */
@Component({
  selector: 'app-load-error',
  template: `
    <div role="alert" class="alert-error flex flex-wrap items-center justify-between gap-4">
      <p>{{ message() }}</p>
      <button type="button" class="btn btn-outline" (click)="retry.emit()">Try again</button>
    </div>
  `,
})
export class LoadError {
  readonly error = input.required<unknown>();
  readonly retry = output();
  protected readonly message = computed(() => errorMessage(this.error()));
}
