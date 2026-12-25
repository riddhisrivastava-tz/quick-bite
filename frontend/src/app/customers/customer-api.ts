import { HttpClient } from '@angular/common/http';
import { inject, Injectable } from '@angular/core';

export interface NewCustomer {
  fullName: string;
  email: string;
  phone: string;
}

export interface Customer extends NewCustomer {
  id: number;
  joinedAt: string;
}

@Injectable({ providedIn: 'root' })
export class CustomerApi {
  private readonly http = inject(HttpClient);

  /** US-09 */
  signUp(customer: NewCustomer) {
    return this.http.post<Customer>('/api/customers', customer);
  }
}
