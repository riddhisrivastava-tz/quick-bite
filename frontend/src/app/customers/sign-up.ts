import { Component, inject, signal } from '@angular/core';
import { FormGroup, ReactiveFormsModule, Validators } from '@angular/forms';
import { RouterLink } from '@angular/router';

import { errorMessage } from '../core/error-message';
import { requiredText } from '../core/form-rules';
import { Basket } from '../orders/basket';
import { CurrentCustomer } from './current-customer';
import { CustomerApi } from './customer-api';
import { ExistingCustomer } from './existing-customer';

/** US-09. Once somebody has signed up, the same page shows who this browser belongs to. */
@Component({
  selector: 'app-sign-up',
  imports: [ExistingCustomer, ReactiveFormsModule, RouterLink],
  templateUrl: './sign-up.html',
})
export class SignUp {
  private readonly api = inject(CustomerApi);
  private readonly current = inject(CurrentCustomer);

  protected readonly customer = this.current.customer;
  protected readonly basketCount = inject(Basket).count;
  protected readonly form = new FormGroup({
    fullName: requiredText(100),
    email: requiredText(254),
    phone: requiredText(20),
  });
  protected readonly saving = signal(false);
  protected readonly saveError = signal('');

  constructor() {
    // The same patterns as the API.
    this.form.controls.email.addValidators(
      Validators.pattern(/^\s*[^@\s]+@[^@\s.]+(\.[^@\s.]+)+\s*$/),
    );
    this.form.controls.phone.addValidators(Validators.pattern(/^\s*[0-9]{10}\s*$/));
  }

  protected problem(field: 'fullName' | 'email' | 'phone'): string {
    const control = this.form.controls[field];
    if (control.valid || !control.touched) {
      return '';
    }

    switch (field) {
      case 'fullName':
        return control.hasError('maxlength')
          ? 'Use 100 characters or fewer.'
          : 'Enter your full name.';
      case 'email':
        return 'Enter a valid email address, such as name@example.com.';
      case 'phone':
        return 'Enter a 10-digit phone number, without spaces or +91.';
    }
  }

  protected save() {
    this.form.markAllAsTouched();
    if (this.form.invalid || this.saving()) {
      return;
    }

    const { fullName, email, phone } = this.form.getRawValue();
    this.saving.set(true);
    this.saveError.set('');

    this.api
      .signUp({ fullName: fullName.trim(), email: email.trim(), phone: phone.trim() })
      .subscribe({
        next: (customer) => {
          this.current.remember(customer);
          this.form.reset();
          this.saving.set(false);
        },
        error: (error) => {
          this.saveError.set(errorMessage(error));
          this.saving.set(false);
        },
      });
  }

  protected useAnotherCustomer() {
    this.current.forget();
  }
}
