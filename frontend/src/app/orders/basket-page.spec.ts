import { provideHttpClient } from '@angular/common/http';
import {
  HttpTestingController,
  provideHttpClientTesting,
  TestRequest,
} from '@angular/common/http/testing';
import { Component } from '@angular/core';
import { ComponentFixture, TestBed } from '@angular/core/testing';
import { provideRouter, Router } from '@angular/router';

import { CurrentCustomer } from '../customers/current-customer';
import { Basket } from './basket';
import { BasketPage } from './basket-page';

@Component({ template: '' })
class Anything {}

describe('BasketPage', () => {
  let http: HttpTestingController;
  let fixture: ComponentFixture<BasketPage>;
  let page: HTMLElement;
  let basket: Basket;
  let deliveryFee: TestRequest;

  beforeEach(async () => {
    localStorage.clear();
    TestBed.configureTestingModule({
      providers: [
        provideHttpClient(),
        provideHttpClientTesting(),
        provideRouter([{ path: 'orders/:id', component: Anything }]),
      ],
    });
    http = TestBed.inject(HttpTestingController);
    basket = TestBed.inject(Basket);
    basket.add({ id: 1, name: 'Spice Hub' }, { id: 4, name: 'Dal Makhani', price: 280 });
    basket.setQuantity(4, 2);
    fixture = TestBed.createComponent(BasketPage);
    page = fixture.nativeElement;
    TestBed.tick();
    deliveryFee = http.expectOne('/api/delivery-fee');
  });

  const loadDeliveryFee = async () => {
    deliveryFee.flush({ fee: 40, freeFrom: 500 });
    await fixture.whenStable();
  };
  const charges = () => [...page.querySelectorAll('dd')].map((dd) => dd.textContent.trim());

  afterEach(() => http.verify());

  const placeOrder = async () => {
    await loadDeliveryFee();
    TestBed.inject(CurrentCustomer).remember({ id: 7, fullName: 'Asha Rao' });
    await fixture.whenStable();
    const button = [...page.querySelectorAll('button')].find((b) =>
      b.textContent.includes('Place order'),
    )!;
    button.click();
    button.click(); // A double click must not order twice.
    return http.expectOne('/api/orders');
  };

  it('shows the delivery fee and total, and free delivery from the configured amount', async () => {
    await loadDeliveryFee();
    expect(charges()).toEqual(['₹560', 'Free', '₹560']);

    basket.setQuantity(4, 1);
    await fixture.whenStable();
    expect(charges()).toEqual(['₹280', '₹40', '₹320']);
    expect(page.textContent).toContain('Free when the dishes cost ₹500 or more');

    basket.add({ id: 1, name: 'Spice Hub' }, { id: 9, name: 'Thali', price: 220 });
    await fixture.whenStable();
    expect(charges()).toEqual(['₹500', 'Free', '₹500']);
  });

  it('still shows the subtotal when the delivery fee cannot be loaded', async () => {
    deliveryFee.flush(null, { status: 500, statusText: 'Server Error' });
    await fixture.whenStable();

    expect(charges()).toEqual(['₹560']);
    expect(page.textContent).toContain('Delivery is added when you place the order.');
  });

  it('asks a new customer to sign up first', async () => {
    await loadDeliveryFee();
    expect(page.textContent).toContain('Sign up to order');
    expect(page.textContent).not.toContain('Place order');
  });

  it('places the order once, empties the basket and opens the order', async () => {
    const request = await placeOrder();
    expect(request.request.body).toEqual({
      customerId: 7,
      restaurantId: 1,
      items: [{ dishId: 4, quantity: 2 }],
    });
    request.flush({ id: 57 });
    await fixture.whenStable();

    expect(basket.count()).toBe(0);
    expect(TestBed.inject(Router).url).toBe('/orders/57');
  });

  it("keeps the basket and shows the API's reason when the order is refused", async () => {
    const detail = 'Some dishes cannot be ordered: Dal Makhani (dish 4) is unavailable.';
    (await placeOrder()).flush({ detail }, { status: 422, statusText: 'Unprocessable' });
    await fixture.whenStable();

    expect(page.querySelector('[role=alert]')!.textContent).toContain(detail);
    expect(basket.count()).toBe(2);
  });
});
