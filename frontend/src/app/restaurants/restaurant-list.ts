import { Component, computed, inject, input } from '@angular/core';
import { Router, RouterLink } from '@angular/router';
import { LucideMapPin, LucideSearch } from '@lucide/angular';

import { LoadError } from '../shared/load-error';
import { OpenBadge } from '../shared/open-badge';
import { Pagination } from '../shared/pagination';
import { RestaurantApi } from './restaurant-api';
import { restaurantLook } from './restaurant-look';

const sortOptions = [
  { value: 'name-asc', label: 'Name, A to Z', sortBy: 'name', sortDirection: 'asc' },
  { value: 'name-desc', label: 'Name, Z to A', sortBy: 'name', sortDirection: 'desc' },
  { value: 'joined-desc', label: 'Newest first', sortBy: 'joinedAt', sortDirection: 'desc' },
  { value: 'joined-asc', label: 'Oldest first', sortBy: 'joinedAt', sortDirection: 'asc' },
] as const;

/** US-02. The filters live in the URL, so Back, refresh and shared links all work. */
@Component({
  selector: 'app-restaurant-list',
  imports: [RouterLink, LucideMapPin, LucideSearch, LoadError, OpenBadge, Pagination],
  templateUrl: './restaurant-list.html',
})
export class RestaurantList {
  private readonly router = inject(Router);

  // Filled from the URL: ?city=Noida&open=true&sort=name-asc&page=2
  readonly city = input<string>();
  readonly open = input<string>();
  readonly sort = input<string>();
  readonly page = input<string>();

  protected readonly sortOptions = sortOptions;
  protected readonly look = restaurantLook;
  protected readonly openOnly = computed(() => this.open() === 'true');
  protected readonly selectedSort = computed(
    () => sortOptions.find((option) => option.value === this.sort()) ?? sortOptions[0],
  );

  protected readonly restaurants = inject(RestaurantApi).list(() => ({
    city: this.city(),
    openOnly: this.openOnly(),
    sortBy: this.selectedSort().sortBy,
    sortDirection: this.selectedSort().sortDirection,
    page: Math.max(1, Math.trunc(Number(this.page())) || 1),
    pageSize: 9,
  }));

  /** Changing a filter goes back to page 1. A null value removes the filter from the URL. */
  protected filter(change: { city?: string | null; open?: true | null; sort?: string }) {
    this.router.navigate([], {
      queryParams: { ...change, page: null },
      queryParamsHandling: 'merge',
      scroll: 'manual',
    });
  }

  protected goToPage(page: number) {
    this.router.navigate([], { queryParams: { page }, queryParamsHandling: 'merge' });
  }
}
