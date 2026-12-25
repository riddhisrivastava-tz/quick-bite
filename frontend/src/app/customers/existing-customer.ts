import { Component, inject, signal } from '@angular/core';
import { map, of, switchMap } from 'rxjs';

import { errorMessage } from '../core/error-message';
import { OrderApi } from '../orders/order-api';
import { CurrentCustomer } from './current-customer';

/**
 * Switches this browser to somebody who signed up before.
 * No endpoint fetches a customer, so the number is checked with the order history,
 * and the name comes from their latest order if there is one.
 */
@Component({
  selector: 'app-existing-customer',
  template: `
    <form class="mt-8" novalidate (submit)="$event.preventDefault(); find(box.value)">
      <label for="customer-number" class="field-label"
        >Already signed up? Enter your customer number</label
      >
      <div class="flex gap-2">
        <input
          #box
          id="customer-number"
          class="field max-w-40"
          inputmode="numeric"
          autocomplete="off"
          aria-describedby="customer-number-error"
          [attr.aria-invalid]="!!problem()"
        />
        <button class="btn btn-outline" [disabled]="checking()">Continue</button>
      </div>
      <p id="customer-number-error" class="field-error" role="alert">{{ problem() }}</p>
    </form>
  `,
})
export class ExistingCustomer {
  private readonly orders = inject(OrderApi);
  private readonly current = inject(CurrentCustomer);

  protected readonly checking = signal(false);
  protected readonly problem = signal('');

  protected find(text: string) {
    // Up to 9 digits, which always fits the API's number type.
    if (!/^\s*[0-9]{1,9}\s*$/.test(text)) {
      this.problem.set('Enter a number, such as 1.');
      return;
    }

    const id = Number(text);
    this.checking.set(true);
    this.problem.set('');

    this.orders
      .latest(id)
      .pipe(
        switchMap((order) =>
          order
            ? this.orders.find(order.id).pipe(map((details) => details.customerName))
            : of(`Customer ${id}`),
        ),
      )
      .subscribe({
        next: (fullName) => this.current.remember({ id, fullName }),
        error: (error) => {
          this.problem.set(errorMessage(error));
          this.checking.set(false);
        },
      });
  }
}
