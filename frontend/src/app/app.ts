import { Component, inject } from '@angular/core';
import { RouterLink, RouterLinkActive, RouterOutlet } from '@angular/router';
import {
  LucidePlus,
  LucideShoppingBasket,
  LucideStore,
  LucideUserRound,
  LucideUtensils,
} from '@lucide/angular';

import { CurrentCustomer } from './customers/current-customer';
import { Basket } from './orders/basket';

@Component({
  selector: 'app-root',
  imports: [
    RouterLink,
    RouterLinkActive,
    RouterOutlet,
    LucidePlus,
    LucideShoppingBasket,
    LucideStore,
    LucideUserRound,
    LucideUtensils,
  ],
  templateUrl: './app.html',
  host: { class: 'flex min-h-dvh flex-col' },
})
export class App {
  protected readonly basketCount = inject(Basket).count;
  protected readonly customer = inject(CurrentCustomer).customer;
}
