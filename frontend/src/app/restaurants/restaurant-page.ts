import { DatePipe } from '@angular/common';
import { Component, inject, input } from '@angular/core';
import { RouterLink } from '@angular/router';
import { LucideArrowLeft, LucideCalendar, LucideMapPin, LucideUtensils } from '@lucide/angular';

import { Menu } from '../dishes/menu';
import { LoadError } from '../shared/load-error';
import { OpenBadge } from '../shared/open-badge';
import { RestaurantApi } from './restaurant-api';
import { restaurantLook } from './restaurant-look';

/** US-03, with the menu (US-08) below. */
@Component({
  selector: 'app-restaurant-page',
  imports: [
    DatePipe,
    RouterLink,
    LucideArrowLeft,
    LucideCalendar,
    LucideMapPin,
    LucideUtensils,
    LoadError,
    Menu,
    OpenBadge,
  ],
  templateUrl: './restaurant-page.html',
})
export class RestaurantPage {
  /** Filled from the URL: /restaurants/:id */
  readonly id = input.required<string>();

  protected readonly look = restaurantLook;
  protected readonly restaurant = inject(RestaurantApi).details(() => this.id());
}
