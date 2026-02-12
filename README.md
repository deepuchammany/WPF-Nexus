# Book Dashboard - WPF + API Application

A comprehensive demonstration of a clean, modular .NET solution consisting of a WPF MVVM desktop application and a .NET Web API backend.

## Overview

The **Book Dashboard** application showcases modern .NET development patterns with:
- **WPF Desktop Application** - Rich, responsive UI built with MVVM pattern
- **.NET Web API** - RESTful backend with CORS support
- **Shared Models** - Code reuse through a dedicated models library
- **CRUD Operations** - Complete Create, Read, Update, Delete functionality
- **Advanced Features** - Search, sorting, loading states, and error handling

## Architecture

```
WPF-Nexus/
├── BookDashboard.API/           # REST API Backend
│   ├── Program.cs               # API configuration and endpoints
│   ├── BookService.cs           # Business logic for book operations
│   └── Properties/
│       └── launchSettings.json
├── BookDashboard.WPF/           # WPF Desktop Application
│   ├── MainWindow.xaml          # Main UI
│   ├── MainWindow.xaml.cs       # Code-behind
│   ├── ViewModels/
│   │   ├── MainViewModel.cs     # Main view model with business logic
│   │   ├── ViewModelBase.cs     # Base class with INotifyPropertyChanged
│   │   └── RelayCommand.cs      # ICommand implementation
│   ├── Services/
│   │   └── BookApiService.cs    # HTTP client for API communication
│   └── Converters/
│       └── BoolToVisibilityConverter.cs  # XAML value converters
└── BookDashboard.Shared/        # Shared Models & DTOs
    ├── Book.cs                  # Book entity model
    └── ApiResponse.cs           # Generic API response wrapper
```

## Technology Stack

- **.NET 9.0** - Latest framework
- **ASP.NET Core** - Web API
- **WPF** - Desktop UI framework
- **XAML** - UI markup language
- **JSON** - Data serialization
- **LINQ** - Data querying and manipulation

## Features

### 1. Book Management
- **View Books** - Display all books in an interactive DataGrid
- **Add Books** - Create new book entries with complete details
- **Edit Books** - Modify existing book information
- **Delete Books** - Remove books with confirmation dialog
- **Search** - Real-time search by title, author, or description
- **Sort** - Sort by title, author, price, or publication year

### 2. Data Fields
Each book includes:
- **ID** - Unique identifier
- **Title** - Book title (required)
- **Author** - Author name (required)
- **Description** - Optional book description
- **Price** - Book price
- **Year Published** - Publication year
- **ISBN** - ISBN identifier

### 3. User Experience
- **Loading Indicator** - Visual feedback during API calls
- **Error Messages** - Clear error reporting for user actions
- **Responsive UI** - Modern, clean interface with emoji icons
- **Modal Dialog** - Dedicated form for adding/editing books
- **Form Validation** - Required field validation
- **Confirmation Dialogs** - Confirm destructive operations

### 4. Search & Filter
- **Real-time Search** - Results update as you type
- **Multi-field Search** - Search across title, author, and description
- **Sort Options** - 4 sorting criteria with ascending/descending toggle
- **Persistent Filters** - Filters apply immediately

## API Endpoints

### Base URL
```
https://localhost:7131/api/books
```

### Endpoints

#### Get All Books
```http
GET /api/books?search={search}&sortBy={sortBy}&ascending={ascending}
```
**Query Parameters:**
- `search` (optional): Search term for title/author/description
- `sortBy` (optional): Sort field - "title", "author", "price", "year"
- `ascending` (optional): Sort direction - true/false (default: true)

**Response:**
```json
{
  "data": [
    {
      "id": 1,
      "title": "The Great Gatsby",
      "author": "F. Scott Fitzgerald",
      "description": "A classic American novel",
      "price": 10.99,
      "yearPublished": 1925,
      "isbn": "978-0743273565"
    }
  ],
  "success": true,
  "message": "Retrieved 5 books"
}
```

#### Get Single Book
```http
GET /api/books/{id}
```

#### Create Book
```http
POST /api/books
Content-Type: application/json

{
  "title": "New Book Title",
  "author": "Author Name",
  "description": "Description",
  "price": 14.99,
  "yearPublished": 2024,
  "isbn": "978-1234567890"
}
```

#### Update Book
```http
PUT /api/books/{id}
Content-Type: application/json

{
  "title": "Updated Title",
  "author": "Author Name",
  ...
}
```

#### Delete Book
```http
DELETE /api/books/{id}
```

## Getting Started

### Prerequisites
- .NET 9.0 SDK
- Visual Studio 2022 or VS Code
- Windows OS (for WPF)

### Installation & Setup

1. **Clone and Navigate**
   ```powershell
   cd WPF-Nexus
   ```

2. **Restore Dependencies**
   ```powershell
   dotnet restore
   ```

3. **Build Solution**
   ```powershell
   dotnet build
   ```

### Running the Application

#### Start API Server (Terminal 1)
```powershell
cd BookDashboard.API
dotnet run
```
The API will start on: `https://localhost:7131`

#### Start WPF Application (Terminal 2)
```powershell
cd BookDashboard.WPF
dotnet run
```

The WPF application will launch automatically and connect to the API.

## Usage Guide

### Adding a Book
1. Click the **"➕ Add Book"** button
2. Fill in the required fields (Title and Author)
3. Optionally add Description, Price, Year, and ISBN
4. Click **"Save"** to create the book

### Editing a Book
1. Select a book from the list by clicking on it
2. Click the **"✏️ Edit"** button
3. Modify the book details
4. Click **"Save"** to update

### Deleting a Book
1. Select a book from the list
2. Click the **"🗑️ Delete"** button
3. Confirm the deletion in the popup dialog

### Searching Books
1. Type in the **"Search:"** field
2. Results update automatically as you type
3. Search works across title, author, and description

### Sorting Books
1. Select a sort field from the **"Sort By:"** dropdown
   - Title (default)
   - Author
   - Price
   - Year
2. Use the **"Ascending"** checkbox to toggle sort direction

## Code Examples

### Creating a Book via API
```csharp
var book = new Book
{
    Title = "The Hobbit",
    Author = "J.R.R. Tolkien",
    Description = "A fantasy adventure",
    Price = 11.99m,
    YearPublished = 1937,
    ISBN = "978-0547928227"
};

var result = await apiService.CreateBookAsync(book);
```

### Adding Command to ViewModel
```csharp
public MainViewModel()
{
    AddCommand = new RelayCommand(_ => StartAddBook());
}

private void StartAddBook()
{
    EditingBook = new Book { Title = "", Author = "" };
    IsEditing = true;
}
```

### WPF Data Binding
```xaml
<DataGrid ItemsSource="{Binding Books}" 
          SelectedItem="{Binding SelectedBook}"
          AutoGenerateColumns="False">
    <DataGrid.Columns>
        <DataGridTextColumn Header="Title" Binding="{Binding Title}" />
        <DataGridTextColumn Header="Author" Binding="{Binding Author}" />
        <DataGridTextColumn Header="Price" 
                            Binding="{Binding Price, StringFormat='${0:F2}'}" />
    </DataGrid.Columns>
</DataGrid>
```

## Architecture Patterns

### 1. MVVM (Model-View-ViewModel)
The WPF application follows the MVVM pattern:
- **Model**: `Book.cs` - Data entity
- **ViewModel**: `MainViewModel.cs` - Business logic and state management
- **View**: `MainWindow.xaml` - User interface

### 2. Repository/Service Pattern
- `BookApiService.cs` - Abstracts HTTP communication
- `BookService.cs` - Server-side business logic

### 3. Dependency Injection
Commands and services are injected into ViewModels through constructors

### 4. Async/Await
All API calls use async patterns to prevent UI blocking

### 5. Error Handling
- Try-catch blocks in all async operations
- User-friendly error messages displayed in UI
- Validation at both UI and API levels

## Error Handling

The application includes comprehensive error handling:

1. **Validation Errors** - Required fields checked before submission
2. **Network Errors** - Timeout and connection issues handled gracefully
3. **API Errors** - Server responses converted to user-friendly messages
4. **UI Errors** - Displayed in red error banner

Example error display:
```
Error loading books: Unable to connect to the server at https://localhost:7131
```

## Testing the Application

### Manual Testing Checklist

#### Add New Book
- [ ] Click "Add Book" button
- [ ] Fill in Title and Author
- [ ] Enter additional details (Price, Year, ISBN)
- [ ] Click Save
- [ ] Verify book appears in list
- [ ] Check loading indicator appears/disappears

#### Edit Book
- [ ] Select a book from list
- [ ] Click "Edit" button
- [ ] Modify fields
- [ ] Click Save
- [ ] Verify changes appear in list

#### Delete Book
- [ ] Select a book
- [ ] Click "Delete" button
- [ ] Confirm deletion
- [ ] Verify book removed from list

#### Search Functionality
- [ ] Type in search box
- [ ] Verify results update in real-time
- [ ] Search by different field types
- [ ] Clear search to see all books

#### Sort Functionality
- [ ] Sort by Title, Author, Price, Year
- [ ] Toggle Ascending/Descending
- [ ] Verify sort order changes immediately
- [ ] Search and sort together

#### Error Handling
- [ ] Disconnect from API
- [ ] Attempt operation
- [ ] Verify error message appears
- [ ] Reconnect API
- [ ] Verify functionality restored

## Performance Considerations

1. **Caching** - Consider caching book list for repeated requests
2. **Pagination** - For large datasets, implement pagination
3. **Debouncing** - Search input debouncing to reduce API calls
4. **Threading** - All API calls are async to prevent UI freeze

## Future Enhancements

1. **Database Persistence** - Replace in-memory storage with database (EF Core + SQL Server)
2. **Authentication** - Add user login and authorization
3. **Advanced Filtering** - More filter options (genre, rating range, etc.)
4. **Bulk Operations** - Import/Export books from CSV
5. **Export Reports** - Generate PDF/Excel reports
6. **Real-time Updates** - SignalR for live data updates
7. **Pagination** - Support for large datasets
8. **Unit Tests** - Comprehensive test coverage
9. **API Documentation** - Swagger/OpenAPI integration
10. **Internationalization** - Multi-language support

## Troubleshooting

### API Won't Start
- Ensure port 5165 and 7131 are available
- Check Windows Firewall settings
- Verify .NET 9.0 is installed: `dotnet --version`

### WPF Won't Connect to API
- Verify API is running on https://localhost:7131
- Check certificate validation in BookApiService
- Review error message in UI

### Books Not Showing
- Ensure API is responding: `curl https://localhost:7131/api/books`
- Check browser DevTools for network errors
- Verify API returns data in expected format

### CORS Issues
- Confirm CORS policy is enabled in API
- Check allowed origins match client URL

## Project Structure

```
BookDashboard.API/
├── Program.cs              - API setup and endpoints
├── BookService.cs          - Book CRUD operations
└── Properties/
    └── launchSettings.json - Launch configuration

BookDashboard.WPF/
├── MainWindow.xaml        - UI definition
├── MainWindow.xaml.cs     - Code-behind
├── ViewModels/
│   ├── MainViewModel.cs   - Main logic
│   ├── ViewModelBase.cs   - MVVM base class
│   └── RelayCommand.cs    - Command implementation
├── Services/
│   └── BookApiService.cs  - API client
└── Converters/
    └── BoolToVisibilityConverter.cs - UI converters

BookDashboard.Shared/
├── Book.cs                - Book entity
└── ApiResponse.cs         - Response wrapper
```

## Summary

This Book Dashboard application demonstrates:
✅ Clean architecture with separation of concerns
✅ Modern MVVM pattern implementation in WPF
✅ RESTful API design with proper HTTP methods
✅ Async/await patterns for responsive UI
✅ Comprehensive error handling
✅ Real-time search and filtering
✅ User-friendly dialogs and confirmations
✅ Responsive, professional UI design

The application is production-ready in terms of architecture and can be extended with database persistence, authentication, and advanced features as needed.
