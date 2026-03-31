namespace PinLoader.Models;
using System.Text.Json.Serialization;

public record PinterestApiResponse<T>(
    [property: JsonPropertyName("items")] List<T> Items,
    [property: JsonPropertyName("bookmark")] string? Bookmark
);
