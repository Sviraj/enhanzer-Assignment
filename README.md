# 📚 Book Management Application

A full-stack web application for managing a collection of books with CRUD operations. Built with **Angular 17+** for the frontend and **ASP.NET Core Web API** for the backend.

## 🎯 Project Overview

This application allows users to:

- ✅ View a list of all books
- ✅ Add new books to the collection
- ✅ Edit existing book information
- ✅ Delete books from the collection
- ✅ View detailed book information (Title, Author, ISBN, Publication Date)

## 🏗️ Technology Stack

### Frontend

- **Angular 17+**
  - Standalone Components
  - Signals for reactive state management
  - New control flow syntax (@if, @for)
  - Reactive Forms
  - HttpClient for API communication
- **TypeScript**
- **CSS3** with modern styling

### Backend

- **ASP.NET Core 8.0**
  - Web API
  - RESTful architecture
  - Clean Architecture pattern
- **C#**
- **In-memory data storage** (ConcurrentDictionary)

## 📁 Project Structure

```
enhanzer Assignment/
├── backend/                    # ASP.NET Core Web API
│   ├── Controllers/           # API endpoints
│   ├── Services/             # Business logic layer
│   ├── Repositories/         # Data access layer
│   ├── Models/               # Domain entities
│   ├── DTOs/                 # Data Transfer Objects
│   ├── Interfaces/           # Contracts/Abstractions
│   ├── Middleware/           # Error handling
│   ├── Extensions/           # Service configurations
│   ├── Properties/           # Launch settings
│   ├── Program.cs            # Application entry point
│   ├── appsettings.json      # Configuration
│   ├── README.md             # Backend documentation
│   └── QUICKSTART.md         # Backend quick start
│
└── frontend/                  # Angular Application
    ├── src/
    │   ├── app/
    │   │   ├── components/   # UI Components
    │   │   ├── models/       # TypeScript interfaces
    │   │   ├── services/     # API services
    │   │   └── app.component.ts
    │   ├── environments/     # Environment configs
    │   ├── index.html        # Main HTML
    │   ├── main.ts          # Bootstrap file
    │   └── styles.css       # Global styles
    ├── angular.json          # Angular configuration
    ├── package.json          # Dependencies
    ├── tsconfig.json         # TypeScript config
    ├── README.md            # Frontend documentation
    └── QUICKSTART.md        # Frontend quick start
```

## 🚀 Quick Start

### Prerequisites

**For Backend:**

- [.NET 8.0 SDK](https://dotnet.microsoft.com/download/dotnet/8.0) or later

**For Frontend:**

- [Node.js](https://nodejs.org/) (v18.0.0 or later)
- npm (v9.0.0 or later)

### Running the Application

#### 1. Start the Backend (Terminal 1)

```bash
cd backend
dotnet restore
dotnet build
dotnet run
```

Backend will run on:

- HTTP: `http://localhost:5000`
- HTTPS: `https://localhost:5001`
- Swagger UI: `http://localhost:5000`

#### 2. Start the Frontend (Terminal 2)

```bash
cd frontend
npm install
npm start
```

Frontend will run on:

- `http://localhost:4200`

#### 3. Access the Application

Open your browser and navigate to:

```
http://localhost:4200
```

## 📚 API Documentation

### Endpoints

| Method | Endpoint          | Description             |
| ------ | ----------------- | ----------------------- |
| GET    | `/api/books`      | Get all books           |
| GET    | `/api/books/{id}` | Get a specific book     |
| POST   | `/api/books`      | Create a new book       |
| PUT    | `/api/books/{id}` | Update an existing book |
| DELETE | `/api/books/{id}` | Delete a book           |

### Book Model

```json
{
  "id": 1,
  "title": "Clean Code",
  "author": "Robert C. Martin",
  "isbn": "978-0132350884",
  "publicationDate": "2008-08-01T00:00:00",
  "createdAt": "2026-02-20T10:30:00Z",
  "updatedAt": null
}
```

## ✨ Key Features

### Backend Features

- ✅ **Clean Architecture** - Separation of concerns with layered architecture
- ✅ **Repository Pattern** - Abstraction of data access
- ✅ **Service Layer** - Centralized business logic
- ✅ **Dependency Injection** - Built-in ASP.NET Core DI
- ✅ **Global Error Handling** - Centralized exception handling
- ✅ **Swagger Documentation** - Interactive API documentation
- ✅ **CORS Support** - Configured for Angular frontend
- ✅ **Data Validation** - Model validation with Data Annotations
- ✅ **Structured Logging** - Throughout the application
- ✅ **Thread-Safe Storage** - Using ConcurrentDictionary

### Frontend Features

- ✅ **Modern Angular (17+)** - Latest features and best practices
- ✅ **Standalone Components** - No NgModules required
- ✅ **Signals** - Reactive state management
- ✅ **New Control Flow** - @if, @for syntax
- ✅ **Reactive Forms** - With comprehensive validation
- ✅ **Responsive Design** - Mobile-friendly interface
- ✅ **Beautiful UI** - Modern gradient design
- ✅ **Loading States** - Visual feedback during operations
- ✅ **Error Handling** - User-friendly error messages
- ✅ **Type Safety** - Full TypeScript support

## 🎨 UI/UX Features

- **Modern Design** - Beautiful purple gradient background
- **Card-Based Layout** - Clean, organized book display
- **Modal Forms** - Smooth add/edit dialogs
- **Hover Effects** - Interactive animations
- **Responsive Grid** - Adapts to all screen sizes
- **Loading Spinners** - Clear operation feedback
- **Confirmation Dialogs** - Safe delete operations
- **Empty States** - Helpful messages when no data exists

## 📖 Sample Data

The backend comes pre-seeded with sample books:

1. **Clean Code**
   - Author: Robert C. Martin
   - ISBN: 978-0132350884
   - Published: August 1, 2008

2. **The Pragmatic Programmer**
   - Author: Andrew Hunt and David Thomas
   - ISBN: 978-0135957059
   - Published: September 13, 2019

3. **Design Patterns**
   - Author: Erich Gamma
   - ISBN: 978-0201633610
   - Published: October 31, 1994

## 🧪 Testing the Application

### Using Swagger (Backend Testing)

1. Navigate to `http://localhost:5000`
2. Explore and test all API endpoints
3. View request/response schemas

### Using the Frontend

1. **Add a Book**: Click "Add New Book", fill the form, submit
2. **Edit a Book**: Click the edit icon (✏️) on any book card
3. **Delete a Book**: Click the delete icon (🗑️) and confirm
4. **View Books**: See all books in a responsive grid

## 🔧 Configuration

### Backend Configuration

Edit `backend/appsettings.json`:

```json
{
  "Cors": {
    "AllowedOrigins": ["http://localhost:4200"]
  }
}
```

### Frontend Configuration

Edit `frontend/src/environments/environment.ts`:

```typescript
export const environment = {
  production: false,
  apiUrl: "http://localhost:5000/api",
};
```

## 📝 Development Guide

### Adding New Features

**Backend:**

1. Add/modify model in `Models/`
2. Update DTO in `DTOs/`
3. Modify repository in `Repositories/`
4. Update service in `Services/`
5. Modify controller in `Controllers/`

**Frontend:**

1. Update model in `models/book.model.ts`
2. Modify service in `services/book.service.ts`
3. Update component logic
4. Modify component template

## 🛠️ Architecture Patterns

### Backend Architecture

- **Repository Pattern**: Data access abstraction
- **Service Layer Pattern**: Business logic separation
- **Dependency Injection**: Loose coupling and testability
- **DTO Pattern**: API contract separation
- **Middleware Pattern**: Cross-cutting concerns

### Frontend Architecture

- **Component-Based**: Reusable UI components
- **Service Pattern**: Centralized API calls
- **Reactive Programming**: RxJS observables
- **Signal-Based State**: Modern reactive state management

## 📊 Project Statistics

- **Backend Files**: ~15 C# files
- **Frontend Components**: 2 main components
- **API Endpoints**: 5 RESTful endpoints
- **Lines of Code**: ~1500+ total

## 🐛 Troubleshooting

### Backend Issues

**Port already in use:**

- Change ports in `Properties/launchSettings.json`

**Build errors:**

```bash
dotnet clean
dotnet restore
dotnet build
```

### Frontend Issues

**CORS errors:**

- Ensure backend CORS is configured for `http://localhost:4200`
- Check both services are running

**API connection failed:**

- Verify backend is running on `http://localhost:5000`
- Check API URL in `environment.ts`

**Port 4200 in use:**

```bash
ng serve --port 4300
```

## 📚 Documentation

- [Backend Documentation](backend/README.md)
- [Frontend Documentation](frontend/README.md)
- [Backend Quick Start](backend/QUICKSTART.md)
- [Frontend Quick Start](frontend/QUICKSTART.md)

## 🔮 Future Enhancements

### Backend

- [ ] Add database persistence (SQL Server/PostgreSQL)
- [ ] Implement authentication & authorization
- [ ] Add pagination and filtering
- [ ] Implement caching (Redis)
- [ ] Add unit and integration tests
- [ ] API versioning
- [ ] Rate limiting

### Frontend

- [ ] Add search functionality
- [ ] Implement sorting and filtering
- [ ] Add pagination
- [ ] Dark mode support
- [ ] Export to PDF/Excel
- [ ] Book cover images
- [ ] Advanced form validation
- [ ] Unit tests (Jasmine/Karma)
- [ ] E2E tests (Cypress)

## 📄 License

This project is created for educational purposes as part of the Book Management Application assignment.

## 👥 Author

Created by Sachin for the Enhanzer Assignment.

## 🙏 Acknowledgments

- Angular Team for the amazing framework
- Microsoft for ASP.NET Core
- Community for best practices and patterns

---

**Happy Coding! 📚✨**
