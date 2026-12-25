import { HttpClient, httpResource } from '@angular/common/http';
import { inject, Injectable } from '@angular/core';

import { PagedResult } from '../core/paged-result';

export const dishCategories = [
  { value: 'Starter', label: 'Starter', plural: 'Starters' },
  { value: 'MainCourse', label: 'Main course', plural: 'Main courses' },
  { value: 'Dessert', label: 'Dessert', plural: 'Desserts' },
  { value: 'Beverage', label: 'Beverage', plural: 'Beverages' },
] as const;

export type DishCategory = (typeof dishCategories)[number]['value'];

export const categoryLabel = (category: DishCategory) =>
  dishCategories.find((option) => option.value === category)!.label;

/** What a manager fills in. */
export interface DishInput {
  name: string;
  description: string | null;
  price: number;
  category: DishCategory;
  isVegetarian: boolean;
}

export interface Dish extends DishInput {
  id: number;
  isAvailable: boolean;
}

export interface MenuSearch {
  category?: DishCategory;
  maxPrice?: number;
  availableOnly?: boolean;
  vegetarianOnly?: boolean;
  sortBy?: 'name' | 'price';
  sortDirection?: 'asc' | 'desc';
  page: number;
  pageSize: number;
}

@Injectable({ providedIn: 'root' })
export class DishApi {
  private readonly http = inject(HttpClient);

  /** US-08. Loads again by itself whenever the search changes. */
  menu(restaurantId: () => number | string, search: () => MenuSearch) {
    return httpResource<PagedResult<Dish>>(() => {
      const {
        category,
        maxPrice,
        availableOnly,
        vegetarianOnly,
        sortBy = 'name',
        sortDirection = 'asc',
        page,
        pageSize,
      } = search();
      return {
        url: this.url(restaurantId()),
        params: {
          ...(category ? { category } : {}),
          ...(maxPrice ? { maxPrice } : {}),
          ...(availableOnly ? { availableOnly } : {}),
          ...(vegetarianOnly ? { vegetarianOnly } : {}),
          sortBy,
          sortDirection,
          page,
          pageSize,
        },
      };
    });
  }

  /** US-05 */
  add(restaurantId: number | string, dish: DishInput) {
    return this.http.post<Dish>(this.url(restaurantId), dish);
  }

  /** US-06 */
  edit(restaurantId: number | string, dishId: number, dish: DishInput) {
    return this.http.put<void>(`${this.url(restaurantId)}/${dishId}`, dish);
  }

  /** US-07 */
  setAvailable(restaurantId: number | string, dishId: number, isAvailable: boolean) {
    return this.http.put<void>(`${this.url(restaurantId)}/${dishId}/availability`, { isAvailable });
  }

  private url(restaurantId: number | string) {
    return `/api/restaurants/${encodeURIComponent(restaurantId)}/dishes`;
  }
}
