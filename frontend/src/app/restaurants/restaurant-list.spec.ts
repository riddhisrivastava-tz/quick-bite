import { provideHttpClient } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { TestBed } from '@angular/core/testing';
import { provideRouter, Router, withComponentInputBinding } from '@angular/router';
import { RouterTestingHarness } from '@angular/router/testing';

import { RestaurantList } from './restaurant-list';

describe('RestaurantList', () => {
  let http: HttpTestingController;
  let harness: RouterTestingHarness;

  beforeEach(async () => {
    TestBed.configureTestingModule({
      providers: [
        provideHttpClient(),
        provideHttpClientTesting(),
        provideRouter(
          [{ path: 'restaurants', component: RestaurantList }],
          withComponentInputBinding(),
        ),
      ],
    });
    http = TestBed.inject(HttpTestingController);
    harness = await RouterTestingHarness.create();
  });

  afterEach(() => http.verify());

  const nextRequest = () => {
    TestBed.tick();
    return http.expectOne((request) => request.url === '/api/restaurants');
  };
  const text = () => harness.routeNativeElement!.textContent;

  it('sends the filters in the URL to the API and shows the results', async () => {
    await harness.navigateByUrl('/restaurants?city=Noida&open=true&sort=joined-desc&page=2');

    const request = nextRequest();
    expect(request.request.params.toString()).toBe(
      'city=Noida&isOpen=true&sortBy=joinedAt&sortDirection=desc&page=2&pageSize=9',
    );

    request.flush({
      items: [
        { id: 1, name: 'Spice Hub', city: 'Noida', isOpen: true, joinedAt: '2026-01-01T09:00:00Z' },
      ],
      page: 2,
      pageSize: 9,
      totalCount: 10,
      totalPages: 2,
    });
    await harness.fixture.whenStable();
    expect(text()).toContain('Spice Hub');
    expect(text()).toContain('Page 2 of 2');
  });

  it('goes back to page 1 when a filter changes', async () => {
    await harness.navigateByUrl('/restaurants?city=Noida&page=2');
    nextRequest().flush({ items: [], page: 2, pageSize: 9, totalCount: 0, totalPages: 0 });

    harness.routeNativeElement!.querySelector<HTMLInputElement>('input[type=checkbox]')!.click();
    await new Promise((resolve) => setTimeout(resolve));

    expect(TestBed.inject(Router).url).toBe('/restaurants?city=Noida&open=true');
    nextRequest().flush({ items: [], page: 1, pageSize: 9, totalCount: 0, totalPages: 0 });
  });

  it('ignores nonsense in the URL', async () => {
    await harness.navigateByUrl('/restaurants?sort=price&page=-3');

    const params = nextRequest().request.params;
    expect([params.get('sortBy'), params.get('page')]).toEqual(['name', '1']);
  });

  it('shows an error that can be retried', async () => {
    await harness.navigateByUrl('/restaurants');
    nextRequest().flush('', { status: 500, statusText: 'Error' });
    await harness.fixture.whenStable();

    expect(text()).toContain('could not be reached');
    expect(text()).toContain('Try again');
  });
});
