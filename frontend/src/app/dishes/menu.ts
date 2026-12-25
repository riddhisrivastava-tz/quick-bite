import { Component, computed, ElementRef, inject, input, signal } from '@angular/core';
import { toSignal } from '@angular/core/rxjs-interop';
import { ActivatedRoute, Router, RouterLink } from '@angular/router';
import { LucidePlus } from '@lucide/angular';

import { Basket } from '../orders/basket';
import { QuantityStepper } from '../orders/quantity-stepper';
import { LoadError } from '../shared/load-error';
import { Pagination } from '../shared/pagination';
import { Rupees } from '../shared/rupees';
import { categoryLabel, Dish, DishApi, dishCategories } from './dish-api';
import { VegetarianMark } from './vegetarian-mark';

const sortOptions = [
  { value: 'name-asc', label: 'Name, A to Z', sortBy: 'name', sortDirection: 'asc' },
  { value: 'name-desc', label: 'Name, Z to A', sortBy: 'name', sortDirection: 'desc' },
  { value: 'price-asc', label: 'Price, low to high', sortBy: 'price', sortDirection: 'asc' },
  { value: 'price-desc', label: 'Price, high to low', sortBy: 'price', sortDirection: 'desc' },
] as const;

interface FilterChange {
  category?: string | null;
  maxPrice?: string | null;
  available?: true | null;
  vegetarian?: true | null;
  sort?: string | null;
}

/** US-08 and US-15, with buttons to fill the basket for US-10. The filters live in the URL: ?category=Dessert&maxPrice=200&available=true&vegetarian=true&sort=price-asc&page=2 */
@Component({
  selector: 'app-menu',
  imports: [RouterLink, LucidePlus, LoadError, Pagination, QuantityStepper, Rupees, VegetarianMark],
  templateUrl: './menu.html',
  host: { class: 'block scroll-mt-6' },
})
export class Menu {
  readonly restaurant = input.required<{ id: number; name: string; isOpen: boolean }>();
  protected readonly restaurantId = computed(() => this.restaurant().id);

  private readonly router = inject(Router);
  private readonly element = inject<ElementRef<HTMLElement>>(ElementRef);
  private readonly url = toSignal(inject(ActivatedRoute).queryParamMap, { requireSync: true });

  protected readonly basket = inject(Basket);
  /** Chosen while the basket still holds another restaurant's dishes. Added once the customer agrees. */
  protected readonly waitingDish = signal<Dish | null>(null);

  protected readonly categories = dishCategories;
  protected readonly categoryLabel = categoryLabel;
  protected readonly sortOptions = sortOptions;
  protected readonly priceLimits = [100, 200, 300, 500];

  // Anything in the URL that we do not recognise is ignored.
  protected readonly category = computed(
    () => dishCategories.find((option) => option.value === this.url().get('category'))?.value,
  );
  protected readonly maxPrice = computed(() =>
    this.priceLimits.find((limit) => limit === Number(this.url().get('maxPrice'))),
  );
  protected readonly availableOnly = computed(() => this.url().get('available') === 'true');
  protected readonly vegetarianOnly = computed(() => this.url().get('vegetarian') === 'true');
  protected readonly selectedSort = computed(
    () => sortOptions.find((option) => option.value === this.url().get('sort')) ?? sortOptions[0],
  );
  protected readonly isFiltered = computed(
    () => !!this.category() || !!this.maxPrice() || this.availableOnly() || this.vegetarianOnly(),
  );

  protected readonly menu = inject(DishApi).menu(this.restaurantId, () => ({
    category: this.category(),
    maxPrice: this.maxPrice(),
    availableOnly: this.availableOnly(),
    vegetarianOnly: this.vegetarianOnly(),
    sortBy: this.selectedSort().sortBy,
    sortDirection: this.selectedSort().sortDirection,
    page: Math.max(1, Math.trunc(Number(this.url().get('page'))) || 1),
    pageSize: 12,
  }));

  /** Changing a filter goes back to page 1. A null value removes the filter from the URL. */
  protected filter(change: FilterChange) {
    this.navigate({ ...change, page: null });
  }

  protected clearFilters() {
    this.filter({ category: null, maxPrice: null, available: null, vegetarian: null });
  }

  protected add(dish: Dish) {
    if (this.basket.count() > 0 && this.basket.restaurantId() !== this.restaurantId()) {
      this.waitingDish.set(dish);
      return;
    }
    this.basket.add(this.restaurant(), dish);
  }

  protected startNewBasket(dish: Dish) {
    this.basket.add(this.restaurant(), dish);
    this.waitingDish.set(null);
  }

  protected goToPage(page: number) {
    this.navigate({ page });
    this.element.nativeElement.scrollIntoView();
  }

  private navigate(queryParams: object) {
    // Stay where we are on the page; the default is to jump to the top.
    this.router.navigate([], { queryParams, queryParamsHandling: 'merge', scroll: 'manual' });
  }
}
