import { DatePipe } from '@angular/common';
import { Component, computed, input } from '@angular/core';

import { Order, orderStatuses } from './order-api';

const steps = orderStatuses.filter((status) => status.value !== 'Cancelled');

/** How far an order has come, and when its status last changed. A cancelled order shows why instead of the steps. */
@Component({
  selector: 'app-order-progress',
  imports: [DatePipe],
  template: `
    @if (reached() >= 0) {
      <ol class="grid grid-cols-4 gap-2" aria-label="Progress">
        @for (step of steps; track step.value; let i = $index) {
          <li [attr.aria-current]="i === reached() ? 'step' : null">
            <span
              class="block h-1.5 rounded-full transition-colors"
              [class]="i <= reached() ? 'bg-forest' : 'bg-line'"
              aria-hidden="true"
            ></span>
            <span
              class="mt-2 block text-sm"
              [class]="i === reached() ? 'font-semibold text-forest' : 'text-muted'"
              >{{ step.label }}</span
            >
          </li>
        }
      </ol>
    }
    <p class="mt-3 text-sm text-muted" aria-live="polite">
      @if (order().statusChangedAt; as changedAt) {
        {{ label() }} {{ finished() ? 'on' : 'since' }}
        {{ changedAt | date: "d MMMM y 'at' h:mm a" }}
      }
    </p>
    @if (order().status === 'Cancelled') {
      <p class="mt-1 wrap-break-word">
        @if (order().cancellationReason; as reason) {
          <span class="font-medium">Reason:</span> {{ reason }}
        } @else {
          No reason was recorded.
        }
      </p>
    }
  `,
})
export class OrderProgress {
  readonly order = input.required<Order>();

  protected readonly steps = steps;
  protected readonly reached = computed(() =>
    steps.findIndex((step) => step.value === this.order().status),
  );
  protected readonly finished = computed(() =>
    ['Delivered', 'Cancelled'].includes(this.order().status),
  );
  protected readonly label = computed(
    () => orderStatuses.find((status) => status.value === this.order().status)!.label,
  );
}
