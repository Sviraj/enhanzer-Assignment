import { Component } from "@angular/core";
import { BookListComponent } from "./components/book-list/book-list.component";

/**
 * Root component of the application
 * Using standalone component architecture (Angular 17+)
 */
@Component({
  selector: "app-root",
  standalone: true,
  imports: [BookListComponent],
  template: ` <app-book-list></app-book-list> `,
  styles: [
    `
      :host {
        display: block;
        min-height: 100vh;
        background: linear-gradient(135deg, #667eea 0%, #764ba2 100%);
        background-attachment: fixed;
      }
    `,
  ],
})
export class AppComponent {
  title = "Book Management System";
}
