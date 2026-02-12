using BookDashboard.Shared;
using System.Net.Http;
using System.Net.Http.Json;
using System.Text.Json;

namespace BookDashboard.WPF.Services;

public class BookApiService
{
    private readonly HttpClient _httpClient;
    private const string BaseUrl = "http://localhost:5165/api/books";

    public BookApiService()
    {
        _httpClient = new HttpClient();
        _httpClient.Timeout = TimeSpan.FromSeconds(30);
    }

    public async Task<List<Book>> GetBooksAsync(string? search = null, string? sortBy = "id", bool ascending = true)
    {
        try
        {
            var query = new List<string>();
            if (!string.IsNullOrWhiteSpace(search))
                query.Add($"search={Uri.EscapeDataString(search)}");
            if (!string.IsNullOrWhiteSpace(sortBy))
                query.Add($"sortBy={sortBy}");
            query.Add($"ascending={ascending}");

            var url = BaseUrl + (query.Count > 0 ? "?" + string.Join("&", query) : "");
            var response = await _httpClient.GetAsync(url);
            
            if (!response.IsSuccessStatusCode)
            {
                var errorContent = await response.Content.ReadAsStringAsync();
                throw new Exception($"API returned {response.StatusCode}: {errorContent}");
            }
            
            var jsonContent = await response.Content.ReadAsStringAsync();
            var result = JsonSerializer.Deserialize<ApiResponse<List<Book>>>(jsonContent);
            if (result == null)
                throw new Exception("Failed to deserialize API response");
                
            return result.Data ?? new List<Book>();
        }
        catch (Exception ex)
        {
            throw new Exception($"Failed to fetch books: {ex.Message}", ex);
        }
    }

    public async Task<Book?> GetBookAsync(int id)
    {
        try
        {
            var response = await _httpClient.GetAsync($"{BaseUrl}/{id}");
            
            if (response.StatusCode == System.Net.HttpStatusCode.NotFound)
                return null;
                
            if (!response.IsSuccessStatusCode)
                throw new Exception($"API returned {response.StatusCode}");
            
            var jsonContent = await response.Content.ReadAsStringAsync();
            var result = JsonSerializer.Deserialize<ApiResponse<Book>>(jsonContent);
            return result?.Data;
        }
        catch (Exception ex)
        {
            throw new Exception($"Failed to fetch book: {ex.Message}", ex);
        }
    }

    public async Task<Book> CreateBookAsync(Book book)
    {
        try
        {
            var json = JsonSerializer.Serialize(book);
            var content = new StringContent(json, System.Text.Encoding.UTF8, "application/json");
            var response = await _httpClient.PostAsync(BaseUrl, content);
            
            if (!response.IsSuccessStatusCode)
            {
                var errorContent = await response.Content.ReadAsStringAsync();
                throw new Exception($"API returned {response.StatusCode}: {errorContent}");
            }

            var jsonContent = await response.Content.ReadAsStringAsync();
            var result = JsonSerializer.Deserialize<ApiResponse<Book>>(jsonContent);
            if (result?.Data != null)
                return result.Data;

            throw new Exception("Failed to deserialize created book");
        }
        catch (Exception ex)
        {
            throw new Exception($"Failed to create book: {ex.Message}", ex);
        }
    }

    public async Task<Book?> UpdateBookAsync(int id, Book book)
    {
        try
        {
            book.Id = id;
            var json = JsonSerializer.Serialize(book);
            var content = new StringContent(json, System.Text.Encoding.UTF8, "application/json");
            var response = await _httpClient.PutAsync($"{BaseUrl}/{id}", content);
            
            if (response.StatusCode == System.Net.HttpStatusCode.NotFound)
                return null;

            if (!response.IsSuccessStatusCode)
            {
                var errorContent = await response.Content.ReadAsStringAsync();
                throw new Exception($"API returned {response.StatusCode}: {errorContent}");
            }
            
            var jsonContent = await response.Content.ReadAsStringAsync();
            var result = JsonSerializer.Deserialize<ApiResponse<Book>>(jsonContent);
            return result?.Data;
        }
        catch (Exception ex)
        {
            throw new Exception($"Failed to update book: {ex.Message}", ex);
        }
    }

    public async Task<bool> DeleteBookAsync(int id)
    {
        try
        {
            var response = await _httpClient.DeleteAsync($"{BaseUrl}/{id}");
            
            if (response.StatusCode == System.Net.HttpStatusCode.NotFound)
                return false;

            if (!response.IsSuccessStatusCode)
            {
                var errorContent = await response.Content.ReadAsStringAsync();
                throw new Exception($"API returned {response.StatusCode}: {errorContent}");
            }
            
            return true;
        }
        catch (Exception ex)
        {
            throw new Exception($"Failed to delete book: {ex.Message}", ex);
        }
    }
}
