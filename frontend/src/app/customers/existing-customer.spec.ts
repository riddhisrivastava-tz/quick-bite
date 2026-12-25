import { provideHttpClient } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { ComponentFixture, TestBed } from '@angular/core/testing';

import { CurrentCustomer } from './current-customer';
import { ExistingCustomer } from './existing-customer';

describe('ExistingCustomer', () => {
  let http: HttpTestingController;
  let fixture: ComponentFixture<ExistingCustomer>;

  beforeEach(async () => {
    localStorage.clear();
    TestBed.configureTestingModule({
      providers: [provideHttpClient(), provideHttpClientTesting()],
    });
    http = TestBed.inject(HttpTestingController);
    fixture = TestBed.createComponent(ExistingCustomer);
    await fixture.whenStable();
  });

  afterEach(() => http.verify());

  const enter = async (number: string) => {
    fixture.nativeElement.querySelector('input').value = number;
    fixture.nativeElement.querySelector('form').dispatchEvent(new Event('submit'));
    await fixture.whenStable();
  };
  const answerHistory = (items: object[]) =>
    http.expectOne((request) => request.url === '/api/customers/3/orders').flush({ items });
  const known = () => TestBed.inject(CurrentCustomer).customer();

  it('finds the name in the latest order', async () => {
    await enter(' 3 ');
    answerHistory([{ id: 57 }]);
    http.expectOne('/api/orders/57').flush({ customerName: 'Neha Singh' });

    expect(known()).toEqual({ id: 3, fullName: 'Neha Singh' });
  });

  it('uses the number when there are no orders to take a name from', async () => {
    await enter('3');
    answerHistory([]);

    expect(known()).toEqual({ id: 3, fullName: 'Customer 3' });
  });

  it('says when the customer does not exist', async () => {
    await enter('3');
    http
      .expectOne((request) => request.url === '/api/customers/3/orders')
      .flush({ detail: 'Customer 3 was not found.' }, { status: 404, statusText: 'Not Found' });
    await fixture.whenStable();

    expect(fixture.nativeElement.textContent).toContain('Customer 3 was not found.');
    expect(known()).toBeNull();
  });

  it.each(['', 'abc', '-1', '1.5', '99999999999'])('does not look up "%s"', async (number) => {
    await enter(number);

    expect(fixture.nativeElement.textContent).toContain('Enter a number');
  });
});
