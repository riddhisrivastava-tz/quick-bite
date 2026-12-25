import { DatePipe } from '@angular/common';
import { Component, inject, input, signal } from '@angular/core';
import { RouterLink } from '@angular/router';
import { LucideArrowLeft } from '@lucide/angular';

import { errorMessage } from '../core/error-message';
import { OrderApi, OrderStatus } from '../orders/order-api';
import { OrderProgress } from '../orders/order-progress';
import { Receipt } from '../orders/receipt';
import { StatusBadge } from '../orders/status-badge';
import { LoadError } from '../shared/load-error';

/** The button for each status. Delivered and Cancelled are final, so they have none. */
const nextSteps: Partial<Record<OrderStatus, { status: OrderStatus; action: string }>> = {
  Placed: { status: 'Preparing', action: 'Start preparing' },
  Preparing: { status: 'OutForDelivery', action: 'Send out for delivery' },
  OutForDelivery: { status: 'Delivered', action: 'Mark as delivered' },
};

/** US-13: the restaurant moves an order one step forward. */
@Component({
  selector: 'app-manage-order',
  imports: [DatePipe, RouterLink, LucideArrowLeft, LoadError, OrderProgress, Receipt, StatusBadge],
  templateUrl: './manage-order.html',
})
export class ManageOrder {
  private readonly api = inject(OrderApi);

  /** Filled from the URL: /manage/orders/:id */
  readonly id = input.required<string>();

  protected readonly nextSteps = nextSteps;
  protected readonly order = this.api.details(this.id);
  protected readonly saving = signal(false);
  protected readonly saveError = signal('');

  protected moveTo(id: number, status: OrderStatus) {
    this.saving.set(true);
    this.saveError.set('');

    this.api.moveTo(id, status).subscribe({
      next: (change) => {
        this.order.update((order) => order && { ...order, ...change });
        this.saving.set(false);
      },
      error: (error) => {
        this.saveError.set(errorMessage(error));
        this.saving.set(false);
        // It was probably refused because the customer has cancelled, so show where the order is now.
        this.order.reload();
      },
    });
  }
}
