import { Component, inject, signal } from '@angular/core';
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
