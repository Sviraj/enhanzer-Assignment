# Quick Start Guide

## Running the Application

### 1. Navigate to the backend folder

```bash
cd "c:\Users\Sachin\Desktop\enhanzer Assignment\backend"
```

### 2. Run the application

```bash
dotnet run
```

The application will start and you'll see output like:

```
info: Microsoft.Hosting.Lifetime[14]
      Now listening on: http://localhost:5000
info: Microsoft.Hosting.Lifetime[14]
      Now listening on: https://localhost:5001
```

### 3. Access the API

- **Swagger UI**: Open your browser and navigate to `http://localhost:5000` or `https://localhost:5001`
- **API Base URL**: `http://localhost:5000/api/books`

## Testing the Endpoints

### Using Swagger UI (Recommended)

1. Open `http://localhost:5000` in your browser
2. You'll see all available endpoints
3. Click "Try it out" on any endpoint
4. Fill in the required parameters
5. Click "Execute" to test

### Available Endpoints from Swagger

#### GET /api/books

Returns all books in the system (includes 3 pre-seeded sample books)

#### GET /api/books/{id}

Returns a specific book by ID

Request: `/api/books/1`

#### POST /api/books

Creates a new book

Sample Request Body:

```json
{
  "title": "Domain-Driven Design",
  "author": "Eric Evans",
  "isbn": "978-0321125217",
  "publicationDate": "2003-08-20"
}
```

#### PUT /api/books/{id}

Updates an existing book

Request: `/api/books/4`

Sample Request Body:

```json
{
  "title": "Domain-Driven Design: Tackling Complexity",
  "author": "Eric Evans",
  "isbn": "978-0321125217",
  "publicationDate": "2003-08-20"
}
```

#### DELETE /api/books/{id}

Deletes a book

Request: `/api/books/4`

## Common Commands

### Build the project

```bash
dotnet build
```

### Run the project

```bash
dotnet run
```

### Clean build artifacts

```bash
dotnet clean
```

### Restore NuGet packages

```bash
dotnet restore
```

## Default Port Configuration

- HTTP: `http://localhost:5000`
- HTTPS: `https://localhost:5001`

You can change these in [Properties/launchSettings.json](Properties/launchSettings.json)

## CORS Configuration

The backend is configured to accept requests from:

- `http://localhost:4200` (Angular default port)

This is configured in [appsettings.json](appsettings.json)

## Sample Books (Pre-seeded)

The application starts with 3 sample books:

1. **Clean Code** by Robert C. Martin (ISBN: 978-0132350884)
2. **The Pragmatic Programmer** by Andrew Hunt and David Thomas (ISBN: 978-0135957059)
3. **Design Patterns** by Erich Gamma (ISBN: 978-0201633610)

## Troubleshooting

### Port already in use

If ports 5000 or 5001 are already in use:

1. Stop the other application using those ports, or
2. Change the ports in `Properties/launchSettings.json`

### CORS errors from frontend

If you see CORS errors:

1. Make sure the backend is running
2. Verify the Angular app is running on `http://localhost:4200`
3. Check `appsettings.json` for correct CORS configuration

## Next Steps

After setting up the backend:

1. Create the Angular frontend application
2. Configure the Angular app to use `http://localhost:5000/api/books`
3. Test the integration between frontend and backend

## Support

For issues or questions:

- Check the [README.md](README.md) for detailed documentation
- Review the Swagger UI for API documentation
- Check application logs in the console
