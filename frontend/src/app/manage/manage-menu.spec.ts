import { provideHttpClient } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { ComponentFixture, TestBed } from '@angular/core/testing';
import { provideRouter } from '@angular/router';

import { Dish } from '../dishes/dish-api';
import { ManageMenu } from './manage-menu';

const dal: Dish = {
  id: 4,
  name: 'Dal',
  description: 'Yellow lentils',
  price: 180,
  category: 'MainCourse',
  isVegetarian: true,
  isAvailable: true,
};

describe('ManageMenu', () => {
  let http: HttpTestingController;
  let fixture: ComponentFixture<ManageMenu>;
  let page: HTMLElement;

  const answerMenu = async (items: Dish[]) => {
    TestBed.tick();
    http
      .expectOne(
        (request) => request.url === '/api/restaurants/1/dishes' && request.method === 'GET',
      )
      .flush({ items, page: 1, pageSize: 10, totalCount: items.length, totalPages: 1 });
    await fixture.whenStable();
  };
  const click = async (label: string) => {
    const buttons = [...page.querySelectorAll('button')];
    buttons.find((b) => (b.getAttribute('aria-label') ?? b.textContent.trim()) === label)!.click();
    await fixture.whenStable();
  };
  const fill = (values: Record<string, string>) => {
    for (const [field, value] of Object.entries(values)) {
      const box = page.querySelector<HTMLInputElement | HTMLSelectElement>(`#dish-${field}`)!;
      box.value = value;
      box.dispatchEvent(new Event(box instanceof HTMLSelectElement ? 'change' : 'input'));
    }
  };

  beforeEach(async () => {
    TestBed.configureTestingModule({
      providers: [provideHttpClient(), provideHttpClientTesting(), provideRouter([])],
    });
    http = TestBed.inject(HttpTestingController);
    fixture = TestBed.createComponent(ManageMenu);
    fixture.componentRef.setInput('id', '1');
    page = fixture.nativeElement;
    TestBed.tick();
    http.expectOne('/api/restaurants/1').flush({
      id: 1,
      name: 'Spice Hub',
      city: 'Noida',
      isOpen: true,
      joinedAt: '2026-01-01T09:00:00Z',
      availableDishCount: 1,
    });
    await answerMenu([dal]);
  });

  afterEach(() => http.verify());

  it('adds a dish and loads the menu again', async () => {
    await click('Add a dish');
    fill({ name: ' Kheer ', price: '99.5', category: 'Dessert' });
    page.querySelector<HTMLInputElement>('#dish-vegetarian')!.click();
    await click('Add dish');

    const request = http.expectOne({ method: 'POST', url: '/api/restaurants/1/dishes' });
    expect(request.request.body).toEqual({
      name: 'Kheer',
      description: null,
      price: 99.5,
      category: 'Dessert',
      isVegetarian: true,
    });
    request.flush({ ...dal, id: 5, name: 'Kheer' });
    await answerMenu([dal, { ...dal, id: 5, name: 'Kheer' }]);

    expect(page.textContent).toContain('Kheer was added.');
    expect(page.querySelector('app-dish-form')).toBeNull();
  });

  it('edits a dish, starting from its current details', async () => {
    await click('Edit Dal');
    expect(page.querySelector<HTMLTextAreaElement>('#dish-description')!.value).toBe(
      'Yellow lentils',
    );
    fill({ price: '200' });
    await click('Save changes');

    const request = http.expectOne({ method: 'PUT', url: '/api/restaurants/1/dishes/4' });
    expect(request.request.body).toEqual({
      name: 'Dal',
      description: 'Yellow lentils',
      price: 200,
      category: 'MainCourse',
      isVegetarian: true,
    });
    request.flush(null);
    await answerMenu([{ ...dal, price: 200 }]);

    expect(page.textContent).toContain('₹200');
  });

  it.each([
    ['', 'Enter a price.'],
    ['0', 'The price must be more than ₹0.'],
    ['10000.01', 'The price can be at most ₹10,000.'],
    ['99.999', 'Use at most 2 decimal places.'],
  ])('does not send a price of "%s"', async (price, message) => {
    await click('Edit Dal');
    fill({ price });
    await click('Save changes');

    expect(page.querySelector('#dish-price-error')!.textContent.trim()).toBe(message);
  });

  it("keeps the form open and shows the API's message when saving fails", async () => {
    await click('Edit Dal');
    await click('Save changes');
    http
      .expectOne('/api/restaurants/1/dishes/4')
      .flush(
        { detail: 'Dish 4 was not found on the menu of restaurant 1.' },
        { status: 404, statusText: 'Not Found' },
      );
    await fixture.whenStable();

    expect(page.querySelector('app-dish-form [role=alert]')!.textContent).toContain(
      'Dish 4 was not found',
    );
  });

  it('takes a dish off sale', async () => {
    await click('Dal is available');
    const request = http.expectOne('/api/restaurants/1/dishes/4/availability');
    expect(request.request.body).toEqual({ isAvailable: false });
    request.flush(null);
    await fixture.whenStable();

    expect(page.querySelector('[role=switch]')!.getAttribute('aria-checked')).toBe('false');
  });
});
