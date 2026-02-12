using BookDashboard.Shared;
using BookDashboard.API;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowWPF", policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyMethod()
              .AllowAnyHeader();
    });
});

builder.Services.AddOpenApi();
builder.Services.AddSingleton<BookService>();

var app = builder.Build();

// Configure the HTTP request pipeline
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();
app.UseCors("AllowWPF");

// Map endpoints
var booksApi = app.MapGroup("/api/books")
    .WithName("Books")
    .WithOpenApi();

booksApi.MapGet("/", GetBooks)
    .WithName("GetBooks")
    .WithSummary("Get all books with optional search and sorting");

booksApi.MapGet("/{id}", GetBook)
    .WithName("GetBook")
    .WithSummary("Get a book by ID");

booksApi.MapPost("/", CreateBook)
    .WithName("CreateBook")
    .WithSummary("Create a new book");

booksApi.MapPut("/{id}", UpdateBook)
    .WithName("UpdateBook")
    .WithSummary("Update an existing book");

booksApi.MapDelete("/{id}", DeleteBook)
    .WithName("DeleteBook")
    .WithSummary("Delete a book");

app.Run();

// Endpoint handlers
static IResult GetBooks(BookService service, string? search = null, string? sortBy = "id", bool ascending = true)
{
    try
    {
        var books = service.GetBooks(search, sortBy, ascending);
        return Results.Ok(new ApiResponse<List<Book>> 
        { 
            Data = books, 
            Message = $"Retrieved {books.Count} books" 
        });
    }
    catch (Exception ex)
    {
        return Results.BadRequest(new ApiResponse<List<Book>>
        {
            Success = false,
            Error = ex.Message,
            Data = []
        });
    }
}

static IResult GetBook(BookService service, int id)
{
    try
    {
        var book = service.GetBookById(id);
        if (book == null)
            return Results.NotFound(new ApiResponse<Book?> 
            { 
                Success = false, 
                Error = "Book not found",
                Data = null
            });

        return Results.Ok(new ApiResponse<Book?> 
        { 
            Data = book 
        });
    }
    catch (Exception ex)
    {
        return Results.BadRequest(new ApiResponse<Book?>
        {
            Success = false,
            Error = ex.Message,
            Data = null
        });
    }
}

static IResult CreateBook(BookService service, Book book)
{
    try
    {
        var createdBook = service.AddBook(book);
        return Results.Created($"/api/books/{createdBook.Id}", new ApiResponse<Book> 
        { 
            Data = createdBook, 
            Message = "Book created successfully" 
        });
    }
    catch (Exception ex)
    {
        return Results.BadRequest(new ApiResponse<Book>
        {
            Success = false,
            Error = ex.Message,
            Data = null!
        });
    }
}

static IResult UpdateBook(BookService service, int id, Book book)
{
    try
    {
        book.Id = id;
        var updatedBook = service.UpdateBook(book);
        if (updatedBook == null)
            return Results.NotFound(new ApiResponse<Book?>
            {
                Success = false,
                Error = "Book not found",
                Data = null
            });

        return Results.Ok(new ApiResponse<Book?> 
        { 
            Data = updatedBook, 
            Message = "Book updated successfully" 
        });
    }
    catch (Exception ex)
    {
        return Results.BadRequest(new ApiResponse<Book?>
        {
            Success = false,
            Error = ex.Message,
            Data = null
        });
    }
}

static IResult DeleteBook(BookService service, int id)
{
    try
    {
        var success = service.DeleteBook(id);
        if (!success)
            return Results.NotFound(new ApiResponse<string>
            {
                Success = false,
                Error = "Book not found",
                Data = ""
            });

        return Results.Ok(new ApiResponse<string> 
        { 
            Data = $"Book {id} deleted successfully", 
            Message = "Book deleted successfully" 
        });
    }
    catch (Exception ex)
    {
        return Results.BadRequest(new ApiResponse<string>
        {
            Success = false,
            Error = ex.Message,
            Data = ""
        });
    }
}
