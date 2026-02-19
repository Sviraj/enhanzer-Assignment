import {
  Component,
  OnInit,
  Input,
  Output,
  EventEmitter,
  signal,
  inject,
} from "@angular/core";
import { CommonModule } from "@angular/common";
import {
  FormBuilder,
  FormGroup,
  Validators,
  ReactiveFormsModule,
} from "@angular/forms";
import { BookService } from "../../services/book.service";
import { Book, CreateBookDto, UpdateBookDto } from "../../models/book.model";

/**
 * Component for creating and editing books
 * Uses reactive forms for validation and data handling
 */
@Component({
  selector: "app-book-form",
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule],
  templateUrl: "./book-form.component.html",
  styleUrl: "./book-form.component.css",
})
export class BookFormComponent implements OnInit {
  private fb = inject(FormBuilder);
  private bookService = inject(BookService);

  @Input() book: Book | null = null;
  @Output() save = new EventEmitter<void>();
  @Output() cancel = new EventEmitter<void>();

  bookForm!: FormGroup;
  isEditMode = signal<boolean>(false);
  submitting = signal<boolean>(false);
  error = signal<string | null>(null);

  ngOnInit(): void {
    this.isEditMode.set(!!this.book);
    this.initializeForm();
  }

  /**
   * Initialize the form with validators
   */
  private initializeForm(): void {
    this.bookForm = this.fb.group({
      title: [
        this.book?.title || "",
        [
          Validators.required,
          Validators.minLength(1),
          Validators.maxLength(200),
        ],
      ],
      author: [
        this.book?.author || "",
        [
          Validators.required,
          Validators.minLength(1),
          Validators.maxLength(100),
        ],
      ],
      isbn: [
        this.book?.isbn || "",
        [
          Validators.required,
          Validators.pattern(
            /^(?:ISBN(?:-1[03])?:? )?(?=[0-9X]{10}$|(?=(?:[0-9]+[- ]){3})[- 0-9X]{13}$|97[89][0-9]{10}$|(?=(?:[0-9]+[- ]){4})[- 0-9]{17}$)(?:97[89][- ]?)?[0-9]{1,5}[- ]?[0-9]+[- ]?[0-9]+[- ]?[0-9X]$/,
          ),
        ],
      ],
      publicationDate: [
        this.book?.publicationDate
          ? this.formatDateForInput(this.book.publicationDate)
          : "",
        [Validators.required],
      ],
    });
  }

  /**
   * Format date string for input field (YYYY-MM-DD)
   */
  private formatDateForInput(dateString: string): string {
    const date = new Date(dateString);
    return date.toISOString().split("T")[0];
  }

  /**
   * Submit the form
   */
  onSubmit(): void {
    if (this.bookForm.invalid) {
      this.markFormGroupTouched(this.bookForm);
      return;
    }

    this.submitting.set(true);
    this.error.set(null);

    const formValue = this.bookForm.value;
    const bookData = {
      title: formValue.title,
      author: formValue.author,
      isbn: formValue.isbn,
      publicationDate: formValue.publicationDate,
    };

    const operation = this.isEditMode()
      ? this.bookService.updateBook(this.book!.id, bookData as UpdateBookDto)
      : this.bookService.createBook(bookData as CreateBookDto);

    operation.subscribe({
      next: () => {
        this.submitting.set(false);
        this.save.emit();
      },
      error: (err) => {
        this.error.set(err.message || "Failed to save book");
        this.submitting.set(false);
      },
    });
  }

  /**
   * Cancel form editing
   */
  onCancel(): void {
    this.cancel.emit();
  }

  /**
   * Mark all form fields as touched to show validation errors
   */
  private markFormGroupTouched(formGroup: FormGroup): void {
    Object.keys(formGroup.controls).forEach((key) => {
      const control = formGroup.get(key);
      control?.markAsTouched();
    });
  }

  /**
   * Check if a field has an error
   */
  hasError(fieldName: string, errorType: string): boolean {
    const field = this.bookForm.get(fieldName);
    return !!(field?.hasError(errorType) && field?.touched);
  }

  /**
   * Get error message for a field
   */
  getErrorMessage(fieldName: string): string {
    const field = this.bookForm.get(fieldName);
    if (!field?.errors || !field.touched) {
      return "";
    }

    if (field.errors["required"]) {
      return `${this.getFieldLabel(fieldName)} is required`;
    }
    if (field.errors["minlength"]) {
      return `${this.getFieldLabel(fieldName)} is too short`;
    }
    if (field.errors["maxlength"]) {
      return `${this.getFieldLabel(fieldName)} is too long`;
    }
    if (field.errors["pattern"]) {
      return "Invalid ISBN format";
    }

    return "Invalid value";
  }

  /**
   * Get user-friendly field label
   */
  private getFieldLabel(fieldName: string): string {
    const labels: { [key: string]: string } = {
      title: "Title",
      author: "Author",
      isbn: "ISBN",
      publicationDate: "Publication Date",
    };
    return labels[fieldName] || fieldName;
  }
}
