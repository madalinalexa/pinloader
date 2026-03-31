namespace PinLoader.Models;
using System.Text.Json.Serialization;

public record Pin(
    [property: JsonPropertyName("id")] string Id,
    [property: JsonPropertyName("title")] string? Title,
    [property: JsonPropertyName("description")] string? Description,
    [property: JsonPropertyName("link")] string? Link,
    [property: JsonPropertyName("dominant_color")] string? DominantColor,
    [property: JsonPropertyName("created_at")] string? CreatedAt,
    [property: JsonPropertyName("media")] PinMedia? Media
);

public record PinMedia(
    [property: JsonPropertyName("media_type")] string? MediaType,
    [property: JsonPropertyName("images")] Dictionary<string, PinImage>? Images
);
