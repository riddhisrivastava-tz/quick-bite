import { provideHttpClient } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { TestBed } from '@angular/core/testing';
import { provideRouter, Router, withComponentInputBinding } from '@angular/router';
import { RouterTestingHarness } from '@angular/router/testing';

import { CurrentCustomer } from '../customers/current-customer';
import { OrderHistory } from './order-history';

describe('OrderHistory', () => {
  let http: HttpTestingController;
  let harness: RouterTestingHarness;

  beforeEach(async () => {
    localStorage.clear();
    TestBed.configureTestingModule({
      providers: [
        provideHttpClient(),
        provideHttpClientTesting(),
        provideRouter(
          [
            { path: 'orders', component: OrderHistory },
            { path: 'sign-up', children: [] },
          ],
          withComponentInputBinding(),
        ),
      ],
    });
    http = TestBed.inject(HttpTestingController);
    harness = await RouterTestingHarness.create();
  });

  afterEach(() => http.verify());

  const signIn = () => TestBed.inject(CurrentCustomer).remember({ id: 7, fullName: 'Asha Rao' });
  const nextRequest = () => {
    TestBed.tick();
    return http.expectOne((request) => request.url === '/api/customers/7/orders');
  };
  const empty = { items: [], page: 1, pageSize: 10, totalCount: 0, totalPages: 0 };
  const text = () => harness.routeNativeElement!.textContent;

  it('asks who is ordering when nobody is remembered, without calling the API', async () => {
    await harness.navigateByUrl('/orders');

    expect(text()).toContain('Who is ordering?');
  });

  it('sends the status and page in the URL, and shows each order', async () => {
    signIn();
    await harness.navigateByUrl('/orders?status=OutForDelivery&page=2');

    const request = nextRequest();
    expect(request.request.params.toString()).toBe('status=OutForDelivery&page=2&pageSize=10');
    request.flush({
      items: [
        {
          id: 57,
          restaurantId: 1,
          restaurantName: 'Spice Hub',
          dishCount: 2,
          total: 539.99,
          status: 'OutForDelivery',
          placedAt: '2026-01-10T09:00:00Z',
        },
      ],
      page: 2,
      pageSize: 10,
      totalCount: 11,
      totalPages: 2,
    });
    await harness.fixture.whenStable();

    for (const expected of [
      'Spice Hub',
      'Order 57',
      '2 dishes',
      '₹539.99',
      'Out for delivery',
      'Page 2 of 2',
    ]) {
      expect(text()).toContain(expected);
    }
  });

  it('forgets a customer who no longer exists on the way to sign up', async () => {
    signIn();
    await harness.navigateByUrl('/orders');
    nextRequest().flush({}, { status: 404, statusText: 'Not Found' });
    await harness.fixture.whenStable();
    expect(text()).toContain('Customer 7 no longer exists');

    harness.routeNativeElement!.querySelector<HTMLElement>('a.btn')!.click();

    expect(TestBed.inject(CurrentCustomer).customer()).toBeNull();
  });

  it('goes back to page 1 when the status changes', async () => {
    signIn();
    await harness.navigateByUrl('/orders?page=2');
    nextRequest().flush(empty);
    await harness.fixture.whenStable();
    expect(text()).toContain('You have not ordered yet');

    const box = harness.routeNativeElement!.querySelector('select')!;
    box.value = 'Delivered';
    box.dispatchEvent(new Event('change'));
    await new Promise((resolve) => setTimeout(resolve));
    expect(TestBed.inject(Router).url).toBe('/orders?status=Delivered');
    nextRequest().flush(empty);
    await harness.fixture.whenStable();
    expect(text()).toContain('No orders with this status');
  });
});
