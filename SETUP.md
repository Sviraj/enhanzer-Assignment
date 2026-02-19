# 🚀 Complete Setup Guide

## Complete Installation & Running Instructions

Follow these steps to set up and run the entire Book Management Application.

---

## 📋 Prerequisites

### Check if you have the required software:

**For Backend:**

```powershell
dotnet --version
# Should show: 8.0.x or higher
```

If not installed: Download from https://dotnet.microsoft.com/download/dotnet/8.0

**For Frontend:**

```powershell
node --version
# Should show: v18.x or higher

npm --version
# Should show: 9.x or higher
```

If not installed: Download from https://nodejs.org/

---

## 🛠️ Installation Steps

### Step 1: Open Two Terminal Windows

You'll need two separate terminal windows - one for backend, one for frontend.

**Windows PowerShell** or **Command Prompt** works fine.

---

### Step 2: Setup and Run Backend (Terminal 1)

```powershell
# Navigate to backend folder
cd "c:\Users\Sachin\Desktop\enhanzer Assignment\backend"

# Restore dependencies
dotnet restore

# Build the project
dotnet build

# Run the backend
dotnet run
```

**Expected Output:**

```
info: Microsoft.Hosting.Lifetime[14]
      Now listening on: http://localhost:5000
info: Microsoft.Hosting.Lifetime[14]
      Now listening on: https://localhost:5001
```

**✅ Backend is ready when you see "Now listening on..."**

**Test it:** Open browser to `http://localhost:5000` - You should see Swagger UI

---

### Step 3: Setup and Run Frontend (Terminal 2)

**⚠️ Keep Terminal 1 running! Open a NEW terminal window.**

```powershell
# Navigate to frontend folder
cd "c:\Users\Sachin\Desktop\enhanzer Assignment\frontend"

# Install dependencies (first time only, may take 2-5 minutes)
npm install

# Start the development server
npm start
```

**Expected Output:**

```
** Angular Live Development Server is listening on localhost:4200 **
✔ Compiled successfully.
```

**✅ Frontend is ready when you see "Compiled successfully"**

The browser should automatically open to `http://localhost:4200`

If not, manually open: `http://localhost:4200`

---

## ✨ What You Should See

### Backend (http://localhost:5000)

- Swagger UI documentation page
- List of all available API endpoints
- Ability to test API directly

### Frontend (http://localhost:4200)

- Purple gradient background
- "Book Management System" header
- Three sample books displayed in cards:
  1. Clean Code
  2. The Pragmatic Programmer
  3. Design Patterns
- "Add New Book" button

---

## 🧪 Testing the Application

### Test 1: View Books

- You should see 3 pre-loaded sample books
- Each card shows: Title, Author, ISBN, Publication Date

### Test 2: Add a New Book

1. Click **"Add New Book"** button
2. Fill in the form:
   - **Title**: "My Test Book"
   - **Author**: "Test Author"
   - **ISBN**: "978-1234567890"
   - **Publication Date**: Any date
3. Click **"Add Book"**
4. ✅ New book should appear in the list

### Test 3: Edit a Book

1. Click the **✏️ (edit)** icon on any book card
2. Change the title or any field
3. Click **"Update Book"**
4. ✅ Changes should be reflected immediately

### Test 4: Delete a Book

1. Click the **🗑️ (delete)** icon on any book card
2. Click **OK** in the confirmation dialog
3. ✅ Book should be removed from the list

---

## 🎯 Verification Checklist

- [ ] Backend running on http://localhost:5000
- [ ] Frontend running on http://localhost:4200
- [ ] Can see 3 sample books
- [ ] Can add a new book successfully
- [ ] Can edit a book successfully
- [ ] Can delete a book successfully
- [ ] No errors in browser console (F12)
- [ ] No errors in terminal windows

---

## 🐛 Common Issues & Solutions

### Issue 1: "dotnet is not recognized"

**Solution:** Install .NET 8.0 SDK from https://dotnet.microsoft.com/download

### Issue 2: "npm is not recognized"

**Solution:** Install Node.js from https://nodejs.org/

### Issue 3: Port 5000 already in use (Backend)

**Solution:**

- Stop the other application using port 5000, OR
- Change port in `backend/Properties/launchSettings.json`

### Issue 4: Port 4200 already in use (Frontend)

**Solution:**

```powershell
# Use a different port
npm start -- --port 4300
# Then access: http://localhost:4300
```

### Issue 5: CORS error in browser

**Symptom:** Error in browser console mentioning "CORS" or "Access-Control-Allow-Origin"

**Solution:**

1. Make sure backend is running
2. Check that backend is on http://localhost:5000
3. Verify CORS settings in `backend/appsettings.json`

### Issue 6: "Cannot GET /api/books" error

**Solution:**

1. Ensure backend is running (check Terminal 1)
2. Test backend directly: http://localhost:5000/api/books
3. Check API URL in `frontend/src/environments/environment.ts`

### Issue 7: npm install fails

**Solution:**

```powershell
# Clear npm cache
npm cache clean --force

# Try again
npm install
```

### Issue 8: Blank page in browser

**Solution:**

1. Open browser console (F12)
2. Check for errors
3. Verify both backend and frontend are running
4. Hard refresh: Ctrl + Shift + R

---

## 🔄 Stopping the Application

### Stop Backend (Terminal 1):

Press **Ctrl + C**

### Stop Frontend (Terminal 2):

Press **Ctrl + C**

---

## 🔄 Restarting the Application

### Backend:

```powershell
cd "c:\Users\Sachin\Desktop\enhanzer Assignment\backend"
dotnet run
```

### Frontend:

```powershell
cd "c:\Users\Sachin\Desktop\enhanzer Assignment\frontend"
npm start
```

---

## 📁 Project Structure Overview

```
c:\Users\Sachin\Desktop\enhanzer Assignment\
├── backend/              ← ASP.NET Core API (runs on :5000)
│   ├── Controllers/     ← API endpoints
│   ├── Services/        ← Business logic
│   └── ...
│
├── frontend/            ← Angular App (runs on :4200)
│   ├── src/
│   │   ├── app/        ← Components & Services
│   │   └── ...
│   └── ...
│
└── README.md           ← This guide
```

---

## 🎓 Learning Tips

### Explore the Backend:

1. Open Swagger UI: http://localhost:5000
2. Try each API endpoint
3. See request/response formats

### Explore the Frontend:

1. Open browser DevTools (F12)
2. Go to Network tab
3. Perform actions (add/edit/delete)
4. See API calls being made

### Understanding the Code:

- **Backend**: Start with `Program.cs` → `Controllers/BooksController.cs`
- **Frontend**: Start with `main.ts` → `app.component.ts` → `components/`

---

## 📚 Documentation

- **Main Documentation**: `README.md` (root folder)
- **Backend Guide**: `backend/README.md`
- **Frontend Guide**: `frontend/README.md`
- **Backend Quick Start**: `backend/QUICKSTART.md`
- **Frontend Quick Start**: `frontend/QUICKSTART.md`

---

## ✅ Success Criteria

You've successfully set up the application when:

1. ✅ Backend runs without errors
2. ✅ Frontend compiles successfully
3. ✅ Browser shows the application
4. ✅ Can perform CRUD operations
5. ✅ No console errors

---

## 🎉 Next Steps

After successful setup:

1. Read the documentation files
2. Explore the code structure
3. Try modifying the UI styles
4. Add new features
5. Understand the architecture patterns used

---

## 📞 Need Help?

If you're stuck:

1. Check the error message in terminal
2. Check browser console (F12)
3. Review the troubleshooting section above
4. Check the detailed README files

---

## 🌟 Enjoy!

You now have a fully functional Book Management System!

**Happy Coding! 📚✨**
