import { Component, computed, inject, signal } from '@angular/core';
import { Router, RouterLink } from '@angular/router';

import { errorMessage } from '../core/error-message';
import { CurrentCustomer } from '../customers/current-customer';
import { Rupees } from '../shared/rupees';
import { Basket } from './basket';
import { OrderApi } from './order-api';
import { QuantityStepper } from './quantity-stepper';

/** US-10 */
@Component({
  selector: 'app-basket-page',
  imports: [RouterLink, QuantityStepper, Rupees],
  templateUrl: './basket-page.html',
})
export class BasketPage {
  private readonly api = inject(OrderApi);
  private readonly router = inject(Router);

  protected readonly basket = inject(Basket);
  protected readonly customer = inject(CurrentCustomer).customer;
  protected readonly placing = signal(false);
  protected readonly placeError = signal('');

  private readonly delivery = this.api.deliveryFee();
  /** A preview: the API works out the real charge. Null until the fee is known, or if it cannot be loaded. */
  protected readonly charges = computed(() => {
    if (!this.delivery.hasValue()) {
      return null;
    }

    const { fee, freeFrom } = this.delivery.value();
    const subtotal = this.basket.subtotal();
    const deliveryFee = subtotal >= freeFrom ? 0 : fee;
    return { deliveryFee, freeFrom, total: Math.round((subtotal + deliveryFee) * 100) / 100 };
  });

  protected setQuantity(dishId: number, quantity: number) {
    this.placeError.set('');
    this.basket.setQuantity(dishId, quantity);
  }

  protected placeOrder() {
    const customer = this.customer();
    const restaurantId = this.basket.restaurantId();
    if (!customer || !restaurantId || this.placing()) {
      return;
    }

    this.placing.set(true);
    this.placeError.set('');
    const items = this.basket.items().map(({ dishId, quantity }) => ({ dishId, quantity }));

    this.api.place({ customerId: customer.id, restaurantId, items }).subscribe({
      next: (order) => {
        this.basket.clear();
        this.router.navigate(['/orders', order.id]);
      },
      error: (error) => {
        this.placeError.set(errorMessage(error));
        this.placing.set(false);
      },
    });
  }
}
