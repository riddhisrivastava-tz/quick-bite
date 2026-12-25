import { Component, input } from '@angular/core';

@Component({
  selector: 'app-open-badge',
  template: `
    <span class="badge gap-2 bg-surface text-ink">
      <span class="size-2 rounded-full" [class]="isOpen() ? 'bg-success' : 'bg-field'"></span>
      {{ isOpen() ? 'Open' : 'Closed' }}
    </span>
  `,
})
export class OpenBadge {
  readonly isOpen = input.required<boolean>();
}
