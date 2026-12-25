import {
  Component,
  ElementRef,
  inject,
  input,
  OnInit,
  output,
  signal,
  viewChild,
  afterNextRender,
} from '@angular/core';
import {
  AbstractControl,
  FormControl,
  FormGroup,
  ReactiveFormsModule,
  Validators,
} from '@angular/forms';
import { Observable } from 'rxjs';

import { errorMessage } from '../core/error-message';
import { requiredText } from '../core/form-rules';
import { Dish, DishApi, dishCategories, DishCategory, DishInput } from '../dishes/dish-api';

const maxPrice = 10_000;

/** 0.1 + 0.2 style rounding means price * 100 is rarely exact, so allow a tiny difference. */
function wholePaise({ value }: AbstractControl<number | null>) {
  const paise = (value ?? 0) * 100;
  return Math.abs(paise - Math.round(paise)) < 1e-6 ? null : { wholePaise: true };
}

/** US-05 and US-06. Adds a dish, or edits the one it is given. */
@Component({
  selector: 'app-dish-form',
  imports: [ReactiveFormsModule],
  templateUrl: './dish-form.html',
})
export class DishForm implements OnInit {
  readonly restaurantId = input.required<string>();
  /** The dish to edit. Leave it out to add a new one. */
  readonly dish = input<Dish>();
  readonly saved = output<string>();
  readonly cancelled = output();

  private readonly api = inject(DishApi);
  private readonly nameBox = viewChild.required<ElementRef<HTMLInputElement>>('nameBox');

  protected readonly categories = dishCategories;
  protected readonly form = new FormGroup({
    name: requiredText(100),
    description: new FormControl('', { nonNullable: true, validators: Validators.maxLength(500) }),
    price: new FormControl<number | null>(null, [
      Validators.required,
      Validators.min(0.01),
      Validators.max(maxPrice),
      wholePaise,
    ]),
    category: new FormControl<DishCategory | ''>('', {
      nonNullable: true,
      validators: Validators.required,
    }),
    isVegetarian: new FormControl(false, { nonNullable: true }),
  });
  protected readonly saving = signal(false);
  protected readonly saveError = signal('');

  constructor() {
    afterNextRender(() => this.nameBox().nativeElement.focus());
  }

  ngOnInit() {
    const dish = this.dish();
    if (dish) {
      this.form.setValue({
        name: dish.name,
        description: dish.description ?? '',
        price: dish.price,
        category: dish.category,
        isVegetarian: dish.isVegetarian,
      });
    }
  }

  protected problem(field: 'name' | 'description' | 'price' | 'category'): string {
    const control = this.form.controls[field];
    if (control.valid || !control.touched) {
      return '';
    }

    switch (field) {
      case 'name':
        return control.hasError('maxlength')
          ? 'Use 100 characters or fewer.'
          : "Enter the dish's name.";
      case 'description':
        return 'Use 500 characters or fewer.';
      case 'category':
        return 'Choose a category.';
      case 'price':
        if (control.hasError('required')) return 'Enter a price.';
        if (control.hasError('min')) return 'The price must be more than ₹0.';
        if (control.hasError('max')) return 'The price can be at most ₹10,000.';
        return 'Use at most 2 decimal places.';
    }
  }

  protected save() {
    this.form.markAllAsTouched();
    if (this.form.invalid || this.saving()) {
      return;
    }

    const { name, description, price, category, isVegetarian } = this.form.getRawValue();
    const input: DishInput = {
      name: name.trim(),
      description: description.trim() || null,
      price: price!,
      category: category as DishCategory,
      isVegetarian,
    };
    const dish = this.dish();
    const request: Observable<unknown> = dish
      ? this.api.edit(this.restaurantId(), dish.id, input)
      : this.api.add(this.restaurantId(), input);

    this.saving.set(true);
    this.saveError.set('');
    request.subscribe({
      next: () => this.saved.emit(input.name),
      error: (error) => {
        this.saveError.set(errorMessage(error));
        this.saving.set(false);
      },
    });
  }
}
