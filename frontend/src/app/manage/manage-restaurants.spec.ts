import { provideHttpClient } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { ComponentFixture, TestBed } from '@angular/core/testing';
import { provideRouter } from '@angular/router';

import { ManageRestaurants } from './manage-restaurants';

describe('ManageRestaurants', () => {
  let http: HttpTestingController;
  let fixture: ComponentFixture<ManageRestaurants>;
  const toggle = () => fixture.nativeElement.querySelector('[role=switch]') as HTMLButtonElement;

  beforeEach(async () => {
    TestBed.configureTestingModule({
      providers: [provideHttpClient(), provideHttpClientTesting(), provideRouter([])],
    });
    http = TestBed.inject(HttpTestingController);
    fixture = TestBed.createComponent(ManageRestaurants);
    TestBed.tick();
    http
      .expectOne((request) => request.url === '/api/restaurants')
      .flush({
        items: [
          {
            id: 6,
            name: 'Midnight Rolls',
            city: 'Noida',
            isOpen: false,
            joinedAt: '2026-01-06T09:00:00Z',
          },
        ],
        page: 1,
        pageSize: 10,
        totalCount: 1,
        totalPages: 1,
      });
    await fixture.whenStable();
  });

  it('opens a closed restaurant', async () => {
    toggle().click();
    const request = http.expectOne('/api/restaurants/6/open-status');
    expect(request.request.body).toEqual({ isOpen: true });
    request.flush(null);
    await fixture.whenStable();

    expect(toggle().getAttribute('aria-checked')).toBe('true');
  });

  it('keeps the old status and says so when saving fails', async () => {
    toggle().click();
    http
      .expectOne('/api/restaurants/6/open-status')
      .flush({ detail: 'Restaurant 6 was not found.' }, { status: 404, statusText: 'Not Found' });
    await fixture.whenStable();

    expect(toggle().getAttribute('aria-checked')).toBe('false');
    expect(fixture.nativeElement.textContent).toContain(
      'Midnight Rolls was not changed. Restaurant 6 was not found.',
    );
  });
});
