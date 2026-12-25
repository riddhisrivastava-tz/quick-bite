import { Component, inject, signal } from '@angular/core';
import { Router } from '@angular/router';

/** Opens an order by its number, because no story asks for a list of a restaurant's orders. */
@Component({
  selector: 'app-find-order',
  template: `
    <form class="mt-6" novalidate (submit)="$event.preventDefault(); open(box.value)">
      <label for="order-number" class="field-label">Update an order: enter its number</label>
      <div class="flex gap-2">
        <input
          #box
          id="order-number"
          class="field max-w-40"
          inputmode="numeric"
          autocomplete="off"
          aria-describedby="order-number-error"
          [attr.aria-invalid]="!!problem()"
        />
        <button class="btn btn-primary">Open order</button>
      </div>
      <p id="order-number-error" class="field-error" role="alert">{{ problem() }}</p>
    </form>
  `,
})
export class FindOrder {
  private readonly router = inject(Router);

  protected readonly problem = signal('');

  protected open(text: string) {
    // Up to 9 digits, which always fits the API's number type.
    if (!/^\s*[0-9]{1,9}\s*$/.test(text)) {
      this.problem.set('Enter a number, such as 1.');
      return;
    }

    this.router.navigate(['/manage/orders', Number(text)]);
  }
}
