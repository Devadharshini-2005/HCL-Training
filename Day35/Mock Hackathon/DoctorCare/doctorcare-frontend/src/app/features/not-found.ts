import { Component } from '@angular/core';
import { RouterLink } from '@angular/router';

@Component({
  selector: 'app-not-found',
  imports: [RouterLink],
  template: `
    <section class="card narrow">
      <h1>Page not found</h1>
      <a class="btn" routerLink="/doctors">Back to doctors</a>
    </section>
  `,
})
export class NotFound {}
