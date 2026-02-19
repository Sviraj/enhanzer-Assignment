# Book Management Frontend

A modern Angular application for managing a collection of books. Built with Angular 17+ using standalone components, signals, and the latest Angular features.

## 🚀 Features

- ✅ **Latest Angular (17+)**: Standalone components, signals, new control flow syntax
- ✅ **Reactive State Management**: Using Angular signals
- ✅ **Reactive Forms**: Form validation with real-time feedback
- ✅ **RESTful API Integration**: Full CRUD operations
- ✅ **Modern UI/UX**: Beautiful gradient design with smooth animations
- ✅ **Responsive Design**: Works on desktop, tablet, and mobile
- ✅ **Type Safety**: Full TypeScript support
- ✅ **Error Handling**: Comprehensive error messages and loading states

## 🏗️ Architecture

```
frontend/
├── src/
│   ├── app/
│   │   ├── components/
│   │   │   ├── book-list/         # Main book list component
│   │   │   └── book-form/         # Add/Edit form component
│   │   ├── models/                # TypeScript interfaces
│   │   ├── services/              # API services
│   │   └── app.component.ts       # Root component
│   ├── environments/              # Environment configurations
│   ├── index.html                 # Main HTML file
│   ├── main.ts                    # Application bootstrap
│   └── styles.css                 # Global styles
├── angular.json                   # Angular CLI configuration
├── package.json                   # Dependencies
└── tsconfig.json                  # TypeScript configuration
```

## 📋 Prerequisites

- [Node.js](https://nodejs.org/) (v18.0.0 or later)
- [npm](https://www.npmjs.com/) (v9.0.0 or later)

## 🛠️ Installation

### 1. Install Dependencies

```bash
cd frontend
npm install
```

### 2. Configure API Endpoint

The API URL is configured in `src/environments/environment.ts`:

```typescript
export const environment = {
  production: false,
  apiUrl: "http://localhost:5000/api",
};
```

Make sure your backend API is running on `http://localhost:5000`.

## 🚀 Running the Application

### Development Server

```bash
npm start
```

The application will open at `http://localhost:4200`

### Build for Production

```bash
npm run build
```

The build artifacts will be stored in the `dist/` directory.

## 🎨 Angular 17+ Features Used

### 1. **Standalone Components**

No NgModules required - all components are standalone:

```typescript
@Component({
  selector: 'app-book-list',
  standalone: true,
  imports: [CommonModule, BookFormComponent],
  // ...
})
```

### 2. **Signals for Reactive State**

Modern reactive state management:

```typescript
books = signal<Book[]>([]);
loading = signal<boolean>(false);
error = signal<string | null>(null);
```

### 3. **New Control Flow Syntax**

Cleaner template syntax with `@if` and `@for`:

```html
@if (loading()) {
<div class="loading">Loading...</div>
} @for (book of books(); track book.id) {
<div class="book-card">{{ book.title }}</div>
}
```

### 4. **Dependency Injection with `inject()`**

Modern DI syntax:

```typescript
private bookService = inject(BookService);
private fb = inject(FormBuilder);
```

### 5. **Reactive Forms**

Robust form validation:

```typescript
this.bookForm = this.fb.group({
  title: ["", [Validators.required, Validators.maxLength(200)]],
  author: ["", [Validators.required, Validators.maxLength(100)]],
  // ...
});
```

## 📚 Available Features

### Book List View

- Display all books in a responsive grid
- Real-time loading states
- Error handling with user-friendly messages
- Empty state when no books exist

### Add New Book

- Form validation
- ISBN format validation
- Date picker for publication date
- Real-time error messages
- Loading state during submission

### Edit Book

- Pre-filled form with existing data
- Same validation as create
- Update confirmation

### Delete Book

- Confirmation dialog before deletion
- Success/error feedback

## 🎯 API Integration

The application consumes the following API endpoints:

| Method | Endpoint          | Description     |
| ------ | ----------------- | --------------- |
| GET    | `/api/books`      | Get all books   |
| GET    | `/api/books/{id}` | Get book by ID  |
| POST   | `/api/books`      | Create new book |
| PUT    | `/api/books/{id}` | Update book     |
| DELETE | `/api/books/{id}` | Delete book     |

## 🎨 UI/UX Features

- **Gradient Background**: Beautiful purple gradient design
- **Card-based Layout**: Modern card design for book items
- **Hover Effects**: Smooth transitions and animations
- **Modal Forms**: Clean modal dialogs for add/edit operations
- **Responsive Grid**: Adapts to different screen sizes
- **Loading Spinners**: Visual feedback during operations
- **Error Alerts**: Clear error messages with dismiss option
- **Empty States**: Helpful messages when no books exist

## 📱 Responsive Design

The application is fully responsive:

- **Desktop** (1400px+): Multi-column grid layout
- **Tablet** (768px - 1399px): Adaptive grid
- **Mobile** (< 768px): Single column layout with optimized controls

## 🔧 Project Structure Details

### Components

#### BookListComponent

- Main component showing all books
- Manages book display, edit, and delete operations
- Uses signals for reactive state management

#### BookFormComponent

- Reusable form for creating and editing books
- Reactive form with validation
- Input/Output for parent-child communication

### Services

#### BookService

- Handles all HTTP requests to the backend API
- Error handling and response mapping
- Observable-based API

### Models

- **Book**: Main book interface
- **CreateBookDto**: Data structure for creating books
- **UpdateBookDto**: Data structure for updating books
- **ApiResponse<T>**: Generic API response wrapper

## 🧪 Development Commands

```bash
# Start development server
npm start

# Build for production
npm run build

# Build and watch for changes
npm run watch
```

## 🔄 Making Changes

### Adding a New Field

1. Update the model in `models/book.model.ts`
2. Update the form in `components/book-form/book-form.component.ts`
3. Update the display in `components/book-list/book-list.component.html`

### Changing the API URL

Update `src/environments/environment.ts`:

```typescript
export const environment = {
  production: false,
  apiUrl: "http://your-api-url/api",
};
```

## 🐛 Troubleshooting

### CORS Errors

Make sure the backend API has CORS enabled for `http://localhost:4200`

### API Connection Failed

1. Verify the backend is running on `http://localhost:5000`
2. Check the API URL in `environment.ts`
3. Check browser console for detailed errors

### Port Already in Use

If port 4200 is in use, Angular will automatically suggest another port, or you can specify one:

```bash
ng serve --port 4300
```

## 🎓 Learning Resources

- [Angular Documentation](https://angular.io/docs)
- [Angular Signals](https://angular.io/guide/signals)
- [Standalone Components](https://angular.io/guide/standalone-components)
- [Reactive Forms](https://angular.io/guide/reactive-forms)

## 📄 License

This project is created for educational purposes.

## 👥 Author

Created as part of the Book Management Application assignment.
