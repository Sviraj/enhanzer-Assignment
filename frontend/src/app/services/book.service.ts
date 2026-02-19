import { Injectable, inject } from "@angular/core";
import { HttpClient, HttpErrorResponse } from "@angular/common/http";
import { Observable, throwError } from "rxjs";
import { catchError, map } from "rxjs/operators";
import { environment } from "../../environments/environment";
import {
  Book,
  CreateBookDto,
  UpdateBookDto,
  ApiResponse,
} from "../models/book.model";

/**
 * Service for managing book-related API calls
 */
@Injectable({
  providedIn: "root",
})
export class BookService {
  private http = inject(HttpClient);
  private apiUrl = `${environment.apiUrl}/books`;

  /**
   * Get all books
   */
  getAllBooks(): Observable<Book[]> {
    return this.http.get<ApiResponse<Book[]>>(this.apiUrl).pipe(
      map((response) => response.data || []),
      catchError(this.handleError),
    );
  }

  /**
   * Get a book by ID
   */
  getBookById(id: number): Observable<Book> {
    return this.http.get<ApiResponse<Book>>(`${this.apiUrl}/${id}`).pipe(
      map((response) => {
        if (!response.data) {
          throw new Error("Book not found");
        }
        return response.data;
      }),
      catchError(this.handleError),
    );
  }

  /**
   * Create a new book
   */
  createBook(book: CreateBookDto): Observable<Book> {
    return this.http.post<ApiResponse<Book>>(this.apiUrl, book).pipe(
      map((response) => {
        if (!response.data) {
          throw new Error("Failed to create book");
        }
        return response.data;
      }),
      catchError(this.handleError),
    );
  }

  /**
   * Update an existing book
   */
  updateBook(id: number, book: UpdateBookDto): Observable<Book> {
    return this.http.put<ApiResponse<Book>>(`${this.apiUrl}/${id}`, book).pipe(
      map((response) => {
        if (!response.data) {
          throw new Error("Failed to update book");
        }
        return response.data;
      }),
      catchError(this.handleError),
    );
  }

  /**
   * Delete a book
   */
  deleteBook(id: number): Observable<void> {
    return this.http.delete<ApiResponse<any>>(`${this.apiUrl}/${id}`).pipe(
      map(() => undefined),
      catchError(this.handleError),
    );
  }

  /**
   * Handle HTTP errors
   */
  private handleError(error: HttpErrorResponse): Observable<never> {
    let errorMessage = "An unknown error occurred";

    if (error.error instanceof ErrorEvent) {
      // Client-side error
      errorMessage = `Error: ${error.error.message}`;
    } else {
      // Server-side error
      if (error.error?.message) {
        errorMessage = error.error.message;
      } else if (error.error?.errors && error.error.errors.length > 0) {
        errorMessage = error.error.errors.join(", ");
      } else {
        errorMessage = `Server returned code ${error.status}: ${error.message}`;
      }
    }

    console.error("API Error:", errorMessage);
    return throwError(() => new Error(errorMessage));
  }
}
