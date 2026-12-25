import { Component, inject, input, linkedSignal, signal } from '@angular/core';
import { RouterLink } from '@angular/router';
import { LucideArrowLeft, LucidePlus } from '@lucide/angular';

import { errorMessage } from '../core/error-message';
import { categoryLabel, Dish, DishApi } from '../dishes/dish-api';
import { VegetarianMark } from '../dishes/vegetarian-mark';
import { RestaurantApi } from '../restaurants/restaurant-api';
import { LoadError } from '../shared/load-error';
import { Pagination } from '../shared/pagination';
import { Rupees } from '../shared/rupees';
import { Switch } from '../shared/switch';
import { DishForm } from './dish-form';

/** US-05 to US-07: the restaurant manager's view of the menu. */
@Component({
  selector: 'app-manage-menu',
  imports: [
    RouterLink,
    LucideArrowLeft,
    LucidePlus,
    DishForm,
    LoadError,
    Pagination,
    Rupees,
    Switch,
    VegetarianMark,
  ],
  templateUrl: './manage-menu.html',
})
export class ManageMenu {
  /** Filled from the URL: /manage/restaurants/:id */
  readonly id = input.required<string>();

  private readonly api = inject(DishApi);

  protected readonly categoryLabel = categoryLabel;
  protected readonly restaurant = inject(RestaurantApi).details(this.id);
  protected readonly page = signal(1);
  protected readonly menu = this.api.menu(this.id, () => ({ page: this.page(), pageSize: 10 }));
  /** The rows on screen. A copy, so one row can be updated without loading the whole menu again. */
  protected readonly rows = linkedSignal(() =>
    this.menu.hasValue() ? this.menu.value().items : [],
  );

  /** Which form is open: the new dish form, the form of one dish, or none. */
  protected readonly editing = signal<'new' | number | null>(null);
  protected readonly savingId = signal<number | null>(null);
  protected readonly saveError = signal('');
  protected readonly message = signal('');

  protected open(form: 'new' | number) {
    this.message.set('');
    this.editing.set(form);
  }

  protected goToPage(page: number) {
    this.editing.set(null);
    this.page.set(page);
  }

  protected saved(name: string) {
    this.message.set(this.editing() === 'new' ? `${name} was added.` : `${name} was saved.`);
    this.editing.set(null);
    this.menu.reload();
  }

  protected toggle(dish: Dish) {
    const isAvailable = !dish.isAvailable;
    this.savingId.set(dish.id);
    this.saveError.set('');
    this.message.set('');

    this.api.setAvailable(this.id(), dish.id, isAvailable).subscribe({
      next: () => {
        this.rows.update((rows) =>
          rows.map((row) => (row.id === dish.id ? { ...row, isAvailable } : row)),
        );
        this.savingId.set(null);
      },
      error: (error) => {
        this.saveError.set(`${dish.name} was not changed. ${errorMessage(error)}`);
        this.savingId.set(null);
      },
    });
  }
}
