import { Component, input } from '@angular/core';

import { OrderStatus } from './order-api';

const looks: Record<OrderStatus, { label: string; colours: string }> = {
  Placed: { label: 'Placed', colours: 'bg-placed text-placed-ink' },
  Preparing: { label: 'Preparing', colours: 'bg-preparing text-preparing-ink' },
  OutForDelivery: { label: 'Out for delivery', colours: 'bg-delivering text-delivering-ink' },
  Delivered: { label: 'Delivered', colours: 'bg-delivered text-delivered-ink' },
  Cancelled: { label: 'Cancelled', colours: 'bg-cancelled text-cancelled-ink' },
};

@Component({
  selector: 'app-status-badge',
  template: `<span class="badge" [class]="looks[status()].colours">{{
    looks[status()].label
  }}</span>`,
})
export class StatusBadge {
  readonly status = input.required<OrderStatus>();
  protected readonly looks = looks;
}
