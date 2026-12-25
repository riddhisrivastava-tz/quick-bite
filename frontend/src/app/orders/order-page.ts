import { DatePipe } from '@angular/common';
import { Component, inject, input, signal } from '@angular/core';
import { RouterLink } from '@angular/router';
import { LucideArrowLeft } from '@lucide/angular';

import { errorMessage } from '../core/error-message';
import { LoadError } from '../shared/load-error';
import { CancelForm } from './cancel-form';
import { OrderApi } from './order-api';
import { OrderProgress } from './order-progress';
import { Receipt } from './receipt';
import { StatusBadge } from './status-badge';

/** US-11, US-14 and US-16: the customer follows an order, and can cancel it while it is Placed. */
@Component({
  selector: 'app-order-page',
  imports: [
    CancelForm,
    DatePipe,
    RouterLink,
    LucideArrowLeft,
    LoadError,
    OrderProgress,
    Receipt,
    StatusBadge,
  ],
  templateUrl: './order-page.html',
})
export class OrderPage {
  private readonly api = inject(OrderApi);

  /** Filled from the URL: /orders/:id */
  readonly id = input.required<string>();

  protected readonly order = this.api.details(this.id);
  protected readonly confirming = signal(false);
  protected readonly cancelling = signal(false);
  protected readonly cancelError = signal('');

  protected cancel(id: number, reason: string) {
    this.cancelling.set(true);
    this.cancelError.set('');

    this.api.cancel(id, reason).subscribe({
      next: (change) => {
        this.order.update(
          (order) =>
            order && {
              ...order,
              ...change,
              cancellationReason: reason,
              cancelledAt: change.statusChangedAt,
            },
        );
        this.finish();
      },
      error: (error) => {
        this.cancelError.set(errorMessage(error));
        this.finish();
        // It was probably refused because the restaurant has started, so show where the order is now.
        this.order.reload();
      },
    });
  }

  private finish() {
    this.confirming.set(false);
    this.cancelling.set(false);
  }
}
