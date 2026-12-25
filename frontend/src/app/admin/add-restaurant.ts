import { Component, inject, signal } from '@angular/core';
import { FormGroup, ReactiveFormsModule } from '@angular/forms';
import { RouterLink } from '@angular/router';

import { errorMessage } from '../core/error-message';
import { requiredText } from '../core/form-rules';
import { RestaurantApi, RestaurantDetails } from '../restaurants/restaurant-api';

/** US-01 */
@Component({
  selector: 'app-add-restaurant',
  imports: [ReactiveFormsModule, RouterLink],
  templateUrl: './add-restaurant.html',
})
export class AddRestaurant {
  private readonly api = inject(RestaurantApi);

  protected readonly form = new FormGroup({ name: requiredText(100), city: requiredText(100) });
  protected readonly saving = signal(false);
  protected readonly saveError = signal('');
  protected readonly added = signal<RestaurantDetails | null>(null);

  protected problem(field: 'name' | 'city'): string {
    const control = this.form.controls[field];
    if (control.valid || !control.touched) {
      return '';
    }
    return control.hasError('maxlength')
      ? 'Use 100 characters or fewer.'
      : `Enter the restaurant's ${field}.`;
  }

  protected save() {
    this.form.markAllAsTouched();
    if (this.form.invalid || this.saving()) {
      return;
    }

    this.saving.set(true);
    this.saveError.set('');
    this.added.set(null);
    const { name, city } = this.form.getRawValue();

    this.api.add({ name: name.trim(), city: city.trim() }).subscribe({
      next: (restaurant) => {
        this.added.set(restaurant);
        this.form.reset();
        this.saving.set(false);
      },
      error: (error) => {
        this.saveError.set(errorMessage(error));
        this.saving.set(false);
      },
    });
  }
}
