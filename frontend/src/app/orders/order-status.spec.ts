import { Type } from '@angular/core';
import { provideHttpClient } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { ComponentFixture, TestBed } from '@angular/core/testing';
import { provideRouter } from '@angular/router';

import { ManageOrder } from '../manage/manage-order';
import { OrderStatus } from './order-api';
import { OrderPage } from './order-page';

const orderWith = (status: OrderStatus) => ({
  id: 5,
  status,
  placedAt: '2026-01-10T09:00:00Z',
  statusChangedAt: status === 'Placed' ? null : '2026-01-10T09:05:00Z',
  customerId: 1,
  customerName: 'Asha Rao',
  restaurantId: 1,
  restaurantName: 'Spice Hub',
  lines: [{ dishId: 1, dishName: 'Dal', unitPrice: 100, quantity: 2, lineTotal: 200 }],
  subtotal: 200,
  deliveryFee: 40,
  total: 240,
  cancellationReason: null,
  cancelledAt: null,
});

describe('changing the status of an order', () => {
  let http: HttpTestingController;
  let fixture: ComponentFixture<unknown>;

  beforeEach(() => {
    TestBed.configureTestingModule({
      providers: [provideHttpClient(), provideHttpClientTesting(), provideRouter([])],
    });
    http = TestBed.inject(HttpTestingController);
  });

  afterEach(() => http.verify());

  const show = async (page: Type<unknown>, status: OrderStatus) => {
    fixture = TestBed.createComponent(page);
    fixture.componentRef.setInput('id', '5');
    await answerOrder(status);
  };
  const answerOrder = async (status: OrderStatus) => {
    TestBed.tick();
    http.expectOne('/api/orders/5').flush(orderWith(status));
    await fixture.whenStable();
  };
  const text = () => fixture.nativeElement.textContent as string;
  const buttons = () =>
    [...fixture.nativeElement.querySelectorAll('button')].map((b: HTMLElement) =>
      b.textContent!.trim(),
    );
  const click = async (name: string) => {
    const all: HTMLButtonElement[] = [...fixture.nativeElement.querySelectorAll('button')];
    all.find((button) => button.textContent!.trim() === name)!.click();
    await fixture.whenStable();
  };

  describe('by the customer', () => {
    const giveReason = async (reason: string) => {
      const box = fixture.nativeElement.querySelector('#cancel-reason');
      box.value = reason;
      box.dispatchEvent(new Event('input'));
      await click('Cancel this order');
    };

    it('cancels only with a reason, and shows it', async () => {
      await show(OrderPage, 'Placed');

      await click('Cancel order');
      await click('Keep order');
      await click('Cancel order');
      await giveReason('  ');
      expect(text()).toContain('Say why you are cancelling.');
      await giveReason('a'.repeat(251));
      expect(text()).toContain('Use 250 characters or fewer.');
      await giveReason(' Ordered twice ');
      const request = http.expectOne({ method: 'POST', url: '/api/orders/5/cancel' });
      expect(request.request.body).toEqual({ reason: 'Ordered twice' });
      request.flush({ id: 5, status: 'Cancelled', statusChangedAt: '2026-01-10T09:02:00Z' });
      await fixture.whenStable();

      expect(text()).toContain('Reason: Ordered twice');
      expect(text()).toContain('Cancelled on 10 January 2026');
      expect(text()).toContain('Dal');
      expect(buttons()).toEqual([]);
    });

    it('says why a late cancellation is refused, and shows the new status', async () => {
      await show(OrderPage, 'Placed');

      await click('Cancel order');
      await giveReason('Too slow');
      http
        .expectOne('/api/orders/5/cancel')
        .flush(
          { detail: 'Order 5 is already being prepared.' },
          { status: 409, statusText: 'Conflict' },
        );
      await answerOrder('Preparing');

      expect(text()).toContain('Order 5 is already being prepared.');
      expect(text()).toContain('Preparing since');
      expect(buttons()).toEqual([]);
    });

    it('still shows an order cancelled before reasons were asked for', async () => {
      await show(OrderPage, 'Cancelled');

      expect(text()).toContain('No reason was recorded.');
    });

    it.each<OrderStatus>(['Preparing', 'OutForDelivery', 'Delivered', 'Cancelled'])(
      'cannot cancel an order that is %s',
      async (status) => {
        await show(OrderPage, status);

        expect(buttons()).toEqual([]);
      },
    );
  });

  describe('by the restaurant', () => {
    it('offers one step at a time until the order is delivered', async () => {
      await show(ManageOrder, 'Placed');

      for (const [action, status] of [
        ['Start preparing', 'Preparing'],
        ['Send out for delivery', 'OutForDelivery'],
        ['Mark as delivered', 'Delivered'],
      ]) {
        expect(buttons()).toEqual([action]);
        await click(action);
        const request = http.expectOne({ method: 'PUT', url: '/api/orders/5/status' });
        expect(request.request.body).toEqual({ status });
        request.flush({ id: 5, status, statusChangedAt: '2026-01-10T09:05:00Z' });
        await fixture.whenStable();
      }

      expect(buttons()).toEqual([]);
      expect(text()).toContain('This order is finished.');
    });

    it('shows that the customer cancelled first', async () => {
      await show(ManageOrder, 'Placed');

      await click('Start preparing');
      http
        .expectOne('/api/orders/5/status')
        .flush(
          { detail: 'Order 5 is already cancelled.' },
          { status: 409, statusText: 'Conflict' },
        );
      await answerOrder('Cancelled');

      expect(text()).toContain('Order 5 is already cancelled.');
      expect(buttons()).toEqual([]);
    });
  });
});
