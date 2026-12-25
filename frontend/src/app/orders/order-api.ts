import { HttpClient, httpResource } from '@angular/common/http';
import { inject, Injectable } from '@angular/core';
import { map } from 'rxjs';

import { PagedResult } from '../core/paged-result';

export const orderStatuses = [
  { value: 'Placed', label: 'Placed' },
  { value: 'Preparing', label: 'Preparing' },
  { value: 'OutForDelivery', label: 'Out for delivery' },
  { value: 'Delivered', label: 'Delivered' },
  { value: 'Cancelled', label: 'Cancelled' },
] as const;

export type OrderStatus = (typeof orderStatuses)[number]['value'];

export interface NewOrder {
  customerId: number;
  restaurantId: number;
  items: { dishId: number; quantity: number }[];
}

export interface Order {
  id: number;
  status: OrderStatus;
  placedAt: string;
  customerId: number;
  customerName: string;
  restaurantId: number;
  restaurantName: string;
  lines: {
    dishId: number;
    dishName: string;
    unitPrice: number;
    quantity: number;
    lineTotal: number;
  }[];
  subtotal: number;
  deliveryFee: number;
  total: number;
}

/** One line of the order history. */
export interface OrderSummary {
  id: number;
  restaurantId: number;
  restaurantName: string;
  dishCount: number;
  total: number;
  status: OrderStatus;
  placedAt: string;
}

export interface OrderHistorySearch {
  status?: OrderStatus;
  page: number;
  pageSize: number;
}

@Injectable({ providedIn: 'root' })
export class OrderApi {
  private readonly http = inject(HttpClient);

  /** US-10 */
  place(order: NewOrder) {
    return this.http.post<Order>('/api/orders', order);
  }

  /** US-11 */
  details(id: () => string) {
    return httpResource<Order>(() => `/api/orders/${encodeURIComponent(id())}`);
  }

  /** US-11, for code that needs the order once instead of showing it. */
  find(id: number) {
    return this.http.get<Order>(`/api/orders/${id}`);
  }

  /** US-12. Loads nothing until the customer is known. */
  history(customerId: () => number | undefined, search: () => OrderHistorySearch) {
    return httpResource<PagedResult<OrderSummary>>(() => {
      const id = customerId();
      const { status, page, pageSize } = search();
      return id === undefined
        ? undefined
        : {
            url: `/api/customers/${id}/orders`,
            params: { ...(status ? { status } : {}), page, pageSize },
          };
    });
  }

  /** The customer's newest order, or undefined if there is none. Fails if the customer does not exist. */
  latest(customerId: number) {
    return this.http
      .get<PagedResult<OrderSummary>>(`/api/customers/${customerId}/orders`, {
        params: { pageSize: 1 },
      })
      .pipe(map((orders) => orders.items.at(0)));
  }
}
