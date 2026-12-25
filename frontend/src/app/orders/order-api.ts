import { HttpClient, httpResource } from '@angular/common/http';
import { inject, Injectable } from '@angular/core';

export type OrderStatus = 'Placed' | 'Preparing' | 'OutForDelivery' | 'Delivered' | 'Cancelled';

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
}
