# Book Management API - Backend

A RESTful API built with ASP.NET Core for managing a collection of books. This backend provides CRUD operations and follows industry-standard architecture patterns.

## 🏗️ Architecture

This project follows **Clean Architecture** principles with clear separation of concerns:

```
backend/
├── Controllers/          # API endpoints and request handling
├── Services/            # Business logic layer
├── Repositories/        # Data access layer
├── Models/              # Domain entities
├── DTOs/                # Data Transfer Objects
├── Interfaces/          # Contracts and abstractions
├── Middleware/          # Custom middleware components
├── Extensions/          # Service configuration extensions
└── Properties/          # Launch settings
```

## 🔑 Key Features

- **RESTful API Design**: Standard HTTP methods for CRUD operations
- **Clean Architecture**: Separation of concerns with layered architecture
- **Dependency Injection**: Built-in ASP.NET Core DI container
- **Repository Pattern**: Abstraction of data access logic
- **Service Layer**: Centralized business logic
- **Global Error Handling**: Centralized exception handling middleware
- **API Documentation**: Swagger/OpenAPI integration
- **CORS Support**: Configured for Angular frontend
- **Data Validation**: Model validation with Data Annotations
- **Logging**: Structured logging throughout the application
- **In-Memory Storage**: Thread-safe concurrent dictionary for data storage

## 📋 Prerequisites

- [.NET 8.0 SDK](https://dotnet.microsoft.com/download/dotnet/8.0) or later
- A code editor (Visual Studio, VS Code, or Rider)

## 🚀 Getting Started

### 1. Restore Dependencies

```bash
dotnet restore
```

### 2. Build the Project

```bash
dotnet build
```

### 3. Run the Application

```bash
dotnet run
```

The API will be available at:

- HTTP: `http://localhost:5000`
- HTTPS: `https://localhost:5001`
- Swagger UI: `http://localhost:5000` or `https://localhost:5001`

## 📚 API Endpoints

### Books

| Method | Endpoint          | Description               |
| ------ | ----------------- | ------------------------- |
| GET    | `/api/books`      | Get all books             |
| GET    | `/api/books/{id}` | Get a specific book by ID |
| POST   | `/api/books`      | Create a new book         |
| PUT    | `/api/books/{id}` | Update an existing book   |
| DELETE | `/api/books/{id}` | Delete a book             |

## 📝 Book Model

```json
{
  "id": 1,
  "title": "Clean Code",
  "author": "Robert C. Martin",
  "isbn": "978-0132350884",
  "publicationDate": "2008-08-01T00:00:00",
  "createdAt": "2026-02-19T10:30:00Z",
  "updatedAt": null
}
```

## 🔧 API Request Examples

### Create a Book

```bash
POST /api/books
Content-Type: application/json

{
  "title": "Clean Code",
  "author": "Robert C. Martin",
  "isbn": "978-0132350884",
  "publicationDate": "2008-08-01"
}
```

### Update a Book

```bash
PUT /api/books/1
Content-Type: application/json

{
  "title": "Clean Code: A Handbook of Agile Software Craftsmanship",
  "author": "Robert C. Martin",
  "isbn": "978-0132350884",
  "publicationDate": "2008-08-01"
}
```

### Delete a Book

```bash
DELETE /api/books/1
```

## 🛠️ Project Structure Details

### Controllers Layer

- **BooksController**: Handles HTTP requests and responses for book operations

### Services Layer

- **IBookService**: Interface defining business logic operations
- **BookService**: Implementation of business logic, validation, and orchestration

### Repository Layer

- **IBookRepository**: Interface for data access operations
- **BookRepository**: In-memory implementation using ConcurrentDictionary

### Models & DTOs

- **Book**: Domain entity representing a book
- **BookDTO**: Data transfer object for reading book data
- **CreateBookDTO**: DTO for creating a new book
- **UpdateBookDTO**: DTO for updating an existing book
- **ApiResponse<T>**: Standard response wrapper

### Middleware

- **ErrorHandlingMiddleware**: Global exception handling and error responses

### Extensions

- **ServiceExtensions**: Configuration methods for DI, CORS, and Swagger

## ✅ Data Validation

The API includes comprehensive validation:

- Required fields validation
- String length constraints
- ISBN format validation (supports ISBN-10 and ISBN-13)
- Date format validation
- Duplicate ISBN prevention

## 🔒 CORS Configuration

CORS is configured to allow requests from:

- `http://localhost:4200` (Angular default port)

You can modify allowed origins in [appsettings.json](appsettings.json):

```json
{
  "Cors": {
    "AllowedOrigins": ["http://localhost:4200"]
  }
}
```

## 📖 Sample Data

The application includes pre-seeded sample data:

1. "Clean Code" by Robert C. Martin
2. "The Pragmatic Programmer" by Andrew Hunt and David Thomas
3. "Design Patterns" by Erich Gamma

## 🧪 Testing the API

### Using Swagger UI

1. Run the application
2. Navigate to `http://localhost:5000` or `https://localhost:5001`
3. Use the interactive Swagger UI to test endpoints

### Using curl

```bash
# Get all books
curl http://localhost:5000/api/books

# Get a specific book
curl http://localhost:5000/api/books/1

# Create a book
curl -X POST http://localhost:5000/api/books \
  -H "Content-Type: application/json" \
  -d '{"title":"New Book","author":"John Doe","isbn":"978-1234567890","publicationDate":"2024-01-01"}'

# Update a book
curl -X PUT http://localhost:5000/api/books/1 \
  -H "Content-Type: application/json" \
  -d '{"title":"Updated Book","author":"John Doe","isbn":"978-1234567890","publicationDate":"2024-01-01"}'

# Delete a book
curl -X DELETE http://localhost:5000/api/books/1
```

## 🏛️ Design Patterns Used

1. **Repository Pattern**: Abstracts data access logic
2. **Dependency Injection**: Loose coupling and testability
3. **Service Layer Pattern**: Centralized business logic
4. **DTO Pattern**: Separates internal models from API contracts
5. **Middleware Pattern**: Cross-cutting concerns (error handling)

## 📦 Dependencies

- **Microsoft.AspNetCore.OpenApi** (8.0.0): OpenAPI support
- **Swashbuckle.AspNetCore** (6.5.0): Swagger/OpenAPI documentation

## 🔮 Future Enhancements

- [ ] Add database persistence (Entity Framework Core)
- [ ] Implement authentication and authorization
- [ ] Add pagination and filtering
- [ ] Implement caching
- [ ] Add unit and integration tests
- [ ] Add search functionality
- [ ] Implement rate limiting
- [ ] Add API versioning

## 📄 License

This project is created for educational purposes.

## 👥 Author

Created as part of the Book Management Application assignment.
