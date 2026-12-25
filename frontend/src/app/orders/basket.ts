import { computed, Injectable, signal } from '@angular/core';

export const maxDishes = 20;
export const maxQuantity = 10;

export interface BasketItem {
  dishId: number;
  name: string;
  price: number;
  quantity: number;
}

interface BasketContent {
  restaurantId: number;
  restaurantName: string;
  items: BasketItem[];
}

const storageKey = 'quickbite.basket';

/**
 * Dishes chosen but not ordered yet. An order goes to one restaurant, so a basket belongs to one too.
 * It is kept in the browser, so it survives a refresh.
 */
@Injectable({ providedIn: 'root' })
export class Basket {
  private readonly content = signal(read());

  readonly restaurantId = computed(() => this.content()?.restaurantId);
  readonly restaurantName = computed(() => this.content()?.restaurantName ?? '');
  readonly items = computed(() => this.content()?.items ?? []);
  /** Two portions of one dish count as two. */
  readonly count = computed(() => this.items().reduce((sum, item) => sum + item.quantity, 0));
  /** Before delivery. The API works out the fee when the order is placed. */
  readonly subtotal = computed(() => {
    const sum = this.items().reduce((total, item) => total + item.price * item.quantity, 0);
    return Math.round(sum * 100) / 100;
  });
  readonly isFull = computed(() => this.items().length >= maxDishes);

  quantityOf(dishId: number): number {
    return this.items().find((item) => item.dishId === dishId)?.quantity ?? 0;
  }

  /** Adds one portion. Dishes from another restaurant are replaced, so ask the customer first. */
  add(restaurant: { id: number; name: string }, dish: { id: number; name: string; price: number }) {
    const items = this.restaurantId() === restaurant.id ? this.items() : [];
    const quantity = Math.min(
      (items.find((item) => item.dishId === dish.id)?.quantity ?? 0) + 1,
      maxQuantity,
    );
    const added = { dishId: dish.id, name: dish.name, price: dish.price, quantity };

    if (items.some((item) => item.dishId === dish.id)) {
      this.save(
        restaurant.id,
        restaurant.name,
        items.map((item) => (item.dishId === dish.id ? added : item)),
      );
    } else if (items.length < maxDishes) {
      this.save(restaurant.id, restaurant.name, [...items, added]);
    }
  }

  /** A quantity of 0 takes the dish out. */
  setQuantity(dishId: number, quantity: number) {
    const content = this.content();
    if (!content) {
      return;
    }

    const items = content.items
      .map((item) =>
        item.dishId === dishId ? { ...item, quantity: Math.min(quantity, maxQuantity) } : item,
      )
      .filter((item) => item.quantity > 0);
    this.save(content.restaurantId, content.restaurantName, items);
  }

  clear() {
    this.content.set(null);
    write(null);
  }

  private save(restaurantId: number, restaurantName: string, items: BasketItem[]) {
    const content = items.length > 0 ? { restaurantId, restaurantName, items } : null;
    this.content.set(content);
    write(content);
  }
}

// Browser storage can be blocked or hold something unexpected. Then we just start with an empty basket.
function read(): BasketContent | null {
  try {
    const saved = JSON.parse(localStorage.getItem(storageKey) ?? 'null') as BasketContent | null;
    const isValid =
      Number.isInteger(saved?.restaurantId) &&
      Array.isArray(saved?.items) &&
      saved.items.length > 0 &&
      saved.items.every(
        (item) =>
          Number.isInteger(item?.dishId) &&
          Number.isInteger(item.quantity) &&
          typeof item.price === 'number',
      );
    return isValid ? saved : null;
  } catch {
    return null;
  }
}

function write(content: BasketContent | null) {
  try {
    if (content) {
      localStorage.setItem(storageKey, JSON.stringify(content));
    } else {
      localStorage.removeItem(storageKey);
    }
  } catch {
    // The basket still works until the page is closed.
  }
}
