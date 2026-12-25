import { TestBed } from '@angular/core/testing';

import { Basket } from './basket';

const spiceHub = { id: 1, name: 'Spice Hub' };
const dish = (id: number, price = 100) => ({ id, name: `Dish ${id}`, price });

describe('Basket', () => {
  /** A new basket, as after a page refresh. */
  const open = () => {
    TestBed.resetTestingModule();
    return TestBed.inject(Basket);
  };

  beforeEach(() => localStorage.clear());

  it('counts portions and adds up the price without rounding errors', () => {
    const basket = open();
    basket.add(spiceHub, dish(1, 0.1));
    basket.add(spiceHub, dish(2, 0.2));
    basket.add(spiceHub, dish(2, 0.2));

    expect(basket.items().map((item) => item.quantity)).toEqual([1, 2]);
    expect(basket.count()).toBe(3);
    expect(basket.subtotal()).toBe(0.5);
  });

  it('allows at most 10 of a dish and 20 different dishes', () => {
    const basket = open();
    for (let i = 0; i < 12; i++) basket.add(spiceHub, dish(1));
    expect(basket.quantityOf(1)).toBe(10);

    for (let id = 2; id <= 25; id++) basket.add(spiceHub, dish(id));
    expect(basket.items().length).toBe(20);
    expect(basket.isFull()).toBe(true);
  });

  it('holds one restaurant at a time', () => {
    const basket = open();
    basket.add(spiceHub, dish(1));
    basket.add({ id: 2, name: 'Dosa Corner' }, dish(9));

    expect(basket.restaurantName()).toBe('Dosa Corner');
    expect(basket.items().map((item) => item.dishId)).toEqual([9]);
  });

  it('takes a dish out at quantity 0, and is empty after the last one', () => {
    const basket = open();
    basket.add(spiceHub, dish(1));
    basket.setQuantity(1, 0);

    expect(basket.count()).toBe(0);
    expect(basket.restaurantId()).toBeUndefined();
  });

  it('survives a refresh', () => {
    open().add(spiceHub, dish(1));

    expect(open().quantityOf(1)).toBe(1);
  });

  it.each(['not json', '{}', '{"restaurantId":1,"items":[{"dishId":"x"}]}'])(
    'is empty when storage holds %s',
    (saved) => {
      localStorage.setItem('quickbite.basket', saved);

      expect(open().count()).toBe(0);
    },
  );
});
