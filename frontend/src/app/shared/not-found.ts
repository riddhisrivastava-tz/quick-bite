import { Component } from '@angular/core';
import { RouterLink } from '@angular/router';

@Component({
  selector: 'app-not-found',
  imports: [RouterLink],
  template: `
    <section class="page py-24 text-center">
      <h1 class="text-4xl">This page does not exist</h1>
      <p class="mt-3 text-muted">The link may be old, or the address may have a typo.</p>
      <a routerLink="/restaurants" class="btn btn-primary mt-8">Browse restaurants</a>
    </section>
  `,
})
export class NotFound {}
