import { provideHttpClient } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { ComponentFixture, TestBed } from '@angular/core/testing';
import { provideRouter } from '@angular/router';

import { CurrentCustomer } from './current-customer';
import { SignUp } from './sign-up';

describe('SignUp', () => {
  let http: HttpTestingController;
  let fixture: ComponentFixture<SignUp>;
  let page: HTMLElement;

  const start = async () => {
    TestBed.resetTestingModule();
    TestBed.configureTestingModule({
      providers: [provideHttpClient(), provideHttpClientTesting(), provideRouter([])],
    });
    http = TestBed.inject(HttpTestingController);
    fixture = TestBed.createComponent(SignUp);
    page = fixture.nativeElement;
    await fixture.whenStable();
  };

  beforeEach(async () => {
    localStorage.clear();
    await start();
  });

  afterEach(() => http.verify());

  const submit = async (fullName: string, email: string, phone: string) => {
    for (const [id, value] of Object.entries({ 'full-name': fullName, email, phone })) {
      const box = page.querySelector<HTMLInputElement>(`#${id}`)!;
      box.value = value;
      box.dispatchEvent(new Event('input'));
    }
    page.querySelector('form')!.dispatchEvent(new Event('submit'));
    await fixture.whenStable();
  };

  it('signs up, then remembers only the number and name, even after a refresh', async () => {
    await submit(' Asha Rao ', 'Asha@example.com', ' 9876543210 ');
    const request = http.expectOne('/api/customers');
    expect(request.request.body).toEqual({
      fullName: 'Asha Rao',
      email: 'Asha@example.com',
      phone: '9876543210',
    });
    request.flush({
      id: 4,
      fullName: 'Asha Rao',
      email: 'asha@example.com',
      phone: '9876543210',
      joinedAt: '2026-01-10T09:00:00Z',
    });
    await fixture.whenStable();
    expect(page.textContent).toContain('Welcome, Asha Rao');

    expect(JSON.stringify({ ...localStorage })).not.toContain('9876543210');
    await start();
    expect(TestBed.inject(CurrentCustomer).customer()).toEqual({ id: 4, fullName: 'Asha Rao' });
  });

  it('says why when the email is already registered, and keeps what was typed', async () => {
    await submit('Asha Rao', 'asha@example.com', '9876543210');
    http
      .expectOne('/api/customers')
      .flush(
        { detail: 'A customer with this email address already exists.' },
        { status: 409, statusText: 'Conflict' },
      );
    await fixture.whenStable();

    expect(page.querySelector('[role=alert]')!.textContent).toContain('already exists');
    expect(page.querySelector<HTMLInputElement>('#email')!.value).toBe('asha@example.com');
    expect(TestBed.inject(CurrentCustomer).customer()).toBeNull();
  });

  it.each([
    [' ', 'asha@example.com', '9876543210', 'Enter your full name.'],
    ['Asha', 'asha@example', '9876543210', 'Enter a valid email address'],
    ['Asha', 'asha@example.com', '+919876543210', 'Enter a 10-digit phone number'],
  ])('does not send "%s", "%s", "%s"', async (fullName, email, phone, message) => {
    await submit(fullName, email, phone);

    expect(page.textContent).toContain(message);
  });

  it.each(['not json', '{"id":"4"}', 'null'])(
    'starts with nobody when storage holds %s',
    async (saved) => {
      localStorage.setItem('quickbite.customer', saved);
      await start();

      expect(TestBed.inject(CurrentCustomer).customer()).toBeNull();
    },
  );
});
