namespace PinLoader.Models;
using System.Text.Json.Serialization;

public record Board(
    [property: JsonPropertyName("id")] string Id,
    [property: JsonPropertyName("name")] string Name,
    [property: JsonPropertyName("description")] string? Description,
    [property: JsonPropertyName("url")] string? Url,
    [property: JsonPropertyName("pin_count")] int? PinCount,
    [property: JsonPropertyName("created_at")] string? CreatedAt
);
