import { Component, input, output } from '@angular/core';

/** An on/off switch. It only asks for the change; the page decides when it has really happened. */
@Component({
  selector: 'app-switch',
  template: `
    <button
      type="button"
      role="switch"
      class="group flex min-h-11 cursor-pointer items-center gap-3 rounded-control px-2 disabled:opacity-50"
      [attr.aria-checked]="on()"
      [attr.aria-label]="label()"
      [disabled]="disabled()"
      (click)="toggled.emit()"
    >
      <span class="text-right text-sm font-medium">{{ on() ? onText() : offText() }}</span>
      <span
        class="h-7 w-12 rounded-full bg-field p-1 transition-colors group-aria-checked:bg-forest"
      >
        <span
          class="block size-5 rounded-full bg-white transition-transform group-aria-checked:translate-x-5"
        ></span>
      </span>
    </button>
  `,
  host: { class: 'shrink-0' },
})
export class Switch {
  readonly on = input.required<boolean>();
  /** What a screen reader calls the switch. */
  readonly label = input.required<string>();
  readonly onText = input.required<string>();
  readonly offText = input.required<string>();
  readonly disabled = input(false);
  readonly toggled = output();
}
