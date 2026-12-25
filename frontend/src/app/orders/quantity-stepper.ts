import { Component, input, output } from '@angular/core';
import { LucideMinus, LucidePlus } from '@lucide/angular';

import { maxQuantity } from './basket';

@Component({
  selector: 'app-quantity-stepper',
  imports: [LucideMinus, LucidePlus],
  template: `
    <div
      role="group"
      [attr.aria-label]="'Quantity of ' + dishName()"
      class="inline-flex items-center rounded-control bg-sage-light"
    >
      <button
        type="button"
        [class]="button"
        [attr.aria-label]="'One less ' + dishName()"
        (click)="changed.emit(quantity() - 1)"
      >
        <svg lucideMinus [size]="18"></svg>
      </button>
      <span class="w-6 text-center font-semibold" aria-live="polite">{{ quantity() }}</span>
      <button
        type="button"
        [class]="button"
        [attr.aria-label]="'One more ' + dishName()"
        [disabled]="quantity() >= max"
        (click)="changed.emit(quantity() + 1)"
      >
        <svg lucidePlus [size]="18"></svg>
      </button>
    </div>
  `,
})
export class QuantityStepper {
  readonly quantity = input.required<number>();
  readonly dishName = input.required<string>();
  /** The new quantity. 0 means take it out. */
  readonly changed = output<number>();

  protected readonly max = maxQuantity;
  protected readonly button =
    'flex size-11 cursor-pointer items-center justify-center rounded-control text-forest transition-colors not-disabled:hover:bg-sage disabled:cursor-not-allowed disabled:opacity-40';
}
