import { DatePipe } from '@angular/common';
import { Component, inject, input } from '@angular/core';
import { RouterLink } from '@angular/router';
import { LucideArrowLeft } from '@lucide/angular';

import { LoadError } from '../shared/load-error';
import { Rupees } from '../shared/rupees';
import { OrderApi } from './order-api';
import { StatusBadge } from './status-badge';

/** US-11 */
@Component({
  selector: 'app-order-page',
  imports: [DatePipe, RouterLink, LucideArrowLeft, LoadError, Rupees, StatusBadge],
  templateUrl: './order-page.html',
})
export class OrderPage {
  /** Filled from the URL: /orders/:id */
  readonly id = input.required<string>();

  protected readonly order = inject(OrderApi).details(this.id);
}
