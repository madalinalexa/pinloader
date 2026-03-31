using System.Net.Http.Json;
using System.Runtime.CompilerServices;
using System.Text.Json;
using PinLoader.Models;

namespace PinLoader.Services;

public class PinterestApiClient
{
    private readonly HttpClient _http;

    public PinterestApiClient(HttpClient http)
    {
        _http = http;
    }

    public static string UrlEncodeBoard(string ownerSlashSlug) =>
        ownerSlashSlug.Replace("/", "%2F");

    public async Task<Board> GetBoardAsync(string boardId)
    {
        var encoded = UrlEncodeBoard(boardId);
        var response = await _http.GetAsync($"boards/{encoded}");
        response.EnsureSuccessStatusCode();
        return (await response.Content.ReadFromJsonAsync<Board>())!;
    }

    public async Task<List<BoardSection>> GetSectionsAsync(string boardId)
    {
        var encoded = UrlEncodeBoard(boardId);
        var sections = new List<BoardSection>();
        string? bookmark = null;

        do
        {
            var url = $"boards/{encoded}/sections?page_size=250";
            if (bookmark is not null)
                url += $"&bookmark={Uri.EscapeDataString(bookmark)}";

            var response = await _http.GetAsync(url);
            response.EnsureSuccessStatusCode();

            var page = (await response.Content.ReadFromJsonAsync<PinterestApiResponse<BoardSection>>())!;
            sections.AddRange(page.Items);
            bookmark = page.Bookmark;
        }
        while (!string.IsNullOrEmpty(bookmark));

        return sections;
    }

    public async IAsyncEnumerable<Pin> GetBoardPinsAsync(
        string boardId,
        [EnumeratorCancellation] CancellationToken cancellationToken = default)
    {
        var encoded = UrlEncodeBoard(boardId);
        string? bookmark = null;

        do
        {
            var url = $"boards/{encoded}/pins?page_size=250";
            if (bookmark is not null)
                url += $"&bookmark={Uri.EscapeDataString(bookmark)}";

            var response = await _http.GetAsync(url, cancellationToken);
            if (!response.IsSuccessStatusCode)
            {
                var body = await response.Content.ReadAsStringAsync(cancellationToken);
                throw new HttpRequestException(
                    $"Pinterest API error {(int)response.StatusCode} ({response.StatusCode}): {body}");
            }

            var page = (await response.Content.ReadFromJsonAsync<PinterestApiResponse<Pin>>(cancellationToken: cancellationToken))!;

            foreach (var pin in page.Items)
                yield return pin;

            bookmark = page.Bookmark;
        }
        while (!string.IsNullOrEmpty(bookmark));
    }

    public async IAsyncEnumerable<Pin> GetSectionPinsAsync(
        string boardId,
        string sectionId,
        [EnumeratorCancellation] CancellationToken cancellationToken = default)
    {
        var encoded = UrlEncodeBoard(boardId);
        string? bookmark = null;

        do
        {
            var url = $"boards/{encoded}/sections/{sectionId}/pins?page_size=250";
            if (bookmark is not null)
                url += $"&bookmark={Uri.EscapeDataString(bookmark)}";

            var response = await _http.GetAsync(url, cancellationToken);
            if (!response.IsSuccessStatusCode)
            {
                var body = await response.Content.ReadAsStringAsync(cancellationToken);
                throw new HttpRequestException(
                    $"Pinterest API error {(int)response.StatusCode} ({response.StatusCode}): {body}");
            }

            var page = (await response.Content.ReadFromJsonAsync<PinterestApiResponse<Pin>>(cancellationToken: cancellationToken))!;

            foreach (var pin in page.Items)
                yield return pin;

            bookmark = page.Bookmark;
        }
        while (!string.IsNullOrEmpty(bookmark));
    }
}
