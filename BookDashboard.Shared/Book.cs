using System.Text.Json.Serialization;

namespace BookDashboard.Shared;

public class Book
{
    [JsonPropertyName("id")]
    public int Id { get; set; }
    
    [JsonPropertyName("title")]
    public required string Title { get; set; }
    
    [JsonPropertyName("author")]
    public required string Author { get; set; }
    
    [JsonPropertyName("description")]
    public string? Description { get; set; }
    
    [JsonPropertyName("price")]
    public decimal Price { get; set; }
    
    [JsonPropertyName("yearPublished")]
    public int YearPublished { get; set; }
    
    [JsonPropertyName("isbn")]
    public string? ISBN { get; set; }
}
