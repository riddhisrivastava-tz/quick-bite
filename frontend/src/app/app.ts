import { Component, inject } from '@angular/core';
import { RouterLink, RouterLinkActive, RouterOutlet } from '@angular/router';
import { LucidePlus, LucideStore, LucideUserRound, LucideUtensils } from '@lucide/angular';

import { CurrentCustomer } from './customers/current-customer';

@Component({
  selector: 'app-root',
  imports: [
    RouterLink,
    RouterLinkActive,
    RouterOutlet,
    LucidePlus,
    LucideStore,
    LucideUserRound,
    LucideUtensils,
  ],
  templateUrl: './app.html',
  host: { class: 'flex min-h-dvh flex-col' },
})
export class App {
  protected readonly customer = inject(CurrentCustomer).customer;
}
