using BookDashboard.Shared;

namespace BookDashboard.API;

public class BookService
{
    private readonly List<Book> _books = new();
    private int _nextId = 1;

    public BookService()
    {
        // Initialize with sample data
        InitializeSampleData();
    }

    private void InitializeSampleData()
    {
        var sampleBooks = new[]
        {
            new Book 
            { 
                Id = _nextId++, 
                Title = "The Great Gatsby", 
                Author = "F. Scott Fitzgerald", 
                Description = "A classic American novel", 
                Price = 10.99m,
                YearPublished = 1925,
                ISBN = "978-0743273565"
            },
            new Book 
            { 
                Id = _nextId++, 
                Title = "To Kill a Mockingbird", 
                Author = "Harper Lee", 
                Description = "A gripping tale of racial injustice", 
                Price = 12.99m,
                YearPublished = 1960,
                ISBN = "978-0061120084"
            },
            new Book 
            { 
                Id = _nextId++, 
                Title = "1984", 
                Author = "George Orwell", 
                Description = "A dystopian masterpiece", 
                Price = 13.99m,
                YearPublished = 1949,
                ISBN = "978-0451524935"
            },
            new Book 
            { 
                Id = _nextId++, 
                Title = "Pride and Prejudice", 
                Author = "Jane Austen", 
                Description = "A romance classic", 
                Price = 9.99m,
                YearPublished = 1813,
                ISBN = "978-0141439518"
            },
            new Book 
            { 
                Id = _nextId++, 
                Title = "The Hobbit", 
                Author = "J.R.R. Tolkien", 
                Description = "A fantasy adventure", 
                Price = 11.99m,
                YearPublished = 1937,
                ISBN = "978-0547928227"
            }
        };

        _books.AddRange(sampleBooks);
    }

    public List<Book> GetBooks(string? search = null, string? sortBy = "id", bool ascending = true)
    {
        var query = _books.AsEnumerable();

        // Apply search filter
        if (!string.IsNullOrWhiteSpace(search))
        {
            var searchLower = search.ToLower();
            query = query.Where(b => 
                b.Title.ToLower().Contains(searchLower) ||
                b.Author.ToLower().Contains(searchLower) ||
                (b.Description?.ToLower().Contains(searchLower) ?? false));
        }

        // Apply sorting
        query = (sortBy?.ToLower()) switch
        {
            "id" => ascending ? query.OrderBy(b => b.Id) : query.OrderByDescending(b => b.Id),
            "author" => ascending ? query.OrderBy(b => b.Author) : query.OrderByDescending(b => b.Author),
            "price" => ascending ? query.OrderBy(b => b.Price) : query.OrderByDescending(b => b.Price),
            "year" => ascending ? query.OrderBy(b => b.YearPublished) : query.OrderByDescending(b => b.YearPublished),
            _ => ascending ? query.OrderBy(b => b.Title) : query.OrderByDescending(b => b.Title)
        };

        return query.ToList();
    }

    public Book? GetBookById(int id)
    {
        return _books.FirstOrDefault(b => b.Id == id);
    }

    public Book AddBook(Book book)
    {
        if (string.IsNullOrWhiteSpace(book.Title))
            throw new ArgumentException("Title is required");
        if (string.IsNullOrWhiteSpace(book.Author))
            throw new ArgumentException("Author is required");

        book.Id = _nextId++;
        _books.Add(book);
        return book;
    }

    public Book? UpdateBook(Book book)
    {
        var existingBook = _books.FirstOrDefault(b => b.Id == book.Id);
        if (existingBook == null)
            return null;

        if (string.IsNullOrWhiteSpace(book.Title))
            throw new ArgumentException("Title is required");
        if (string.IsNullOrWhiteSpace(book.Author))
            throw new ArgumentException("Author is required");

        existingBook.Title = book.Title;
        existingBook.Author = book.Author;
        existingBook.Description = book.Description;
        existingBook.Price = book.Price;
        existingBook.YearPublished = book.YearPublished;
        existingBook.ISBN = book.ISBN;

        return existingBook;
    }

    public bool DeleteBook(int id)
    {
        var book = _books.FirstOrDefault(b => b.Id == id);
        if (book == null)
            return false;

        _books.Remove(book);
        return true;
    }
}
