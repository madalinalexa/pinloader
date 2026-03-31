namespace PinLoader.Models;
using System.Text.Json.Serialization;

public record PinImage(
    [property: JsonPropertyName("url")] string Url,
    [property: JsonPropertyName("width")] int Width,
    [property: JsonPropertyName("height")] int Height
);
