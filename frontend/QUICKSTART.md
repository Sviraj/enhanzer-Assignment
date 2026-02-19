# Quick Start Guide - Angular Frontend

## Prerequisites Check

Before starting, make sure you have:

- ✅ Node.js installed (v18+): Run `node --version`
- ✅ npm installed (v9+): Run `npm --version`
- ✅ Backend API running on `http://localhost:5000`

## Step-by-Step Setup

### 1. Navigate to Frontend Folder

```bash
cd "c:\Users\Sachin\Desktop\enhanzer Assignment\frontend"
```

### 2. Install Dependencies

```bash
npm install
```

This will install all required Angular packages. It may take a few minutes.

### 3. Start the Development Server

```bash
npm start
```

You should see output like:

```
** Angular Live Development Server is listening on localhost:4200, open your browser on http://localhost:4200/ **
✔ Compiled successfully.
```

### 4. Open in Browser

The application will automatically open in your default browser at:

```
http://localhost:4200
```

If it doesn't open automatically, manually navigate to the URL above.

## What You Should See

### On First Load:

1. A beautiful purple gradient background
2. "Book Management System" header
3. Three sample books (if backend is running):
   - Clean Code by Robert C. Martin
   - The Pragmatic Programmer by Andrew Hunt and David Thomas
   - Design Patterns by Erich Gamma

### Available Actions:

- **Click "Add New Book"** - Opens a form to create a new book
- **Click the edit icon (✏️)** - Edit an existing book
- **Click the delete icon (🗑️)** - Delete a book (with confirmation)

## Testing the Application

### Add a New Book:

1. Click "Add New Book" button
2. Fill in the form:
   - **Title**: "Test Book"
   - **Author**: "Test Author"
   - **ISBN**: "978-1234567890"
   - **Publication Date**: Select any date
3. Click "Add Book"
4. The new book should appear in the list

### Edit a Book:

1. Click the edit icon (✏️) on any book card
2. Modify any field
3. Click "Update Book"
4. Changes should be reflected immediately

### Delete a Book:

1. Click the delete icon (🗑️) on any book card
2. Confirm the deletion in the dialog
3. Book should be removed from the list

## Common Issues & Solutions

### Issue: "npm is not recognized"

**Solution**: Install Node.js from https://nodejs.org/

### Issue: Port 4200 already in use

**Solution**:

```bash
# Use a different port
ng serve --port 4300
```

### Issue: CORS error in browser console

**Solution**: Make sure backend is running and CORS is configured for `http://localhost:4200`

### Issue: "Cannot GET /api/books" error

**Solution**:

1. Check if backend is running: `http://localhost:5000/api/books`
2. Verify API URL in `src/environments/environment.ts`

### Issue: No books showing up

**Solution**:

1. Check browser console (F12) for errors
2. Verify backend is running
3. Check API URL configuration
4. Ensure backend is accessible at `http://localhost:5000`

## Development Workflow

### Making Changes:

1. Edit any file in the `src/` folder
2. Save the file
3. The browser will automatically reload with your changes

### Stopping the Server:

Press `Ctrl + C` in the terminal where `npm start` is running

### Restarting the Server:

```bash
npm start
```

## File Structure Overview

```
src/
├── app/
│   ├── components/
│   │   ├── book-list/          # Main list view
│   │   └── book-form/          # Add/Edit form
│   ├── models/                 # Data types
│   ├── services/               # API calls
│   └── app.component.ts        # Root component
├── environments/               # Configuration
│   ├── environment.ts          # Development config
│   └── environment.prod.ts     # Production config
├── index.html                  # Main HTML
├── main.ts                     # App bootstrap
└── styles.css                  # Global styles
```

## Next Steps

After successfully running the application:

1. **Explore the Code**:
   - Look at `src/app/components/book-list/book-list.component.ts` for component logic
   - Check `src/app/services/book.service.ts` for API integration
   - Review `src/app/models/book.model.ts` for data structures

2. **Try Advanced Features**:
   - Add form validation errors by submitting empty form
   - Test ISBN validation with invalid format
   - Try adding many books to test the responsive grid

3. **Customize the App**:
   - Change colors in `src/styles.css`
   - Modify the gradient in `src/app/app.component.ts`
   - Update card styling in `book-list.component.css`

## Useful Commands

```bash
# Install dependencies
npm install

# Start development server
npm start

# Build for production
npm run build

# Check for updates
npm outdated

# Update dependencies
npm update
```

## Browser DevTools

Press `F12` to open browser DevTools:

- **Console**: See errors and logs
- **Network**: Monitor API calls
- **Elements**: Inspect HTML/CSS

## Getting Help

If you encounter issues:

1. Check the browser console for errors (F12 → Console)
2. Review the terminal output where `npm start` is running
3. Verify backend is running and accessible
4. Check the full README.md for detailed documentation

## Summary

**To run the application:**

```bash
cd "c:\Users\Sachin\Desktop\enhanzer Assignment\frontend"
npm install
npm start
```

**Then open:** `http://localhost:4200`

**Make sure:** Backend is running at `http://localhost:5000`

Enjoy building your book library! 📚✨
