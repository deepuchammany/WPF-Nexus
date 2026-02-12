# Architecture Overview

## System Design

```
┌────────────────────────────────────────────────────────────────┐
│                     WPF Desktop Application                     │
│                                                                 │
│  ┌──────────────────────────────────────────────────────────┐  │
│  │                    MainWindow (XAML)                     │  │
│  │  - DataGrid for book list                               │  │
│  │  - Search and sort controls                             │  │
│  │  - Add/Edit/Delete buttons                              │  │
│  │  - Modal dialog for book editing                        │  │
│  └──────────────────┬───────────────────────────────────────┘  │
│                     │ Data Binding                              │
│                     ▼                                           │
│  ┌──────────────────────────────────────────────────────────┐  │
│  │              MainViewModel (C#)                          │  │
│  │  - ObservableCollection<Book>                           │  │
│  │  - RelayCommand implementations                         │  │
│  │  - Business logic (add, edit, delete, search, sort)    │  │
│  │  - Loading and error state management                   │  │
│  └──────────────────┬───────────────────────────────────────┘  │
│                     │ HTTP Calls                                │
└─────────────────────┼────────────────────────────────────────────┘
                      │
                      │ HTTPS/JSON (Port 7131)
                      ▼
┌────────────────────────────────────────────────────────────────┐
│                  ASP.NET Core Web API                           │
│                                                                 │
│  ┌──────────────────────────────────────────────────────────┐  │
│  │              Program.cs - Endpoint Mapping               │  │
│  │  - GET /api/books (with search, sort, pagination)      │  │
│  │  - GET /api/books/{id}                                 │  │
│  │  - POST /api/books (create new book)                   │  │
│  │  - PUT /api/books/{id} (update book)                   │  │
│  │  - DELETE /api/books/{id} (delete book)                │  │
│  └──────────────────┬───────────────────────────────────────┘  │
│                     │                                           │
│  ┌──────────────────▼───────────────────────────────────────┐  │
│  │            BookService (C#)                             │  │
│  │  - In-memory List<Book> storage                         │  │
│  │  - CRUD operations                                      │  │
│  │  - Search logic (title, author, description)           │  │
│  │  - Sort logic (title, author, price, year)            │  │
│  │  - Validation (title, author required)                 │  │
│  │  - Sample data initialization                          │  │
│  └──────────────────┬───────────────────────────────────────┘  │
│                     │                                           │
│  ┌──────────────────▼───────────────────────────────────────┐  │
│  │            In-Memory Data Store                          │  │
│  │  - List of 5 sample books                               │  │
│  │  - Books persist during app runtime                     │  │
│  └──────────────────────────────────────────────────────────┘  │
└────────────────────────────────────────────────────────────────┘
```

## Component Details

### 1. WPF Layer (Presentation)

#### MainWindow.xaml
- **DataGrid**: Displays books with columns (ID, Title, Author, Price, Year, ISBN)
- **Search Box**: Real-time input binding to SearchText property
- **Sort Dropdown**: ComboBox for sort field selection
- **Ascending Checkbox**: Toggle for sort direction
- **Action Buttons**: Add, Edit, Delete with command binding
- **Modal Dialog**: Input form for book details with save/cancel buttons
- **Error Banner**: Red background displays error messages
- **Loading Overlay**: Semi-transparent overlay with loading text

#### MainViewModel.cs
```csharp
Properties:
- ObservableCollection<Book> Books          // Bound to DataGrid
- Book SelectedBook                          // Currently selected item
- Book EditingBook                           // Item being edited
- string SearchText                          // Search filter
- string SortBy                              // Sort column
- bool SortAscending                         // Sort direction
- bool IsLoading                             // Loading indicator
- bool IsEditing                             // Dialog visibility
- string ErrorMessage                        // Error display

Commands:
- LoadedCommand                              // Window loaded
- AddCommand                                 // Add new book
- EditCommand                                // Edit selected
- DeleteCommand                              // Delete selected
- SaveCommand                                // Save changes
- CancelCommand                              // Cancel editing
```

**Key Responsibilities:**
- Manages UI state (loading, editing, errors)
- Coordinates between View and Model
- Handles command execution
- Calls BookApiService for all API operations
- Implements search/sort logic
- Validates user input

#### ViewModelBase.cs
```csharp
- Implements INotifyPropertyChanged
- SetProperty<T>() - Change detection with PropertyChanged event
- OnPropertyChanged() - Raises PropertyChanged event
```

#### RelayCommand.cs
```csharp
- Implements ICommand
- Wraps Action<object> for command execution
- Optional Predicate<object> for CanExecute
```

#### Converters
- **BoolToVisibilityConverter**: bool → Visibility (shows when true)
- **InverseBoolToVisibilityConverter**: bool → Visibility (shows when false)
- **StringToVisibilityConverter**: string → Visibility (shows when not empty)
- **InverseStringToVisibilityConverter**: string → Visibility (shows when empty)

### 2. Service Layer (Communication)

#### BookApiService.cs
```csharp
Methods:
- GetBooksAsync()          // Fetch all books with filters
- GetBookAsync(id)         // Fetch single book
- CreateBookAsync()        // Create new book
- UpdateBookAsync()        // Update existing book
- DeleteBookAsync()        // Delete book

Features:
- Certificate validation disabled for development
- GetFromJsonAsync<T>() for simplified JSON deserialization
- Exception handling with user-friendly messages
- Proper HTTP status code checking
```

### 3. API Layer (Business Logic)

#### Program.cs
```csharp
Configuration:
- CORS Policy: Allows all origins, methods, headers
- Services: Singleton BookService
- Endpoints:
  * GET    /api/books?search={}&sortBy={}&ascending={}
  * GET    /api/books/{id}
  * POST   /api/books
  * PUT    /api/books/{id}
  * DELETE /api/books/{id}

Handlers:
- GetBooks()      → Search/sort books
- GetBook()       → Single book by ID
- CreateBook()    → Insert new book
- UpdateBook()    → Modify existing book
- DeleteBook()    → Remove book
```

#### BookService.cs
```csharp
Data:
- List<Book> _books         // In-memory storage
- int _nextId              // Auto-increment ID generator

Methods:
- GetBooks()               // Filter and sort
- GetBookById()            // Find by ID
- AddBook()                // Insert with validation
- UpdateBook()             // Modify with validation
- DeleteBook()             // Remove by ID

Features:
- Sample data: 5 classic books pre-loaded
- Search: Case-insensitive title/author/description
- Sort: Title, Author, Price, Year (ascending/descending)
- Validation: Title and Author required
```

### 4. Shared Data Models

#### Book.cs
```csharp
public class Book
{
    public int Id { get; set; }
    public required string Title { get; set; }
    public required string Author { get; set; }
    public string? Description { get; set; }
    public decimal Price { get; set; }
    public int YearPublished { get; set; }
    public string? ISBN { get; set; }
}
```

#### ApiResponse.cs
```csharp
public class ApiResponse<T>
{
    public required T Data { get; set; }
    public bool Success { get; set; } = true;
    public string? Message { get; set; }
    public string? Error { get; set; }
}
```

## Data Flow Examples

### Example 1: Adding a Book

```
1. User clicks "Add Book" button
   ↓
2. AddCommand executed in MainViewModel
   ├─ Create new empty Book object
   ├─ Set EditingBook property
   └─ Set IsEditing = true → Dialog becomes visible
   ↓
3. User fills form and clicks Save
   ↓
4. SaveCommand executed
   ├─ Validate Title and Author required fields
   ├─ Call BookApiService.CreateBookAsync()
   │  └─ POST to https://localhost:7131/api/books
   │     ↓
   │     API receives book data
   │     ├─ Validate in BookService.AddBook()
   │     ├─ Assign next ID
   │     ├─ Add to List<Book>
   │     └─ Return created book with ID
   │     ↓
   │  Returns Book with assigned ID
   ├─ Call RefreshBooksAsync() to reload all books
   ├─ Set IsEditing = false → Dialog closes
   └─ Update Books observable collection
   ↓
5. UI DataGrid updates automatically via binding
```

### Example 2: Searching Books

```
1. User types "gatsby" in search box
   ↓
2. SearchText property changes
   ├─ SetProperty() detects change
   ├─ Triggers RefreshBooksAsync()
   │  └─ Call BookApiService.GetBooksAsync(search="gatsby", sortBy="title")
   │     ↓
   │     API receives query
   │     ├─ BookService.GetBooks() processes:
   │     │  ├─ Filter: search "gatsby" in Title/Author/Description
   │     │  ├─ Sort: by "title" ascending
   │     │  └─ Return 1 book matching
   │     ↓
   │  Returns ApiResponse with filtered books
   ├─ Update Books collection
   └─ IsLoading = false → Loading overlay hidden
   ↓
3. UI DataGrid shows 1 book: "The Great Gatsby"
```

### Example 3: Deleting a Book

```
1. User selects "Pride and Prejudice" book
   ├─ SelectedBook = book
   └─ Edit/Delete buttons become enabled
   ↓
2. User clicks "Delete" button
   ├─ DeleteCommand executed
   ├─ Show confirmation MessageBox
   │  └─ User confirms
   └─ Continue if Yes clicked
   ↓
3. Call BookApiService.DeleteBookAsync(id=4)
   ├─ DELETE https://localhost:7131/api/books/4
   ├─ API receives deletion request
   │  ├─ BookService.DeleteBook(4)
   │  ├─ Find and remove from List
   │  └─ Return true
   └─ Return success
   ↓
4. Call RefreshBooksAsync() to reload books
   ├─ GET https://localhost:7131/api/books
   └─ Receive 4 remaining books
   ↓
5. UI DataGrid updates automatically
   └─ "Pride and Prejudice" now gone
```

## Project Dependencies

### WPF Project
```xml
<ItemGroup>
  <PackageReference Include="Microsoft.Extensions.Http" Version="9.0.0" />
</ItemGroup>
<ItemGroup>
  <ProjectReference Include="../BookDashboard.Shared/BookDashboard.Shared.csproj" />
</ItemGroup>
```

### API Project
```xml
<ItemGroup>
  <PackageReference Include="Microsoft.AspNetCore.OpenApi" Version="9.0.10" />
</ItemGroup>
<ItemGroup>
  <ProjectReference Include="../BookDashboard.Shared/BookDashboard.Shared.csproj" />
</ItemGroup>
```

### Shared Project
- No external dependencies (uses only .NET 9.0 framework)

## Design Patterns Used

### 1. Model-View-ViewModel (MVVM)
- Clear separation between UI (View) and logic (ViewModel)
- Data binding for reactive updates
- Commands for user actions

### 2. Repository/Service Pattern
- BookApiService abstracts API communication
- BookService encapsulates business logic
- Easy to swap implementations for testing

### 3. Dependency Injection (Constructor)
- Services injected into ViewModels
- Clear dependencies visible in constructors
- Can be extended to full DI container

### 4. Observer Pattern
- INotifyPropertyChanged for property changes
- ObservableCollection for collection changes
- UI automatically updates when data changes

### 5. Command Pattern
- RelayCommand wraps user actions
- Decouples button clicks from logic
- Supports can-execute predicates

### 6. Async/Await Pattern
- Non-blocking I/O operations
- Responsive UI during API calls
- Proper exception handling

## Error Handling Strategy

### Validation Layer
```
UI Validation (XAML)
    ↓
ViewModel Validation (C#)
    ├─ Required fields check
    ├─ String null/empty check
    └─ Type conversion check
        ↓
    API Validation (Server)
        ├─ Duplicate ID check
        ├─ Business rules
        └─ Data integrity
            ↓
        Return ApiResponse with Error
            ↓
        Catch in ViewModel
            ↓
        Display ErrorMessage to User
```

### Error Propagation
```
API Exception
    ↓
BookApiService catches
    ├─ Check HttpStatusCode
    ├─ Parse response
    └─ Throw Exception with friendly message
        ↓
    MainViewModel catches
        ├─ Set ErrorMessage property
        ├─ Stop loading indicator
        └─ Keep form open for correction
            ↓
        UI displays error in red banner
```

## Performance Characteristics

### Time Complexity
- **Search**: O(n) - Linear scan through books list
- **Sort**: O(n log n) - LINQ OrderBy
- **Get by ID**: O(n) - Linear search (could be O(1) with Dictionary)
- **Add**: O(1) - List append
- **Delete**: O(n) - Find then remove

### Space Complexity
- **Books Storage**: O(n) - Linear in number of books
- **ViewModel**: O(1) - Fixed size regardless of data

### Optimization Opportunities
1. **Indexing**: Use Dictionary<int, Book> for O(1) lookup
2. **Pagination**: Limit books returned per request
3. **Search Debouncing**: Delay API calls while typing
4. **Caching**: Cache book list for repeated requests
5. **Lazy Loading**: Load book details on demand

## Security Considerations

### Current Implementation (Development)
- ✓ SSL/TLS for HTTPS communication
- ✓ Certificate validation disabled for development
- ✓ CORS policy allows all origins

### Production Improvements Needed
- ⚠ Add authentication (JWT/OAuth)
- ⚠ Enable certificate validation
- ⚠ Restrict CORS to specific origins
- ⚠ Input sanitization for SQL injection prevention
- ⚠ Rate limiting for API endpoints
- ⚠ Audit logging for sensitive operations

## Extension Points

### Add Database Support
```csharp
// Replace BookService List with DbContext
public class BookService
{
    private readonly ApplicationDbContext _context;
    
    public async Task<Book> GetBookAsync(int id)
    {
        return await _context.Books.FindAsync(id);
    }
}
```

### Add Authentication
```csharp
// Add JWT middleware to API
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options => { /* config */ });
```

### Add Unit Tests
```csharp
[TestClass]
public class BookServiceTests
{
    [TestMethod]
    public void GetBooks_WithSearch_FiltersCorrectly()
    {
        // Arrange, Act, Assert
    }
}
```

## Summary

This architecture demonstrates:
- ✅ Clean separation of concerns (UI, Logic, Data)
- ✅ Reactive UI patterns with MVVM
- ✅ Async best practices for responsiveness
- ✅ Comprehensive error handling
- ✅ RESTful API design principles
- ✅ Extensible service layer design
- ✅ Production-ready patterns and practices

The modular structure makes it easy to:
- Add database persistence
- Implement authentication
- Add unit/integration tests
- Scale to multiple tenants
- Deploy to production environments
