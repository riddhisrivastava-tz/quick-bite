import { Component, input } from '@angular/core';

import { Rupees } from '../shared/rupees';
import { Order } from './order-api';

/** What was ordered and what was charged. */
@Component({
  selector: 'app-receipt',
  imports: [Rupees],
  templateUrl: './receipt.html',
})
export class Receipt {
  readonly order = input.required<Order>();
}
