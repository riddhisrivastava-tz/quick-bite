import { Component, computed, input } from '@angular/core';

import { orderStatuses, OrderStatus } from './order-api';

const colours: Record<OrderStatus, string> = {
  Placed: 'bg-placed text-placed-ink',
  Preparing: 'bg-preparing text-preparing-ink',
  OutForDelivery: 'bg-delivering text-delivering-ink',
  Delivered: 'bg-delivered text-delivered-ink',
  Cancelled: 'bg-cancelled text-cancelled-ink',
};

@Component({
  selector: 'app-status-badge',
  template: `<span class="badge whitespace-nowrap" [class]="colours[status()]">{{
    label()
  }}</span>`,
})
export class StatusBadge {
  readonly status = input.required<OrderStatus>();
  protected readonly colours = colours;
  protected readonly label = computed(
    () => orderStatuses.find((option) => option.value === this.status())!.label,
  );
}
