import { Pipe, PipeTransform } from '@angular/core';

/** 260 becomes ₹260, 449.5 becomes ₹449.50 and 10000 becomes ₹10,000. */
@Pipe({ name: 'rupees' })
export class Rupees implements PipeTransform {
  transform(amount: number): string {
    return new Intl.NumberFormat('en-IN', {
      style: 'currency',
      currency: 'INR',
      minimumFractionDigits: Number.isInteger(amount) ? 0 : 2,
      maximumFractionDigits: 2,
    }).format(amount);
  }
}
