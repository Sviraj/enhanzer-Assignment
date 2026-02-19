/**
 * Book model matching the backend Book entity
 */
export interface Book {
  id: number;
  title: string;
  author: string;
  isbn: string;
  publicationDate: string;
  createdAt?: string;
  updatedAt?: string | null;
}

/**
 * DTO for creating a new book
 */
export interface CreateBookDto {
  title: string;
  author: string;
  isbn: string;
  publicationDate: string;
}

/**
 * DTO for updating an existing book
 */
export interface UpdateBookDto {
  title: string;
  author: string;
  isbn: string;
  publicationDate: string;
}

/**
 * API response wrapper from backend
 */
export interface ApiResponse<T> {
  success: boolean;
  message: string;
  data?: T;
  errors?: string[];
}
