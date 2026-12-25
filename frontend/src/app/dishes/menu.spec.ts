import { provideHttpClient } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { Component } from '@angular/core';
import { TestBed } from '@angular/core/testing';
import { provideRouter, Router } from '@angular/router';
import { RouterTestingHarness } from '@angular/router/testing';

import { Basket } from '../orders/basket';
import { Dish } from './dish-api';
import { Menu } from './menu';

@Component({ imports: [Menu], template: '<app-menu [restaurant]="restaurant" />' })
class Page {
  restaurant = { id: 1, name: 'Spice Hub', isOpen: true };
}

const dish = (changes: Partial<Dish>): Dish => ({
  id: 1,
  name: 'Dal Makhani',
  description: null,
  price: 280,
  category: 'MainCourse',
  isVegetarian: false,
  isAvailable: true,
  ...changes,
});

describe('Menu', () => {
  let http: HttpTestingController;
  let harness: RouterTestingHarness;

  beforeEach(async () => {
    localStorage.clear();
    TestBed.configureTestingModule({
      providers: [
        provideHttpClient(),
        provideHttpClientTesting(),
        provideRouter([{ path: 'menu', component: Page }]),
      ],
    });
    http = TestBed.inject(HttpTestingController);
    harness = await RouterTestingHarness.create();
  });

  afterEach(() => http.verify());

  const nextRequest = () => {
    TestBed.tick();
    return http.expectOne((request) => request.url === '/api/restaurants/1/dishes');
  };
  const answer = async (items: Dish[], totalCount = items.length) => {
    nextRequest().flush({
      items,
      page: 1,
      pageSize: 12,
      totalCount,
      totalPages: Math.ceil(totalCount / 12),
    });
    await harness.fixture.whenStable();
  };
  const page = () => harness.routeNativeElement!;
  const button = (text: string) =>
    [...page().querySelectorAll('button')].find((element) => element.textContent.trim() === text)!;

  it('sends the filters in the URL to the API', async () => {
    await harness.navigateByUrl(
      '/menu?category=Dessert&maxPrice=200&available=true&vegetarian=true&sort=price-desc&page=2',
    );

    expect(nextRequest().request.params.toString()).toBe(
      'category=Dessert&maxPrice=200&availableOnly=true&vegetarianOnly=true&sortBy=price&sortDirection=desc&page=2&pageSize=12',
    );
  });

  it('ignores nonsense in the URL', async () => {
    await harness.navigateByUrl('/menu?category=Snack&maxPrice=abc&sort=colour&page=-1');

    expect(nextRequest().request.params.toString()).toBe(
      'sortBy=name&sortDirection=asc&page=1&pageSize=12',
    );
  });

  it('shows dishes with their price, and marks the ones that have run out', async () => {
    await harness.navigateByUrl('/menu');
    await answer([
      dish({}),
      dish({ id: 2, name: 'Mutton Biryani', price: 449.5, isAvailable: false }),
    ]);

    const [first, second] = [...page().querySelectorAll('li')].map((item) => item.textContent);
    expect(first).toContain('₹280');
    expect(first).not.toContain('Unavailable');
    expect(second).toContain('₹449.50');
    expect(second).toContain('Unavailable');
  });

  it('labels vegetarian dishes, and filters for them', async () => {
    await harness.navigateByUrl('/menu?page=2');
    await answer([dish({ isVegetarian: true }), dish({ id: 2, name: 'Mutton Biryani' })]);

    const [first, second] = [...page().querySelectorAll('li')].map((item) => item.textContent);
    expect(first).toContain('Vegetarian');
    expect(second).not.toContain('Vegetarian');

    [...page().querySelectorAll('label')]
      .find((label) => label.textContent.trim() === 'Vegetarian only')!
      .click();
    await new Promise((resolve) => setTimeout(resolve));
    expect(TestBed.inject(Router).url).toBe('/menu?vegetarian=true');
    await answer([]);

    button('Clear filters').click();
    await new Promise((resolve) => setTimeout(resolve));
    expect(TestBed.inject(Router).url).toBe('/menu');
    await answer([]);
  });

  it('goes back to page 1 when the category changes, and can clear the filters', async () => {
    await harness.navigateByUrl('/menu?page=2');
    await answer([]);

    button('Desserts').click();
    await new Promise((resolve) => setTimeout(resolve));
    expect(TestBed.inject(Router).url).toBe('/menu?category=Dessert');
    await answer([]);
    expect(page().textContent).toContain('No dishes match');

    button('Clear filters').click();
    await new Promise((resolve) => setTimeout(resolve));
    expect(TestBed.inject(Router).url).toBe('/menu');
    await answer([]);
    expect(page().textContent).toContain('The menu is empty');
  });

  it('adds available dishes to the basket, and offers no button for the others', async () => {
    await harness.navigateByUrl('/menu');
    await answer([dish({}), dish({ id: 2, name: 'Naan', isAvailable: false })]);

    expect(page().querySelector('[aria-label="Add Naan"]')).toBeNull();
    page().querySelector<HTMLButtonElement>('[aria-label="Add Dal Makhani"]')!.click();
    await harness.fixture.whenStable();

    expect(TestBed.inject(Basket).quantityOf(1)).toBe(1);
    expect(page().textContent).toContain('View basket');
  });

  it("asks before replacing another restaurant's dishes", async () => {
    const basket = TestBed.inject(Basket);
    basket.add({ id: 2, name: 'Dosa Corner' }, { id: 9, name: 'Vada', price: 90 });
    await harness.navigateByUrl('/menu');
    await answer([dish({})]);

    page().querySelector<HTMLButtonElement>('[aria-label="Add Dal Makhani"]')!.click();
    await harness.fixture.whenStable();
    expect(page().querySelector('[role=alert]')!.textContent).toContain('Dosa Corner');
    expect(basket.quantityOf(9)).toBe(1);

    button('Start a new basket').click();
    await harness.fixture.whenStable();
    expect(basket.items().map((item) => item.dishId)).toEqual([1]);
  });
});
