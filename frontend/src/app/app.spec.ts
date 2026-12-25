import { TestBed } from '@angular/core/testing';
import { provideRouter } from '@angular/router';

import { App } from './app';

describe('App', () => {
  beforeEach(() => localStorage.clear());

  it('links to every area', async () => {
    TestBed.configureTestingModule({ providers: [provideRouter([])] });
    const fixture = TestBed.createComponent(App);
    await fixture.whenStable();

    const links = [...fixture.nativeElement.querySelectorAll('nav a')].map((a) =>
      (a as Element).getAttribute('href'),
    );

    expect(links).toEqual([
      '/restaurants',
      '/restaurants',
      '/manage',
      '/admin/restaurants/new',
      '/basket',
      '/sign-up',
    ]);
  });
});
