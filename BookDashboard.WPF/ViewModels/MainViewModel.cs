using BookDashboard.Shared;
using BookDashboard.WPF.Services;
using System.Collections.ObjectModel;
using System.Windows.Input;

namespace BookDashboard.WPF.ViewModels;

public class MainViewModel : ViewModelBase
{
    private readonly BookApiService _apiService;
    private ObservableCollection<Book> _books = new();
    private Book? _selectedBook;
    private bool _isLoading;
    private string? _errorMessage;
    private string? _searchText;
    private string _sortBy = "id";
    private bool _sortAscending = true;
    private bool _isEditing;
    private Book? _editingBook;
    private ObservableCollection<string> _sortOptions = new(new[] { "id", "title", "author", "price", "year" });

    public ObservableCollection<Book> Books
    {
        get => _books;
        set => SetProperty(ref _books, value);
    }

    public ObservableCollection<string> SortOptions
    {
        get => _sortOptions;
    }

    public bool HasBooks => _books.Count > 0;

    public Book? SelectedBook
    {
        get => _selectedBook;
        set => SetProperty(ref _selectedBook, value);
    }

    public bool IsLoading
    {
        get => _isLoading;
        set => SetProperty(ref _isLoading, value);
    }

    public string? ErrorMessage
    {
        get => _errorMessage;
        set => SetProperty(ref _errorMessage, value);
    }

    public string? SearchText
    {
        get => _searchText;
        set
        {
            if (SetProperty(ref _searchText, value))
                _ = RefreshBooksAsync();
        }
    }

    public string SortBy
    {
        get => _sortBy;
        set
        {
            if (SetProperty(ref _sortBy, value.ToLower()))
                _ = RefreshBooksAsync();
        }
    }

    public bool SortAscending
    {
        get => _sortAscending;
        set
        {
            if (SetProperty(ref _sortAscending, value))
                _ = RefreshBooksAsync();
        }
    }

    public bool IsEditing
    {
        get => _isEditing;
        set => SetProperty(ref _isEditing, value);
    }

    public Book? EditingBook
    {
        get => _editingBook;
        set => SetProperty(ref _editingBook, value);
    }

    public ICommand LoadedCommand { get; }
    public ICommand AddCommand { get; }
    public ICommand EditCommand { get; }
    public ICommand SaveCommand { get; }
    public ICommand CancelCommand { get; }
    public ICommand DeleteCommand { get; }
    public ICommand ClearSortCommand { get; }
    public ICommand ClearErrorCommand { get; }

    public MainViewModel()
    {
        _apiService = new BookApiService();

        LoadedCommand = new RelayCommand(async _ => await LoadBooksAsync());
        AddCommand = new RelayCommand(_ => StartAddBook());
        EditCommand = new RelayCommand(_ => StartEditBook());
        SaveCommand = new RelayCommand(async _ => await SaveBookAsync());
        CancelCommand = new RelayCommand(_ => CancelEdit());
        DeleteCommand = new RelayCommand(async _ => await DeleteBookAsync());
        ClearSortCommand = new RelayCommand(async _ => { SortBy = "id"; SortAscending = true; await RefreshBooksAsync(); });
        ClearErrorCommand = new RelayCommand(_ => ErrorMessage = null);
    }

    private async Task LoadBooksAsync()
    {
        await RefreshBooksAsync();
    }

    private async Task RefreshBooksAsync()
    {
        IsLoading = true;
        ErrorMessage = null;

        try
        {
            var books = await _apiService.GetBooksAsync(SearchText, SortBy, SortAscending);
            Books.Clear();
            foreach (var book in books)
                Books.Add(book);
            OnPropertyChanged(nameof(HasBooks));
        }
        catch (Exception ex)
        {
            ErrorMessage = ex.Message;
        }
        finally
        {
            IsLoading = false;
        }
    }

    private void StartAddBook()
    {
        EditingBook = new Book { Title = "", Author = "", Description = "", Price = 0, YearPublished = DateTime.Now.Year, ISBN = "" };
        IsEditing = true;
    }

    private void StartEditBook()
    {
        if (SelectedBook == null)
        {
            ErrorMessage = "Please select a book to edit";
            return;
        }

        EditingBook = new Book
        {
            Id = SelectedBook.Id,
            Title = SelectedBook.Title,
            Author = SelectedBook.Author,
            Description = SelectedBook.Description,
            Price = SelectedBook.Price,
            YearPublished = SelectedBook.YearPublished,
            ISBN = SelectedBook.ISBN
        };
        IsEditing = true;
    }

    private async Task SaveBookAsync()
    {
        if (EditingBook == null)
            return;

        if (string.IsNullOrWhiteSpace(EditingBook.Title) || string.IsNullOrWhiteSpace(EditingBook.Author))
        {
            ErrorMessage = "Title and Author are required";
            return;
        }

        IsLoading = true;
        ErrorMessage = null;

        try
        {
            if (EditingBook.Id == 0)
            {
                // Add new book
                await _apiService.CreateBookAsync(EditingBook);
            }
            else
            {
                // Update existing book
                await _apiService.UpdateBookAsync(EditingBook.Id, EditingBook);
            }

            CancelEdit();
            await RefreshBooksAsync();
        }
        catch (Exception ex)
        {
            ErrorMessage = ex.Message;
        }
        finally
        {
            IsLoading = false;
        }
    }

    private void CancelEdit()
    {
        IsEditing = false;
        EditingBook = null;
    }

    private async Task DeleteBookAsync()
    {
        if (SelectedBook == null)
        {
            ErrorMessage = "Please select a book to delete";
            return;
        }

        IsLoading = true;
        ErrorMessage = null;

        try
        {
            var result = System.Windows.MessageBox.Show(
                $"Are you sure you want to delete '{SelectedBook.Title}'?",
                "Confirm Delete",
                System.Windows.MessageBoxButton.YesNo);

            if (result != System.Windows.MessageBoxResult.Yes)
            {
                IsLoading = false;
                return;
            }

            await _apiService.DeleteBookAsync(SelectedBook.Id);
            SelectedBook = null;
            await RefreshBooksAsync();
        }
        catch (Exception ex)
        {
            ErrorMessage = ex.Message;
            IsLoading = false;
        }
    }
}
