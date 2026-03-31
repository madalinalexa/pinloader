namespace PinLoader.Models;
using System.Text.Json.Serialization;

public record BoardSection(
    [property: JsonPropertyName("id")] string Id,
    [property: JsonPropertyName("title")] string Title,
    [property: JsonPropertyName("pin_count")] int? PinCount
);
