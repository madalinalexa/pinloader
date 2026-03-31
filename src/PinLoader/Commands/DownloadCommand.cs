using System.CommandLine;
using System.CommandLine.Invocation;
using PinLoader.Configuration;
using PinLoader.Services;

namespace PinLoader.Commands;

public static class DownloadCommand
{
    public static Command Create()
    {
        var urlOption = new Option<string>("--url", "Pinterest board URL") { IsRequired = true };
        var outputOption = new Option<string>("--output", "Output directory") { IsRequired = true };
        var appIdOption = new Option<string>("--app-id", "Pinterest App ID") { IsRequired = true };
        var appSecretOption = new Option<string>("--app-secret", "Pinterest App Secret") { IsRequired = true };

        var command = new Command("download", "Download pins from a Pinterest board");
        command.AddOption(urlOption);
        command.AddOption(outputOption);
        command.AddOption(appIdOption);
        command.AddOption(appSecretOption);

        command.SetHandler(async (string url, string output, string appId, string appSecret) =>
        {
            var config = new PinLoaderConfig
            {
                AppId = appId,
                AppSecret = appSecret
            };

            var authService = new PinterestAuthService();
            var accessToken = await authService.GetAccessTokenAsync(config);

            var httpClient = new HttpClient
            {
                BaseAddress = new Uri("https://api.pinterest.com/v5/")
            };
            httpClient.DefaultRequestHeaders.Authorization =
                new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", accessToken);

            var apiClient = new PinterestApiClient(httpClient);
            var imageDownloader = new ImageDownloader(new HttpClient());
            var boardDownloader = new BoardDownloader(apiClient, imageDownloader);

            var progress = new Progress<string>(message => Console.WriteLine(message));
            await boardDownloader.DownloadBoardAsync(url, output, progress);

            var board = await MetadataStore.ReadBoardMetadataAsync(output);
            var boardName = board?.Name ?? "Unknown";

            var pinsDir = Path.Combine(output, "pins");
            var pinCount = Directory.Exists(pinsDir)
                ? Directory.GetDirectories(pinsDir).Length
                : 0;

            var sectionsDir = Path.Combine(output, "sections");
            var sectionCount = Directory.Exists(sectionsDir)
                ? Directory.GetDirectories(sectionsDir).Length
                : 0;

            Console.WriteLine("\nDownload complete.");
            Console.WriteLine($"Board: {boardName}");
            Console.WriteLine($"Pins downloaded: {pinCount}");
            Console.WriteLine($"Sections: {sectionCount}");
            Console.WriteLine($"Output: {Path.GetFullPath(output)}");
        }, urlOption, outputOption, appIdOption, appSecretOption);

        return command;
    }
}
