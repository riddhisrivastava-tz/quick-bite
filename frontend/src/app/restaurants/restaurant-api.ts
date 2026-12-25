import { HttpClient, httpResource } from '@angular/common/http';
import { inject, Injectable } from '@angular/core';

import { PagedResult } from '../core/paged-result';

export interface RestaurantSummary {
  id: number;
  name: string;
  city: string;
  isOpen: boolean;
  joinedAt: string;
}

export interface RestaurantDetails extends RestaurantSummary {
  availableDishCount: number;
}

export interface RestaurantSearch {
  city?: string;
  openOnly?: boolean;
  sortBy?: 'name' | 'joinedAt';
  sortDirection?: 'asc' | 'desc';
  page: number;
  pageSize: number;
}

@Injectable({ providedIn: 'root' })
export class RestaurantApi {
  private readonly http = inject(HttpClient);

  /** US-02. Loads again by itself whenever the search changes. */
  list(search: () => RestaurantSearch) {
    return httpResource<PagedResult<RestaurantSummary>>(() => {
      const { city, openOnly, sortBy = 'name', sortDirection = 'asc', page, pageSize } = search();
      return {
        url: '/api/restaurants',
        params: {
          ...(city ? { city } : {}),
          ...(openOnly ? { isOpen: true } : {}),
          sortBy,
          sortDirection,
          page,
          pageSize,
        },
      };
    });
  }

  /** US-03 */
  details(id: () => string) {
    return httpResource<RestaurantDetails>(() => `/api/restaurants/${encodeURIComponent(id())}`);
  }

  /** US-01 */
  add(restaurant: { name: string; city: string }) {
    return this.http.post<RestaurantDetails>('/api/restaurants', restaurant);
  }

  /** US-04 */
  setOpen(id: number, isOpen: boolean) {
    return this.http.put<void>(`/api/restaurants/${id}/open-status`, { isOpen });
  }
}
