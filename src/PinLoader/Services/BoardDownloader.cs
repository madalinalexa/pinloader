using System.Text.RegularExpressions;
using PinLoader.Models;

namespace PinLoader.Services;

public class BoardDownloader
{
    private readonly PinterestApiClient _apiClient;
    private readonly ImageDownloader _imageDownloader;

    public BoardDownloader(PinterestApiClient apiClient, ImageDownloader imageDownloader)
    {
        _apiClient = apiClient;
        _imageDownloader = imageDownloader;
    }

    public static (string owner, string slug) ParseBoardUrl(string url)
    {
        if (!Uri.TryCreate(url, UriKind.Absolute, out var uri))
            throw new ArgumentException($"Invalid URL: {url}", nameof(url));

        if (!uri.Host.EndsWith("pinterest.com", StringComparison.OrdinalIgnoreCase))
            throw new ArgumentException($"Host does not contain pinterest.com: {uri.Host}", nameof(url));

        var segments = uri.AbsolutePath
            .Split('/', StringSplitOptions.RemoveEmptyEntries);

        if (segments.Length < 2)
            throw new ArgumentException($"URL does not contain enough path segments: {url}", nameof(url));

        return (segments[0], segments[1]);
    }

    public async Task DownloadBoardAsync(string boardUrl, string outputDir, IProgress<string>? progress = null)
    {
        var (owner, slug) = ParseBoardUrl(boardUrl);
        var boardId = $"{owner}/{slug}";

        // Download and write board metadata
        var board = await _apiClient.GetBoardAsync(boardId);
        await MetadataStore.WriteBoardMetadataAsync(board, outputDir);

        // Download board-level pins
        var pinsDir = Path.Combine(outputDir, "pins");
        Directory.CreateDirectory(pinsDir);

        await foreach (var pin in _apiClient.GetBoardPinsAsync(boardId))
        {
            var imageUrl = ImageDownloader.SelectBestImageUrl(pin.Media?.Images);
            if (!string.IsNullOrEmpty(imageUrl))
                await _imageDownloader.DownloadImageAsync(imageUrl, pinsDir, pin.Id);

            await MetadataStore.WritePinMetadataAsync(pin, Path.Combine(pinsDir, pin.Id));
            progress?.Report($"Downloaded pin {pin.Id}: {pin.Title}");
        }

        // Download sections and their pins
        var sections = await _apiClient.GetSectionsAsync(boardId);
        foreach (var section in sections)
        {
            var sectionSlug = Slugify(section.Title);
            var sectionDir = Path.Combine(outputDir, "sections", sectionSlug);
            Directory.CreateDirectory(sectionDir);

            await MetadataStore.WriteSectionMetadataAsync(section, sectionDir);

            var sectionPinsDir = Path.Combine(sectionDir, "pins");
            Directory.CreateDirectory(sectionPinsDir);

            await foreach (var pin in _apiClient.GetSectionPinsAsync(boardId, section.Id))
            {
                var imageUrl = ImageDownloader.SelectBestImageUrl(pin.Media?.Images);
                if (!string.IsNullOrEmpty(imageUrl))
                    await _imageDownloader.DownloadImageAsync(imageUrl, sectionPinsDir, pin.Id);

                await MetadataStore.WritePinMetadataAsync(pin, Path.Combine(sectionPinsDir, pin.Id));
                progress?.Report($"Downloaded pin {pin.Id}: {pin.Title}");
            }
        }
    }

    public static string Slugify(string title)
    {
        var slug = title.ToLowerInvariant();
        slug = Regex.Replace(slug, @"[^a-z0-9\s-]", "-");
        slug = Regex.Replace(slug, @"[\s]+", "-");
        slug = Regex.Replace(slug, @"-{2,}", "-");
        slug = slug.Trim('-');
        return slug;
    }
}
