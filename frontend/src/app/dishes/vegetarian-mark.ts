import { Component } from '@angular/core';

/** The green dot in a square that Indian food packaging uses. Put the word "Vegetarian" next to it. */
@Component({
  selector: 'app-vegetarian-mark',
  template: `<span class="block size-2 rounded-full bg-success"></span>`,
  host: {
    class: 'grid size-4 shrink-0 place-items-center border-2 border-success bg-surface',
    'aria-hidden': 'true',
  },
})
export class VegetarianMark {}
