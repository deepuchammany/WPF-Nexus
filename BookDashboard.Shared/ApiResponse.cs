using System.Text.Json.Serialization;

namespace BookDashboard.Shared;

public class ApiResponse<T>
{
    [JsonPropertyName("data")]
    public required T Data { get; set; }
    
    [JsonPropertyName("success")]
    public bool Success { get; set; } = true;
    
    [JsonPropertyName("message")]
    public string? Message { get; set; }
    
    [JsonPropertyName("error")]
    public string? Error { get; set; }
}
