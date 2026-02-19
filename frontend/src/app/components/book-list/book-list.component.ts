import { Component, OnInit, signal, inject } from "@angular/core";
import { CommonModule } from "@angular/common";
import { BookService } from "../../services/book.service";
import { Book } from "../../models/book.model";
import { BookFormComponent } from "../book-form/book-form.component";

/**
 * Component for displaying and managing the list of books
 * Uses Angular 17+ features: standalone components, signals, and new control flow
 */
@Component({
  selector: "app-book-list",
  standalone: true,
  imports: [CommonModule, BookFormComponent],
  templateUrl: "./book-list.component.html",
  styleUrl: "./book-list.component.css",
})
export class BookListComponent implements OnInit {
  private bookService = inject(BookService);

  // Signals for reactive state management
  books = signal<Book[]>([]);
  loading = signal<boolean>(false);
  error = signal<string | null>(null);
  selectedBook = signal<Book | null>(null);
  showForm = signal<boolean>(false);

  ngOnInit(): void {
    this.loadBooks();
  }

  /**
   * Load all books from the API
   */
  loadBooks(): void {
    this.loading.set(true);
    this.error.set(null);

    this.bookService.getAllBooks().subscribe({
      next: (books) => {
        this.books.set(books);
        this.loading.set(false);
      },
      error: (err) => {
        this.error.set(err.message || "Failed to load books");
        this.loading.set(false);
      },
    });
  }

  /**
   * Show the form to add a new book
   */
  onAddBook(): void {
    this.selectedBook.set(null);
    this.showForm.set(true);
  }

  /**
   * Show the form to edit an existing book
   */
  onEditBook(book: Book): void {
    this.selectedBook.set(book);
    this.showForm.set(true);
  }

  /**
   * Delete a book
   */
  onDeleteBook(book: Book): void {
    if (!confirm(`Are you sure you want to delete "${book.title}"?`)) {
      return;
    }

    this.loading.set(true);
    this.bookService.deleteBook(book.id).subscribe({
      next: () => {
        this.loadBooks();
      },
      error: (err) => {
        this.error.set(err.message || "Failed to delete book");
        this.loading.set(false);
      },
    });
  }

  /**
   * Handle form save event
   */
  onFormSave(): void {
    this.showForm.set(false);
    this.selectedBook.set(null);
    this.loadBooks();
  }

  /**
   * Handle form cancel event
   */
  onFormCancel(): void {
    this.showForm.set(false);
    this.selectedBook.set(null);
  }

  /**
   * Format date for display
   */
  formatDate(dateString: string): string {
    const date = new Date(dateString);
    return date.toLocaleDateString("en-US", {
      year: "numeric",
      month: "long",
      day: "numeric",
    });
  }
}
