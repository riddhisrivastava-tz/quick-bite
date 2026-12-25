import { Component, input } from '@angular/core';

@Component({
  selector: 'app-open-badge',
  template: `
    <span class="badge" [class]="isOpen() ? 'bg-success-light text-success' : 'bg-line text-ink'">
      {{ isOpen() ? 'Open' : 'Closed' }}
    </span>
  `,
})
export class OpenBadge {
  readonly isOpen = input.required<boolean>();
}
