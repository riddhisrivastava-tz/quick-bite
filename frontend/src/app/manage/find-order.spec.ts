import { TestBed } from '@angular/core/testing';
import { provideRouter, Router } from '@angular/router';

import { FindOrder } from './find-order';

describe('FindOrder', () => {
  const enter = async (number: string) => {
    TestBed.configureTestingModule({
      providers: [provideRouter([{ path: 'manage/orders/:id', children: [] }])],
    });
    const fixture = TestBed.createComponent(FindOrder);
    fixture.nativeElement.querySelector('input').value = number;
    fixture.nativeElement.querySelector('form').dispatchEvent(new Event('submit'));
    await fixture.whenStable();
    return fixture.nativeElement.textContent as string;
  };

  it('opens the order', async () => {
    await enter(' 5 ');

    await vi.waitFor(() => expect(TestBed.inject(Router).url).toBe('/manage/orders/5'));
  });

  it.each(['', 'abc', '-1', '99999999999'])('does not open "%s"', async (number) => {
    expect(await enter(number)).toContain('Enter a number');
  });
});
