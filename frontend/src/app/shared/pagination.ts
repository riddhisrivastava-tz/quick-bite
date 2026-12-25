import { Component, input, output } from '@angular/core';
import { LucideChevronLeft, LucideChevronRight } from '@lucide/angular';

/** Previous and next buttons. Hidden when everything fits on one page. */
@Component({
  selector: 'app-pagination',
  imports: [LucideChevronLeft, LucideChevronRight],
  template: `
    @if (totalPages() > 1) {
      <nav aria-label="Pages" class="mt-10 flex items-center justify-center gap-4">
        <button
          type="button"
          class="btn btn-outline"
          [disabled]="page() <= 1"
          (click)="pageChange.emit(page() - 1)"
        >
          <svg lucideChevronLeft [size]="18"></svg>Previous
        </button>
        <span class="text-sm text-muted">Page {{ page() }} of {{ totalPages() }}</span>
        <button
          type="button"
          class="btn btn-outline"
          [disabled]="page() >= totalPages()"
          (click)="pageChange.emit(page() + 1)"
        >
          Next<svg lucideChevronRight [size]="18"></svg>
        </button>
      </nav>
    }
  `,
})
export class Pagination {
  readonly page = input.required<number>();
  readonly totalPages = input.required<number>();
  readonly pageChange = output<number>();
}
