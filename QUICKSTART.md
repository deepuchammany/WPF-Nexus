# Quick Start Guide

## 5-Minute Setup

### 1. Prerequisites
- .NET 9.0 SDK installed
- Windows OS
- Port 5165 and 7131 available

### 2. Clone & Build
```powershell
cd WPF-Nexus
dotnet build
```

### 3. Run API (Terminal 1)
```powershell
cd BookDashboard.API
dotnet run
```
✅ API starts on: `https://localhost:7131`

### 4. Run WPF App (Terminal 2)
```powershell
cd BookDashboard.WPF
dotnet run
```
✅ Application window opens automatically

## What You'll See

### At Startup
- Sample books loaded from API (5 books)
- Clean, modern interface
- Search and sort controls ready to use

### Interactive Features

#### 1. Search (Left side)
- Type book title, author, or description
- Results update instantly

#### 2. Sort Dropdown
- Title, Author, Price, Year
- Click "Ascending" to toggle direction

#### 3. Action Buttons
- **➕ Add Book** - Create new book
- **✏️ Edit** - Modify selected book
- **🗑️ Delete** - Remove selected book

### Try It Out

1. **Add a book**
   - Click "Add Book"
   - Fill Title: "My Book", Author: "Me"
   - Click Save

2. **Search**
   - Type "gatsby" → Great Gatsby appears
   - Type "author" → Filter by author

3. **Sort**
   - Select "Price" → Sorts by price
   - Toggle "Ascending" → Reverse order

4. **Edit**
   - Click any book in list
   - Click "Edit"
   - Change price to 15.99
   - Click Save

5. **Delete**
   - Select any book
   - Click "Delete"
   - Confirm deletion

## Project Files Created

### API
- `BookDashboard.API/Program.cs` - REST endpoints
- `BookDashboard.API/BookService.cs` - In-memory data + search/sort logic

### WPF
- `BookDashboard.WPF/MainWindow.xaml` - UI layout
- `BookDashboard.WPF/ViewModels/MainViewModel.cs` - MVVM logic
- `BookDashboard.WPF/Services/BookApiService.cs` - HTTP client

### Shared
- `BookDashboard.Shared/Book.cs` - Book model
- `BookDashboard.Shared/ApiResponse.cs` - Response wrapper

## Architecture Highlights

```
┌─────────────────┐
│   WPF App       │ ◄──── User interacts with UI
│  (MVVM Pattern) │       Display books, search, sort
└────────┬────────┘
         │ HTTP/JSON
         ▼
┌─────────────────┐
│  .NET API       │ ◄──── Process CRUD operations
│  (REST Endpoints)       Search/Sort logic
└────────┬────────┘
         │ In-Memory
         ▼
┌─────────────────┐
│  Book Service   │ ◄──── Business logic
│  (Data Storage) │       5 sample books
└─────────────────┘
```

## Key Features Demonstrated

### 1. MVVM Pattern ✓
- Separation of UI and business logic
- Data binding via INotifyPropertyChanged
- Commands for user actions

### 2. Async Operations ✓
- Non-blocking API calls
- Loading indicator shows during requests
- Responsive UI at all times

### 3. Error Handling ✓
- Try-catch blocks throughout
- User-friendly error messages
- Validation before save

### 4. CRUD Operations ✓
- **Create** - Add new books
- **Read** - Display books with search
- **Update** - Edit existing books
- **Delete** - Remove books with confirmation

### 5. Advanced Filtering ✓
- Real-time search
- Multiple sort options
- Combined search + sort

## Stopping the Application

### Stop API
- In API terminal: Press `Ctrl+C`

### Stop WPF
- Close the application window
- Or press `Ctrl+C` in WPF terminal

## Common Issues & Solutions

| Issue | Solution |
|-------|----------|
| "Port already in use" | Change port in launchSettings.json |
| "API connection failed" | Verify API is running on port 7131 |
| "Books not loading" | Check error message in red banner |
| "Button clicks not working" | Ensure a book is selected |

## Next Steps

After exploring the demo:

1. **Read** [README.md](README.md) for full documentation
2. **Extend** the application with:
   - Database (Entity Framework Core)
   - Authentication (JWT)
   - More book fields (Genre, ISBN validator, etc.)
   - Unit tests
3. **Deploy** to production with:
   - Real database
   - Secure API endpoint
   - Compiled executable

## File Locations

```
WPF-Nexus/
├── BookDashboard.API/
│   ├── Program.cs              ← API endpoints
│   ├── BookService.cs          ← Business logic
│   └── Properties/launchSettings.json
├── BookDashboard.WPF/
│   ├── MainWindow.xaml         ← UI design
│   ├── ViewModels/MainViewModel.cs ← Data logic
│   ├── Services/BookApiService.cs  ← HTTP client
│   └── Converters/            ← UI converters
├── BookDashboard.Shared/
│   ├── Book.cs                 ← Data model
│   └── ApiResponse.cs          ← Response wrapper
└── README.md                   ← Full documentation
```

## API Examples

### Get All Books
```bash
curl https://localhost:7131/api/books
```

### Search for Gatsby
```bash
curl "https://localhost:7131/api/books?search=gatsby"
```

### Sort by Price (Descending)
```bash
curl "https://localhost:7131/api/books?sortBy=price&ascending=false"
```

### Create Book
```bash
curl -X POST https://localhost:7131/api/books \
  -H "Content-Type: application/json" \
  -d '{
    "title": "New Book",
    "author": "Author Name",
    "price": 19.99,
    "yearPublished": 2024
  }'
```

## Success Criteria ✓

After running the application, you should be able to:

- [ ] See 5 sample books in the DataGrid
- [ ] Search for books by typing in search box
- [ ] Sort books by different columns
- [ ] Add a new book successfully
- [ ] Edit an existing book
- [ ] Delete a book with confirmation
- [ ] See loading indicator during operations
- [ ] Receive error messages for validation failures
- [ ] All buttons work when book is selected
- [ ] Search and sort work together

**Congratulations!** You've successfully run a modern .NET WPF + API application! 🎉
