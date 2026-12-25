import { provideHttpClient } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { ComponentFixture, TestBed } from '@angular/core/testing';
import { provideRouter } from '@angular/router';

import { AddRestaurant } from './add-restaurant';

describe('AddRestaurant', () => {
  let http: HttpTestingController;
  let fixture: ComponentFixture<AddRestaurant>;

  beforeEach(async () => {
    TestBed.configureTestingModule({
      providers: [provideHttpClient(), provideHttpClientTesting(), provideRouter([])],
    });
    http = TestBed.inject(HttpTestingController);
    fixture = TestBed.createComponent(AddRestaurant);
    await fixture.whenStable();
  });

  afterEach(() => http.verify());

  const submit = async (name: string, city: string) => {
    for (const [id, value] of [
      ['name', name],
      ['city', city],
    ]) {
      const box = fixture.nativeElement.querySelector(`#${id}`) as HTMLInputElement;
      box.value = value;
      box.dispatchEvent(new Event('input'));
    }
    fixture.nativeElement.querySelector('form').dispatchEvent(new Event('submit'));
    await fixture.whenStable();
  };

  it('adds a restaurant and confirms it', async () => {
    await submit('  Pizza Point ', 'Pune');

    const request = http.expectOne('/api/restaurants');
    expect(request.request.body).toEqual({ name: 'Pizza Point', city: 'Pune' });
    request.flush({
      id: 7,
      name: 'Pizza Point',
      city: 'Pune',
      isOpen: false,
      joinedAt: '2026-01-07T09:00:00Z',
      availableDishCount: 0,
    });
    await fixture.whenStable();

    expect(fixture.nativeElement.textContent).toContain('Pizza Point was added.');
    expect(fixture.nativeElement.querySelector('#name').value).toBe('');
  });

  it('does not send blank or over-long values', async () => {
    await submit('   ', 'x'.repeat(101));

    expect(fixture.nativeElement.textContent).toContain("Enter the restaurant's name.");
    expect(fixture.nativeElement.textContent).toContain('Use 100 characters or fewer.');
  });
});
