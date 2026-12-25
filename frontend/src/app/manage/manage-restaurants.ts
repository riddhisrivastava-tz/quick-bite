import { Component, inject, linkedSignal, signal } from '@angular/core';
import { RouterLink } from '@angular/router';

import { errorMessage } from '../core/error-message';
import { RestaurantApi, RestaurantSummary } from '../restaurants/restaurant-api';
import { restaurantLook } from '../restaurants/restaurant-look';
import { LoadError } from '../shared/load-error';
import { Pagination } from '../shared/pagination';
import { Switch } from '../shared/switch';
import { FindOrder } from './find-order';

/** US-04. There is no login, so this lists every restaurant. */
@Component({
  selector: 'app-manage-restaurants',
  imports: [FindOrder, RouterLink, LoadError, Pagination, Switch],
  templateUrl: './manage-restaurants.html',
})
export class ManageRestaurants {
  private readonly api = inject(RestaurantApi);

  protected readonly look = restaurantLook;
  protected readonly page = signal(1);
  protected readonly restaurants = this.api.list(() => ({ page: this.page(), pageSize: 10 }));
  /** The rows on screen. A copy, so one row can be updated without loading the whole list again. */
  protected readonly rows = linkedSignal(() =>
    this.restaurants.hasValue() ? this.restaurants.value().items : [],
  );

  protected readonly savingId = signal<number | null>(null);
  protected readonly saveError = signal('');

  protected toggle(restaurant: RestaurantSummary) {
    const isOpen = !restaurant.isOpen;
    this.savingId.set(restaurant.id);
    this.saveError.set('');

    this.api.setOpen(restaurant.id, isOpen).subscribe({
      next: () => {
        this.rows.update((rows) =>
          rows.map((row) => (row.id === restaurant.id ? { ...row, isOpen } : row)),
        );
        this.savingId.set(null);
      },
      error: (error) => {
        this.saveError.set(`${restaurant.name} was not changed. ${errorMessage(error)}`);
        this.savingId.set(null);
      },
    });
  }
}
