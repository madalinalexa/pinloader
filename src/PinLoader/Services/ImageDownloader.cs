using PinLoader.Models;

namespace PinLoader.Services;

public class ImageDownloader
{
    private readonly HttpClient _httpClient;

    public ImageDownloader(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<string> DownloadImageAsync(string imageUrl, string outputDir, string pinId)
    {
        var ext = Path.GetExtension(new Uri(imageUrl).AbsolutePath);
        if (string.IsNullOrEmpty(ext))
            ext = ".jpg";

        var dir = Path.Combine(outputDir, pinId);
        Directory.CreateDirectory(dir);

        var bytes = await _httpClient.GetByteArrayAsync(imageUrl);

        var filePath = Path.Combine(dir, $"image{ext}");
        await File.WriteAllBytesAsync(filePath, bytes);

        return filePath;
    }

    public static string SelectBestImageUrl(Dictionary<string, PinImage>? images)
    {
        if (images is null || images.Count == 0)
            return string.Empty;

        return images.Values.MaxBy(i => i.Width)!.Url;
    }
}
