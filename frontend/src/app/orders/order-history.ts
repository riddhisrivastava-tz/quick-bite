import { DatePipe } from '@angular/common';
import { Component, computed, inject, input } from '@angular/core';
import { Router, RouterLink } from '@angular/router';

import { CurrentCustomer } from '../customers/current-customer';
import { restaurantLook } from '../restaurants/restaurant-look';
import { LoadError } from '../shared/load-error';
import { Pagination } from '../shared/pagination';
import { Rupees } from '../shared/rupees';
import { OrderApi, orderStatuses } from './order-api';
import { StatusBadge } from './status-badge';

/** US-12, for the customer this browser remembers. The filter lives in the URL: ?status=Placed&page=2 */
@Component({
  selector: 'app-order-history',
  imports: [DatePipe, RouterLink, LoadError, Pagination, Rupees, StatusBadge],
  templateUrl: './order-history.html',
})
export class OrderHistory {
  private readonly router = inject(Router);

  readonly status = input<string>();
  readonly page = input<string>();

  protected readonly look = restaurantLook;
  protected readonly statuses = orderStatuses;
  protected readonly current = inject(CurrentCustomer);
  protected readonly customer = this.current.customer;
  protected readonly selectedStatus = computed(
    () => orderStatuses.find((option) => option.value === this.status())?.value,
  );

  protected readonly orders = inject(OrderApi).history(
    () => this.customer()?.id,
    () => ({
      status: this.selectedStatus(),
      page: Math.max(1, Math.trunc(Number(this.page())) || 1),
      pageSize: 10,
    }),
  );

  protected filter(status: string) {
    this.navigate({ status: status || null, page: null });
  }

  protected goToPage(page: number) {
    this.navigate({ page });
  }

  private navigate(queryParams: object) {
    this.router.navigate([], { queryParams, queryParamsHandling: 'merge' });
  }
}
